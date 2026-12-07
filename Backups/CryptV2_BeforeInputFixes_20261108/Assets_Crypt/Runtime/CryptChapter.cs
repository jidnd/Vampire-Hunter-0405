using System;
using System.IO;
using UnityEngine;
using UnityEngine.AI;

namespace VampireHunter.Crypt
{
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(DemoMovement), typeof(DemoHealth))]
    public sealed class CryptChapter : MonoBehaviour, IDemoChapterHooks, IDemoTimedCombatHooks
    {
        public CryptProgress progress = new CryptProgress();
        public CryptElite elite;
        public GameObject arenaGate, fragmentObject, sealGlow, essenceVisual;
        public Transform preInfectionSpawn, postInfectionSpawn, preparationSpawn, essencePoint;
        public string saveDirectoryOverride;
        public Material pulseMaterial;
        public Material bloodCoreMaterial;
        public GameObject echoGate;
        public CryptRitualPulse ritual;
        public CryptPerception perception;
        public bool autoLoad = true;
        public string Notice { get; private set; } = "Descend into the crypt. Investigate the ancient seal.";
        public string Action { get; private set; }
        public bool ModalOpen => modalTitle != null;
        public bool PreparationOpen => menu;
        public string NavigationNotice => Time.unscaledTime<navigationNoticeUntil?navigationNotice:null;
        public string InterruptNotice => Time.time<interruptNoticeUntil?"RITUAL INTERRUPTED — source silenced":null;
        public bool CanBeginAction => health && !health.IsDead && !BlocksActions && movement && !movement.IsDodging;
        bool CanRequestAction => health && !health.IsDead && !menu && !ModalOpen && !EvidenceInspection.IsOpen && movement && !movement.IsDodging && (string.IsNullOrEmpty(Action) || Action=="Basic Attack");
        public bool BasicAttackPending => Action=="Basic Attack" && !released;
        public float ActionProgress => string.IsNullOrEmpty(Action)?0:Mathf.Clamp01((Time.time-actionStarted)/Mathf.Max(.01f,actionDuration));
        public bool BlocksActions => !string.IsNullOrEmpty(Action) || ModalOpen || menu || EvidenceInspection.IsOpen;
        public bool BurstReady => Time.time >= burstReadyAt;
        public Vector3 Aim { get; set; }
        DemoMovement movement;
        DemoHealth health;
        NavMeshAgent agent;
        DemoEnemy basicTarget;
        string navigationNotice;
        float navigationNoticeUntil,interruptNoticeUntil;
        float releaseAt, finishAt, burstReadyAt, regenerationReadyAt,actionStarted,actionDuration,previousTimeScale;
        bool ownsPause;
        bool released, menu;
        string modalTitle, modalText;
        Texture2D backdrop;
        GUIStyle titleStyle, textStyle, smallStyle;
        readonly Color gold = new Color(.8f,.66f,.4f), red = new Color(.72f,.15f,.19f);
        string SaveDirectory => string.IsNullOrEmpty(saveDirectoryOverride) ? Path.Combine(Application.persistentDataPath,"CryptPrototype") : saveDirectoryOverride;
        string SavePath => Path.Combine(SaveDirectory,"crypt-v1.json");

        void Start()
        {
            movement = GetComponent<DemoMovement>(); health = GetComponent<DemoHealth>(); agent = GetComponent<NavMeshAgent>();
            movement.NavigationFailed+=OnNavigationFailed;
            CryptEffects.Template=pulseMaterial;
            CryptEffects.BloodTemplate=bloodCoreMaterial;
            if (autoLoad) Load();
            health.RestoreChapterHealth(progress.savedHP);
            ApplyWorld();
            if (autoLoad && progress.infected) Warp(progress.cleared ? preparationSpawn.position : postInfectionSpawn.position);
        }
        void OnNavigationFailed(string reason){navigationNotice=reason+" Try another approach or investigate the sealed passage.";navigationNoticeUntil=Time.unscaledTime+4;}
        public bool BlocksWorldClick(Vector2 point)
        {
            var gui = new Vector2(point.x / Screen.width * 1440, (Screen.height-point.y) / Screen.height * 900);
            return BlocksActions || gui.y > 785 || gui.y < 105 || new Rect(1090,110,330,220).Contains(gui);
        }
        void Update()
        {
            if (EvidenceInspection.IsOpen || Time.frameCount <= EvidenceInspection.BlockWorldInputThroughFrame) return;
            if (Input.GetKeyDown(KeyCode.Escape)) { if (ModalOpen) CloseModal(); else TogglePreparation(); }
            if (health.IsDead) return;
            if (!string.IsNullOrEmpty(Action))
            {
                if(Action=="Basic Attack" && (Mathf.Abs(Input.GetAxisRaw("Horizontal"))>.01f || Mathf.Abs(Input.GetAxisRaw("Vertical"))>.01f))
                {TryCancelBasicAttack();movement.TakeManualControl();GetComponent<HunterGameplayAnimator>()?.SetState("Run");return;}
                if(Action=="Basic Attack")
                {
                    PollActionInputs();
                    if(Action!="Basic Attack")return;
                    if(Input.GetKeyDown(KeyCode.Space) && movement.TryDodge(transform.forward))return;
                }
                if (!released && Time.time >= releaseAt) ReleaseAction();
                if (Time.time >= finishAt) { Action = null; GetComponent<HunterGameplayAnimator>()?.SetState("Idle"); }
                return;
            }
            if (BlocksActions) return;
            PollActionInputs();
            if (progress.infected && !progress.cleared && transform.position.z > 23 && progress.checkpoint < 1) { progress.checkpoint = 1; Save(); }
        }
        void PollActionInputs()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                if (Physics.Raycast(movement.viewCamera.ScreenPointToRay(Input.mousePosition), out var hit, 100, movement.groundMask)) TryBurst(hit.point);
            }
            if (Input.GetKeyDown(KeyCode.Alpha1)) TryHeal(false);
            if (Input.GetKeyDown(KeyCode.Alpha2)) TryHeal(true);
            if (Input.GetKey(KeyCode.E)) TryAbsorb();
        }
        void BeginAction(string name, float release, float duration)
        {
            if(name=="Basic Attack" || name=="Hit") {if(agent.isOnNavMesh && agent.hasPath)agent.ResetPath();}
            else movement.TakeManualControl();
            Action = name; released = false;
            actionStarted=Time.time;actionDuration=duration;
            releaseAt = Time.time + release; finishAt = Time.time + duration;
            GetComponent<HunterGameplayAnimator>()?.SetState(name=="Basic Attack"?"Attack":name=="Hit"?"Hit":"Interaction");
        }
        public bool TryBeginBasicAttack(DemoEnemy target)
        {
            if(!CanBeginAction || target!=movement.Target || !movement.CanHitTarget(target))return false;
            basicTarget=target;
            float duration=Mathf.Max(.2f,movement.attackInterval);
            BeginAction("Basic Attack",duration*.4f,duration);return true;
        }
        public bool TryCancelBasicAttack()
        {
            if(Action!="Basic Attack" || menu || ModalOpen || EvidenceInspection.IsOpen || health.IsDead)return false;
            Action=null;basicTarget=null;GetComponent<HunterGameplayAnimator>()?.SetState("Idle");return true;
        }
        public bool TryBurst(Vector3 point)
        {
            if (!CanRequestAction) return false;
            if (!progress.infected || (!progress.burstEquipped && !progress.Fallen)) { Notice = "Equip Blood Burst in the preparation area."; return false; }
            if (!BurstReady || progress.bp < CryptProgress.BurstCost) { Notice = "Blood Burst requires 20 BP and a ready cooldown."; return false; }
            Vector3 delta = point - transform.position; delta.y = 0;
            if (delta.magnitude > 8 || Physics.Linecast(transform.position + Vector3.up, point + Vector3.up * .2f, out var obstruction) && !obstruction.collider.GetComponent<DemoEnemy>())
            { Notice = "Aim at visible ground within 8 metres."; return false; }
            if(delta.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(delta);
            TryCancelBasicAttack();
            Aim = point; BeginAction("Blood Burst", .5f, .85f); CryptEffects.AimTelegraph(Aim,3.2f,.5f); return true;
        }
        public bool TryHeal(bool blood)
        {
            if (!CanRequestAction || health.Health == health.maxHealth) return false;
            if (blood ? !progress.infected || progress.bp < 15 || Time.time<regenerationReadyAt : progress.potions <= 0 || progress.Fallen) return false;
            TryCancelBasicAttack();BeginAction(blood ? "Regeneration" : "Potion", 1.2f, 1.35f); return true;
        }
        public bool TryAbsorb()
        {
            if(!CanRequestAction || !progress.infected || !progress.cleared || progress.essenceConsumed || progress.essenceExpired || Vector3.Distance(transform.position,essencePoint.position)>=2.5f)return false;
            TryCancelBasicAttack();
            BeginAction("Essence",1.4f,1.5f);return true;
        }
        void ReleaseAction()
        {
            released = true;
            switch (Action)
            {
                case "Basic Attack":
                    if(basicTarget && movement.Target==basicTarget && movement.CanHitTarget(basicTarget))basicTarget.TakeDamage(10);
                    basicTarget=null;break;
                case "Infection":
                    if (progress.Infect()) { Notice = "The walls have veins. Follow their heartbeat back through the tombs."; GetComponent<CryptSoundscape>()?.Cue("infection"); Save(); }
                    ApplyWorld(); break;
                case "Blood Burst":
                    if (!progress.PayBlood(CryptProgress.BurstCost,CryptProgress.BurstCorruption)) break;
                    burstReadyAt = Time.time + 3;
                    CryptEffects.Burst(Aim, red);
                    GetComponent<CryptSoundscape>()?.Cue("burst");
                    bool interrupted=ritual && ritual.TryInterrupt(Aim);
                    if(interrupted)interruptNoticeUntil=Time.time+6;
                    if (elite && elite.gameObject.activeSelf && Vector3.Distance(Aim,elite.transform.position) <= 3.2f) elite.ReceiveBurst(30);
                    Notice = interrupted?"Ritual interrupted. Blood Burst: -20 BP / +5 Corruption.":"Blood Burst released: -20 BP / +5 Corruption."; Save(); break;
                case "Potion":
                    progress.potions--; health.RestoreChapterHealth(health.Health + (progress.infected ? 25 : 45)); Save(); break;
                case "Regeneration":
                    if (progress.PayBlood(15,5)) { health.RestoreChapterHealth(health.Health + (progress.Fallen ? 45 : 35)); regenerationReadyAt=Time.time+6; } Save(); break;
                case "Essence":
                    if (!progress.essenceConsumed && !progress.essenceExpired) { progress.essenceConsumed = true; progress.GainBP(8); health.RestoreChapterHealth(health.Health+35); ApplyWorld(); Save(); }
                    Notice = "Essence absorbed. No Corruption gained."; break;
            }
        }
        public void OnPlayerDamaged()
        {
            if (health.IsDead) { Action = null;basicTarget=null; menu = false; CloseModal(); Notice = "Defeated. Press R to return to the checkpoint.";return; }
            if(Action=="Infection")return;
            if(!released && !string.IsNullOrEmpty(Action))Notice="Interrupted before release. No resource cost.";
            basicTarget=null;BeginAction("Hit",.18f,.18f);
        }
        public void TickHealthInput() { if (health.IsDead && Input.GetKeyDown(KeyCode.R)) Retry(); }
        public void Interact(string id)
        {
            if (!CanBeginAction) return;
            switch (id)
            {
                case "seal":
                    if (progress.infected) { Notice = "The seal is silent. The infection remains."; return; }
                    BeginAction("Infection", 3, 4.8f); CryptEffects.Burst(transform.position,red); GetComponent<CryptSoundscape>()?.Cue("infection"); break;
                case "cloth": progress.foundCloth=true;Save();OpenModal("A HUNTER'S TORN CLOTH", "A strip of familiar black fabric caught beneath the fallen stones.\n\nSomeone passed this way recently. The old seals were disturbed from within.");break;
                case "chains": progress.foundChains=true;Save();OpenModal("CHAINS WITHOUT PRISONERS", "The iron is worn bright where hands pulled against it. Small belongings lie among the links.\n\nThe missing villagers were brought down alive.");break;
                case "echo":
                    if(!progress.infected || progress.echoAttuned)break;
                    progress.echoAttuned=true;ApplyWorld();Save();GetComponent<CryptSoundscape>()?.Cue("attune");
                    Notice="The old seal answers. The northern crypt passage opens.";CryptEffects.Burst(transform.position,new Color(.6f,.08f,.12f),1.5f);break;
                case "checkpoint":
                    bool used=progress.infected?progress.afterCheckpointUsed:progress.beforeCheckpointUsed;
                    if(!used){if(progress.infected){progress.afterCheckpointUsed=true;progress.checkpoint=1;}else progress.beforeCheckpointUsed=true;health.RestoreChapterHealth(health.Health+20);Save();}
                    Notice = "Checkpoint recorded. Already used supplies do not return."; break;
                case "preparation": SetMenu(true); break;
                case "start": BeginBattle(); break;
                case "fragment":
                    if (progress.TakeFragment()) { Save(); ApplyWorld(); OpenModal("ANTIDOTE FRAGMENT — 1 / 3", "A sealed vial survived beneath the ritual altar.\n\nVoss searched for a cure before he surrendered to the power. His research is incomplete: the remaining pieces lie elsewhere in the castle.\n\nThis fragment cannot cure the infection on its own."); }
                    break;
                case "survivor":
                    if (!progress.cleared) { Notice = "The ritual guardian is still watching."; break; }
                    progress.survivorHeard = true; Save();
                    OpenModal("A VOICE IN THE DARK", "Most of us never left the altar. A few were kept alive.\n\nThere was a hunter here. He knew the symbols. I thought he had come to save us.\n\nFind his records. Please."); break;
                case "record": OpenModal("ELIAS VOSS — FIELD NOTES", "I once thought the first use would be the last.\n\nThe seal answers living blood. Do not mistake its gift for freedom. The cost remains, even when the pain has passed."); break;
                case "exit":
                    if (progress.fragment && progress.survivorHeard) OpenModal("CRYPT PROTOTYPE COMPLETE", "You survived the infection and broke the ritual shield.\n\nNext: the Ruined Chapel — purification, the truth about Voss, and Blood Mist Dash.\n\nRooms 02 / 03 / 06 are connection boundaries in this isolated prototype.");
                    else Notice = "Recover the antidote fragment and speak to the survivor first.";
                    break;
                case "return": Notice = "Return route to the Library. The connected 02 / 03 region is not part of this prototype."; break;
            }
        }
        public bool BeginBattle()
        {
            if(!progress.echoAttuned){Notice="Follow the revealed veins back to the old seal first.";return false;}
            if (!string.IsNullOrEmpty(Action) || ModalOpen || EvidenceInspection.IsOpen || health.IsDead || movement.IsDodging) return false;
            if (!progress.BeginCombat()) { Notice = "Equip Blood Burst before beginning the ritual fight."; return false; }
            menu = false; arenaGate.SetActive(true); elite.gameObject.SetActive(true); elite.ResetEncounter();
            ApplyPause();if(ritual)ritual.ResetEncounter();
            Notice = "Break the blood shield with Q. Basic hits restore a little BP, even against the shield.";
            Save(); return true;
        }
        public void Cleared()
        {
            if(!progress.cleared && elite)
            {
                Vector3 drop=elite.transform.position;
                if(NavMesh.SamplePosition(drop,out var sample,2,NavMesh.AllAreas))drop=sample.position;
                progress.hasEssencePosition=true;progress.essenceX=drop.x;progress.essenceY=drop.y;progress.essenceZ=drop.z;
                ApplyEssencePosition();
            }
            progress.Win(); arenaGate.SetActive(false); fragmentObject.SetActive(!progress.fragment);
            if(essenceVisual)essenceVisual.SetActive(!progress.essenceConsumed && !progress.essenceExpired);
            Notice = "Ritual silenced. Speak to the survivor and recover the antidote fragment."; Save();
            if(ritual)ritual.ResetEncounter();
            if(ritual)ritual.gameObject.SetActive(false);
        }
        public void Retry()
        {
            navigationNoticeUntil=interruptNoticeUntil=0;
            Action=null; basicTarget=null;menu=false; CloseModal(); burstReadyAt=regenerationReadyAt=0; progress.Fail(); health.RestoreForRetry(); movement.ResetAfterFailure();
            Warp(progress.checkpoint > 0 ? postInfectionSpawn.position : preInfectionSpawn.position);
            ApplyWorld(); Save(); Notice="Checkpoint restored. Infection and permanent consumptions retained.";
        }
        public void SetPreset(int index)
        {
            navigationNoticeUntil=interruptNoticeUntil=0;
            Action=null;basicTarget=null; menu=false; CloseModal(); progress=CryptProgress.Preset(index); health.RestoreForRetry(); movement.ResetAfterFailure(); burstReadyAt=regenerationReadyAt=0;
            Warp(index > 0 ? preparationSpawn.position : preInfectionSpawn.position); ApplyWorld(); Save();
            Notice="Development preset loaded. This uses a separate prototype save.";
        }
        public void Warp(Vector3 point)
        {
            if (NavMesh.SamplePosition(point,out var sample,3,NavMesh.AllAreas)) agent.Warp(sample.position);
        }
        public void ApplyWorld()
        {
            ApplyEssencePosition();
            if (arenaGate) arenaGate.SetActive(progress.InCombat);
            if (fragmentObject) fragmentObject.SetActive(progress.cleared && !progress.fragment);
            if (sealGlow) sealGlow.SetActive(!progress.infected);
            if(echoGate)echoGate.SetActive(!progress.echoAttuned);
            if(perception)perception.Apply();
            if(ritual)ritual.gameObject.SetActive(!progress.cleared);
            if(ritual && !progress.InCombat)ritual.ResetEncounter();
            if(essenceVisual)essenceVisual.SetActive(progress.cleared && !progress.essenceConsumed && !progress.essenceExpired);
            if (elite) { elite.gameObject.SetActive(!progress.cleared); if (!progress.cleared) elite.ResetEncounter(); }
        }
        void ApplyEssencePosition()
        {
            Vector3 drop=progress.hasEssencePosition?new Vector3(progress.essenceX,progress.essenceY,progress.essenceZ):new Vector3(0,0,45);
            if(essencePoint)essencePoint.position=drop;
            if(essenceVisual)essenceVisual.transform.position=drop+Vector3.up*.65f;
        }
        public void Save()
        {
            progress.savedHP=health ? health.Health : 100;
            Directory.CreateDirectory(SaveDirectory);
            string temp=SavePath+".tmp";
            File.WriteAllText(temp,JsonUtility.ToJson(progress,true));
            if (File.Exists(SavePath)) File.Replace(temp,SavePath,SavePath+".bak"); else File.Move(temp,SavePath);
        }
        public bool Load()
        {
            foreach(var path in new[]{SavePath,SavePath+".bak"})
            {
                if (!File.Exists(path)) continue;
                try
                {
                    var restored=JsonUtility.FromJson<CryptProgress>(File.ReadAllText(path));
                    if (restored==null || restored.schemaVersion<1 || restored.schemaVersion>3 || restored.committedC<0 || restored.committedC>100 || restored.potions<0 || restored.bp<0 || restored.fragment&&!restored.cleared || restored.infected&&restored.committedC<CryptProgress.FallenThreshold&&restored.permanentFallen) continue;
                    if(restored.hasEssencePosition && (float.IsNaN(restored.essenceX) || float.IsInfinity(restored.essenceX) || float.IsNaN(restored.essenceY) || float.IsInfinity(restored.essenceY) || float.IsNaN(restored.essenceZ) || float.IsInfinity(restored.essenceZ)))continue;
                    if(restored.schemaVersion==1 && restored.cleared)restored.echoAttuned=true;
                    restored.schemaVersion=3;
                    progress=restored; if(progress.InCombat || progress.savedHP<=0) progress.Fail();
                    progress.bp=Math.Min(progress.bp,progress.MaxBP); return true;
                }
                catch(Exception) { /* Try the previous coherent snapshot. */ }
            }
            return false;
        }
        void OnApplicationQuit() { if (health) Save(); }
        public void OpenModal(string title,string text)
        {
            modalTitle=title; modalText=text; movement.TakeManualControl();GetComponent<HunterGameplayAnimator>()?.SetState("Idle");
            if(backdrop) Destroy(backdrop);
            backdrop=ScreenCapture.CaptureScreenshotAsTexture();
            ApplyPause();
        }
        public void CloseModal() { modalTitle=null; modalText=null; if(backdrop) Destroy(backdrop); backdrop=null;ApplyPause(); }
        void SetMenu(bool value){menu=value;movement.TakeManualControl();GetComponent<HunterGameplayAnimator>()?.SetState("Idle");ApplyPause();}
        public bool TogglePreparation()
        {
            if(ModalOpen || EvidenceInspection.IsOpen)return false;
            if(Action=="Basic Attack")TryCancelBasicAttack();
            if(!string.IsNullOrEmpty(Action))return false;
            SetMenu(!menu);return true;
        }
        void ApplyPause()
        {
            if((menu || ModalOpen) && !ownsPause){previousTimeScale=Time.timeScale;ownsPause=true;Time.timeScale=0;}
            else if(!menu && !ModalOpen && ownsPause){ownsPause=false;Time.timeScale=previousTimeScale;}
        }
        void OnDestroy() { if(movement)movement.NavigationFailed-=OnNavigationFailed;if(backdrop) Destroy(backdrop);if(ownsPause)Time.timeScale=previousTimeScale; }

        void OnGUI()
        {
            if (!health || EvidenceInspection.IsOpen) return;
            GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1440f,Screen.height/900f,1));
            if(titleStyle==null)
            {
                titleStyle=new GUIStyle(GUI.skin.label){fontSize=28,fontStyle=FontStyle.Bold,wordWrap=true};
                textStyle=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};
                smallStyle=new GUIStyle(GUI.skin.label){fontSize=14,wordWrap=true};
            }
            GUI.skin.button.fontSize=16;
            Panel(new Rect(24,20,550,77)); GUI.color=gold;
            GUI.Label(new Rect(42,27,530,34),progress.echoAttuned && transform.position.z>30 ? "05 / THE LAST RITUAL" : "04 / BENEATH THE SEAL",titleStyle);
            GUI.color=Color.white; GUI.Label(new Rect(42,66,520,24),"CRYPT  /  VAMPIRE HUNTER",smallStyle);
            if((string.IsNullOrEmpty(Action) || Action=="Basic Attack") && GUI.Button(new Rect(1220,26,190,44),"Preparation / Esc"))TogglePreparation();
            Panel(new Rect(1098,115,312,178)); GUI.color=gold; GUI.Label(new Rect(1117,130,280,28),"OBJECTIVE",textStyle); GUI.color=Color.white;
            string objective=!progress.infected?"Follow the disturbed tombs. Investigate the ancient blood seal.":!progress.echoAttuned?"Return along the revealed veins. Attune the old seal near the entrance.":!progress.cleared?"Equip Blood Burst. Shatter the guardian's shield. Leave marked ground before the ritual pulse.":!progress.fragment?"Recover the antidote fragment.":!progress.survivorHeard?"Speak to the survivor.":"Follow the passage toward the Chapel.";
            GUI.Label(new Rect(1117,167,270,110),objective,textStyle);
            Panel(new Rect(24,790,1386,92));
            Bar(new Rect(43,811,235,12),health.Health/100f,new Color(.67f,.35f,.28f)); GUI.Label(new Rect(43,836,260,27),"HP  "+health.Health+" / 100",textStyle);
            if(progress.infected)
            {
                GUI.color=new Color(1,1,1,Action=="Infection"?Mathf.InverseLerp(.62f,.76f,ActionProgress):1);
                Bar(new Rect(310,811,235,12),progress.bp/(float)progress.MaxBP,red); GUI.Label(new Rect(310,836,260,27),"BP  "+progress.bp+" / "+progress.MaxBP,textStyle);
                GUI.color=new Color(1,1,1,Action=="Infection"?Mathf.InverseLerp(.76f,.94f,ActionProgress):1);
                Bar(new Rect(577,811,235,12),progress.EffectiveC/100f,new Color(.57f,.38f,.64f));
                GUI.Label(new Rect(577,836,300,27),"C  "+progress.EffectiveC+" / 100   "+(progress.permanentFallen?"FALLEN":progress.TemporaryFallen?"TEMPORARY":"INFECTED"),smallStyle);
                GUI.color=Color.white;
            }
            GUI.Label(new Rect(900,806,480,65),progress.infected?"Q  Blood Burst     Space  Dodge\n1  Potion ("+progress.potions+")    2  Regenerate    Hold E  Essence":"Left click  Move / Attack / Investigate\nWASD  Move    Space  Dodge    1  Potion",smallStyle);
            GUI.Label(new Rect(42,748,1040,38),Notice,textStyle);
            if(NavigationNotice!=null){GUI.color=gold;GUI.Label(new Rect(42,711,1040,34),NavigationNotice,textStyle);GUI.color=Color.white;}
            if(InterruptNotice!=null){GUI.color=gold;GUI.Label(new Rect(490,161,580,45),InterruptNotice,textStyle);GUI.color=Color.white;}
            if(!string.IsNullOrEmpty(Action) && Action!="Basic Attack" && Action!="Hit")
            {
                Panel(new Rect(495,635,450,75)); GUI.Label(new Rect(517,649,410,28),Action=="Infection"?"The seal awakens...":Action+"...",textStyle);
                Bar(new Rect(517,688,405,5),ActionProgress,red);
            }
            if(elite && progress.InCombat && elite.gameObject.activeSelf)
            {
                Panel(new Rect(480,28,480,66));
                GUI.Label(new Rect(500,36,440,25),elite.Shielded?"RITUAL GUARDIAN  /  BLOOD SHIELD":"RITUAL GUARDIAN  /  SHIELD BROKEN",smallStyle);
                Bar(new Rect(500,70,440,8),elite.HealthFraction,red);
            }
            if(ritual && ritual.Warning){GUI.color=new Color(1,.38f,.28f);GUI.Label(new Rect(490,113,580,45),"RITUAL PULSE — leave the marked ground",textStyle);GUI.color=Color.white;}
            if(Action=="Infection"){GUI.color=new Color(.18f,.015f,.025f,Mathf.Sin(ActionProgress*Mathf.PI)*.25f);GUI.DrawTexture(new Rect(0,0,1440,900),Texture2D.whiteTexture);GUI.color=Color.white;}
            if(menu) DrawPreparation();
            if(health.IsDead) { Panel(new Rect(410,320,620,165)); GUI.Label(new Rect(450,350,550,50),"THE CRYPT CLAIMED YOU",titleStyle); if(GUI.Button(new Rect(450,420,530,42),"Return to checkpoint / R"))Retry(); }
            if(ModalOpen)
            {
                GUI.color=new Color(.15f,.15f,.18f,1); if(backdrop) GUI.DrawTexture(new Rect(0,0,1440,900),backdrop,ScaleMode.StretchToFill); GUI.color=Color.white;
                Panel(new Rect(300,190,840,500)); GUI.color=gold; GUI.Label(new Rect(350,232,740,65),modalTitle,titleStyle); GUI.color=Color.white;
                GUI.Label(new Rect(350,325,740,235),modalText,textStyle);
                if(GUI.Button(new Rect(350,610,740,44),"Close / Esc"))CloseModal();
            }
            GUI.matrix=Matrix4x4.identity; GUI.color=Color.white;
        }
        void DrawPreparation()
        {
            Panel(new Rect(330,160,780,550)); GUI.color=gold;GUI.Label(new Rect(370,190,700,55),"PREPARATION",titleStyle);GUI.color=Color.white;
            GUI.Label(new Rect(370,255,700,85),progress.infected?"Blood Burst shatters the ritual shield.\n20 BP / +5 Corruption / 3 second cooldown.\nBasic hits restore 4 BP. Equipment changes require safety.":"The crypt lies beyond the library.\nInvestigate the seal and search for the missing villagers.\nYour torch reveals the path through the dark.",textStyle);
            if(!progress.InCombat && progress.infected && GUI.Button(new Rect(370,353,700,42),progress.burstEquipped?"Blood Burst equipped — click to unequip":"Equip Blood Burst")){progress.burstEquipped=!progress.burstEquipped;Save();}
            if(!progress.InCombat && progress.infected && !progress.cleared && Vector3.Distance(transform.position,preparationSpawn.position)<7 && GUI.Button(new Rect(370,407,700,42),"Begin ritual fight"))BeginBattle();
            GUI.Label(new Rect(370,474,700,28),"DEVELOPMENT ENTRIES — separate prototype save",smallStyle);
            string[] names={"04 / Human","05 / Ready","05 / BP = 0","05 / No Burst","05 / High C"};
            for(int i=0;i<5;i++){int index=i;if(GUI.Button(new Rect(370+i*141,514,135,48),names[i]))SetPreset(index);}
            if(GUI.Button(new Rect(370,615,700,42),"Return to the crypt"))SetMenu(false);
        }
        void Panel(Rect rect) { GUI.color=new Color(.025f,.03f,.04f,.94f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white; }
        void Bar(Rect rect,float amount,Color color){var tint=GUI.color;GUI.color=new Color(.12f,.12f,.14f,tint.a);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=new Color(color.r,color.g,color.b,color.a*tint.a);GUI.DrawTexture(new Rect(rect.x,rect.y,rect.width*Mathf.Clamp01(amount),rect.height),Texture2D.whiteTexture);GUI.color=tint;}
    }
}
