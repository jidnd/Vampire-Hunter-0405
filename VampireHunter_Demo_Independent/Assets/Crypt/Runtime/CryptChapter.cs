using System;
using System.IO;
using UnityEngine;
using UnityEngine.AI;

namespace VampireHunter.Crypt
{
    [DefaultExecutionOrder(-50)]
    [RequireComponent(typeof(DemoMovement), typeof(DemoHealth))]
    public sealed partial class CryptChapter : MonoBehaviour, IDemoChapterHooks, IDemoTimedCombatHooks, IDemoInputHooks
    {
        public CryptProgress progress = new CryptProgress();
        public CryptElite elite;
        public GameObject arenaGate, fragmentObject, sealGlow, essenceVisual;
        public Transform preInfectionSpawn, postInfectionSpawn, preparationSpawn, essencePoint;
        public string saveDirectoryOverride;
        [NonSerialized] public string saveRootOverride;
        public Material pulseMaterial;
        public Material bloodCoreMaterial;
        public Material telegraphMaterial;
        public GameObject echoGate;
        public CryptRitualPulse ritual;
        public CryptSetPieces setPieces;
        public CryptPerception perception;
        public bool autoLoad = true;
        public string Notice { get; private set; } = "Descend into the crypt. Investigate the ancient seal.";
        public string Action { get; private set; }
        public bool ModalOpen => modalTitle != null;
        public bool CompletionOpen { get; private set; }
        public bool PreparationOpen => menu;
        int CurrentRoom => progress.echoAttuned && transform.position.z > 33.5f ? 5 : 4;
        public bool InBattlePreparationArea
        {
            get
            {
                if(!preparationSpawn || !arenaGate || !agent || Vector3.Distance(transform.position,preparationSpawn.position)>=7)return false;
                var barrier=arenaGate.GetComponent<BoxCollider>();
                if(!barrier)return false;
                // Collider.bounds is empty while the gate is inactive; use its authored local box.
                float side=Vector3.Dot(preparationSpawn.position-barrier.transform.position,barrier.transform.forward)>=0?1:-1;
                Vector3 insideFace=barrier.transform.TransformPoint(barrier.center+Vector3.forward*(barrier.size.z*.5f*side));
                return Vector3.Dot(transform.position-insideFace,barrier.transform.forward*side)>agent.radius+.05f;
            }
        }
        public string NavigationNotice => Time.unscaledTime<navigationNoticeUntil?navigationNotice:null;
        public string InterruptNotice => Time.time < interruptNoticeUntil
            ? (doubleBreak ? "SHIELD SHATTERED / RITUAL INTERRUPTED" : "RITUAL INTERRUPTED — source silenced") : null;
        public bool CanBeginAction => CombatActionReady && !DemoGameplayGate.InputBlocked && health && !health.IsDead && !BlocksActions && movement && !movement.IsDodging;
        bool CanRequestAction => CombatActionReady && !SessionBlocked && !DemoGameplayGate.InputBlocked && health && !health.IsDead && !menu && !ModalOpen && !EvidenceInspection.IsOpen && movement && !movement.IsDodging && (string.IsNullOrEmpty(Action) || Action=="Basic Attack");
        public bool BasicAttackPending => Action=="Basic Attack" && !released;
        public bool CombatActionReady => !GetComponent<CryptCombatDriver>() || GetComponent<CryptCombatDriver>().ChapterActionReady;
        public bool InspectingMotion {get;private set;}
        public void SetMotionInspection(bool value){InspectingMotion=value;ApplyPause();}
        float presentationProgress=-1;
        public float ActionProgress => string.IsNullOrEmpty(Action)?0:Action=="Infection" && presentationProgress>=0?presentationProgress:Mathf.Clamp01((Time.time-actionStarted)/Mathf.Max(.01f,actionDuration));
        public bool BlocksActions => SessionBlocked || DemoGameplayGate.WorldBlocked || !string.IsNullOrEmpty(Action) || ModalOpen || menu || EvidenceInspection.IsOpen;
        public bool BurstReady => Time.time >= burstReadyAt;
        public Vector3 Aim { get; set; }
        DemoMovement movement;
        DemoHealth health;
        NavMeshAgent agent;
        DemoEnemy basicTarget;
        GameObject burstAim;
        public bool HasBurstAim => burstAim && burstAim.activeSelf;
        string navigationNotice;
        float navigationNoticeUntil,interruptNoticeUntil;
        float releaseAt, finishAt, burstReadyAt, regenerationReadyAt,actionStarted,actionDuration,previousTimeScale;
        bool ownsPause;
        bool doubleBreak;
        bool released, menu;
        string modalTitle, modalText;
        Texture2D backdrop;
        GUIStyle titleStyle, textStyle, smallStyle;
        readonly Color gold = new Color(.8f,.66f,.4f), red = new Color(.72f,.15f,.19f);
        public bool DevelopmentSession { get; private set; }
        public bool DevelopmentEntriesEnabled {
            get {
#if UNITY_EDITOR
                return true;
#elif DEVELOPMENT_BUILD
                return Array.IndexOf(Environment.GetCommandLineArgs(),"--crypt-dev-tools")>=0;
#else
                return false;
#endif
            }
        }
        public string SaveDirectory => string.IsNullOrEmpty(saveDirectoryOverride) ? Path.Combine(string.IsNullOrEmpty(saveRootOverride)?Path.Combine(Application.persistentDataPath,"CryptPrototype"):saveRootOverride,DevelopmentSession?"Development":"") : saveDirectoryOverride;
        string SavePath => Path.Combine(SaveDirectory,"crypt-v1.json");

        void Start()
        {
            movement = GetComponent<DemoMovement>(); health = GetComponent<DemoHealth>(); agent = GetComponent<NavMeshAgent>();
            movement.NavigationFailed+=OnNavigationFailed;
            CryptEffects.Template=pulseMaterial;
            CryptEffects.BloodTemplate=bloodCoreMaterial;
            CryptEffects.TelegraphTemplate=telegraphMaterial;
            if (autoLoad) Load();
            SyncPresentationStore();
            health.RestoreChapterHealth(progress.savedHP);
            ApplyWorld();
            if (autoLoad) RestoreSavedLocation();
            Notice=ProgressNotice();
        }
        void OnNavigationFailed(string reason){navigationNotice=reason+" Try another approach or investigate the sealed passage.";navigationNoticeUntil=Time.unscaledTime+4;}
        public bool BlocksWorldClick(Vector2 point)
        {
            return !CanRequestAction || IsHudPoint(point);
        }
        void Update()
        {
            if(SessionBlocked){ProcessSessionInput();return;}
            if (DemoGameplayGate.InputBlocked || EvidenceInspection.IsOpen || Time.frameCount <= EvidenceInspection.BlockWorldInputThroughFrame) return;
            ReadAndProcessInput();
            if (health.IsDead) return;
            if (!string.IsNullOrEmpty(Action))
            {
                if (!released && Time.time >= releaseAt) ReleaseAction();
                if (Time.time >= finishAt) { Action = null; GetComponent<HunterGameplayAnimator>()?.SetState("Idle"); }
                return;
            }
            if (BlocksActions) return;
            int room=CurrentRoom;
            if(!progress.InCombat && progress.resumeRoom!=room){progress.resumeRoom=room;Save();}
            if (progress.infected && !progress.cleared && transform.position.z > 23 && progress.checkpoint < 1) { progress.checkpoint = 1; Save(); }
        }
        void BeginAction(string name, float release, float duration)
        {
            GetComponent<CryptCombatDriver>()?.SuspendForChapter();
            ClearBurstAim();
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
            if(RejectUnstartedGuardian(target))return false;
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
            if(RejectPreparationBurst(point))return false;
            var status=GetSkillStatus(CryptSkill.BloodBurst);
            if(!status.Available){Notice=status.Reason;return false;}
            Vector3 delta = point - transform.position; delta.y = 0;
            if (delta.magnitude > 8 || Physics.Linecast(transform.position + Vector3.up, point + Vector3.up * .2f, out var obstruction) && !obstruction.collider.GetComponent<DemoEnemy>())
            { Notice = "Aim at visible ground within 8 metres."; return false; }
            if(delta.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(delta);
            TryCancelBasicAttack();
            Aim = point; BeginAction("Blood Burst", .5f, .85f); burstAim=CryptEffects.AimTelegraph(Aim,3.2f,.5f); return true;
        }
        public bool TryHeal(bool blood)
        {
            var status=GetSkillStatus(blood?CryptSkill.Regeneration:CryptSkill.Potion);
            if(!status.Available){Notice=status.Reason;return false;}
            TryCancelBasicAttack();BeginAction(blood ? "Regeneration" : "Potion", 1.2f, 1.35f); return true;
        }
        public bool EssenceInRange => progress.infected && progress.cleared && !progress.essenceConsumed && !progress.essenceExpired &&
            essencePoint && Vector3.Distance(transform.position,essencePoint.position)<2.5f;
        public bool EssenceVisible => EssenceInRange && !Physics.Linecast(transform.position+Vector3.up,
            essencePoint.position+Vector3.up*.6f,1<<8,QueryTriggerInteraction.Ignore);
        public bool TryAbsorb()
        {
            if(!CanRequestAction || !EssenceInRange)return false;
            if(!EssenceVisible){Notice="The essence is behind an obstacle. Move around it before absorbing.";return false;}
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
                    ClearBurstAim();
                    if(RejectPreparationBurst(Aim))break;
                    int beforeCorruption=progress.EffectiveC;
                    if (!progress.PayBlood(CryptProgress.BurstCost,CryptProgress.BurstCorruption)) break;
                    int paidCorruption=progress.EffectiveC-beforeCorruption;
                    burstReadyAt = Time.time + 3;
                    CryptEffects.Burst(Aim,new Color(.8f,.025f,.04f));
                    GetComponent<CryptSoundscape>()?.Cue("burst");
                    bool interrupted=ritual && ritual.TryInterrupt(Aim);
                    bool shieldBroken = elite && elite.gameObject.activeSelf &&
                        Vector3.Distance(Aim,elite.transform.position) <= 3.2f && elite.ReceiveBurst(30);
                    if (interrupted)
                    {
                        doubleBreak = shieldBroken;
                        interruptNoticeUntil = Time.time + 6;
                        if (doubleBreak && setPieces)
                            setPieces.ShowDoubleBreak(elite.transform.position + Vector3.up, ritual.transform.position + Vector3.up * .7f);
                    }
                    if (!progress.cleared)
                        Notice = (interrupted ? "Ritual interrupted. Blood Burst:" : "Blood Burst released:") + " -20 BP / +" + paidCorruption + " Corruption.";
                    Save();
                    break;
                case "Potion":
                    GetComponent<CryptSoundscape>()?.Cue("heal");progress.potions--; health.RestoreChapterHealth(health.Health + (progress.infected ? 25 : 45)); Save(); break;
                case "Regeneration":
                    if (progress.PayBlood(15,5)) { GetComponent<CryptSoundscape>()?.Cue("regeneration");health.RestoreChapterHealth(health.Health + (progress.Fallen ? 45 : 35)); regenerationReadyAt=Time.time+6; } Save(); break;
                case "Essence":
                    if (!progress.essenceConsumed && !progress.essenceExpired) { GetComponent<CryptSoundscape>()?.Cue("absorb");progress.essenceConsumed = true; progress.GainBP(8); health.RestoreChapterHealth(health.Health+35); ApplyWorld(); Save(); }
                    Notice = "Essence absorbed. No Corruption gained."; break;
            }
        }
        public void OnPlayerDamaged()
        {
            if (health.IsDead) { if(setPieces)setPieces.ResetTransient();ClearBurstAim();Action = null;basicTarget=null; menu = false; CloseModal(); Notice = GetComponent<CryptCombatDriver>()?"Defeated. Press Enter to return to the checkpoint.":"Defeated. Press R to return to the checkpoint.";return; }
            if(Action=="Infection")return;
            if(GetComponent<CryptCombatDriver>()){ClearBurstAim();Action=null;basicTarget=null;return;}
            if(!released && !string.IsNullOrEmpty(Action))Notice="Interrupted before release. No resource cost.";
            basicTarget=null;BeginAction("Hit",.18f,.18f);
        }
        public void TickHealthInput() { if (!SessionBlocked && !DemoGameplayGate.InputBlocked && health.IsDead && Input.GetKeyDown(GetComponent<CryptCombatDriver>()?KeyCode.Return:KeyCode.R)) Retry(); }
        public void Interact(string id)
        {
            if (!CanBeginAction) return;
            switch (id)
            {
                case "seal":
                    if (progress.infected) { Notice = ProgressNotice(); return; }
                    BeginAction("Infection", 3, 4.8f); if(!movement.viewCamera.GetComponent<CryptCinematics>())CryptEffects.Burst(transform.position,new Color(.6f,.04f,.07f)); GetComponent<CryptSoundscape>()?.Cue("infection");
                    PlayExistingInfection();break;
                case "cloth": progress.foundCloth=true;Save();OpenModal("A HUNTER'S TORN CLOTH", "A strip of familiar black fabric caught beneath the fallen stones.\n\nSomeone passed this way recently. The old seals were disturbed from within.");break;
                case "chains": progress.foundChains=true;Save();OpenModal("CHAINS WITHOUT PRISONERS", "The iron is worn bright where hands pulled against it. Small belongings lie among the links.\n\nThe missing villagers were brought down alive.");break;
                case "echo":
                    if(!progress.infected)break;
                    if (setPieces && setPieces.PassageOpening) break;
                    if(progress.echoAttuned){Notice=ProgressNotice();break;}
                    progress.echoAttuned = true;
                    if (setPieces) setPieces.OpenPassage();
                    ApplyWorld();
                    Save();
                    if (setPieces) Notice = "The old seal answers. Follow the light toward the northern gate.";
                    else OnPassageOpened();
                    break;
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
                    if (!progress.cleared) Notice = "Defeat the ritual guardian before leaving.";
                    else if (!progress.fragment) Notice = "Recover the antidote fragment from the altar.";
                    else if (!progress.survivorHeard) Notice = "Speak to the survivor on the right.";
                    else
                    {
                        OpenModal("04 / 05 COMPLETE",
                            "Ritual guardian defeated\nAntidote fragment 1 / 3 saved\nSurvivor testimony saved\n\nYou can keep exploring the crypt. The playtest ends at this passage.");
                        CompletionOpen = true;
                    }
                    break;
                case "return": Notice = "This 04 / 05 playtest begins here. The Library is not included."; break;
            }
        }
        public bool BeginBattle()
        {
            if(SessionBlocked || DemoGameplayGate.InputBlocked)return false;
            if(!progress.echoAttuned){Notice="Follow the revealed veins back to the old seal first.";return false;}
            if(!InBattlePreparationArea){Notice="Enter the ritual hall and its preparation area before beginning the fight.";return false;}
            var arrival=movement.viewCamera.GetComponent<CryptCinematics>();
            if(autoLoad && arrival && !arrival.GuardianSeen && !progress.cleared && !progress.InCombat && progress.echoAttuned)
            {
                if(menu)SetMenu(false);
                if(arrival.PlayGuardian()){Notice="Prepare before approaching the ritual.";return false;}
            }
            if (!string.IsNullOrEmpty(Action) || ModalOpen || EvidenceInspection.IsOpen || health.IsDead || movement.IsDodging) return false;
            if (!progress.BeginCombat()) { Notice = "Equip Blood Burst before beginning the ritual fight."; return false; }
            progress.resumeRoom = 5;
            menu = false; arenaGate.SetActive(true); elite.gameObject.SetActive(true); elite.ResetEncounter();
            ApplyPause();if(ritual)ritual.ResetEncounter();
            Notice = "Break the blood shield with Q. Basic hits restore a little BP, even against the shield.";
            Save(); return true;
        }
        public void OnPassageOpened() => Notice = "The northern passage is open. Continue north to the ritual hall.";
        void PlayExistingInfection()
        {
            var presentation=movement.viewCamera.GetComponent<DemoPresentation>();
            if(!presentation)return;
            var animator=GetComponentInChildren<Animator>();var mode=animator?animator.updateMode:AnimatorUpdateMode.Normal;
            System.Action restore=()=>{if(!this)return;presentationProgress=-1;Action=null;if(animator)animator.updateMode=mode;GetComponent<HunterGameplayAnimator>()?.SetState("Idle");};
            var cinematic=movement.viewCamera.GetComponent<CryptCinematics>();
            if(cinematic && cinematic.PlayInfection(t=>
            {
                presentationProgress=t;if(t>=7f/CryptCinematics.InfectionSeconds && !released)ReleaseAction();
            },()=>{if(!released)ReleaseAction();restore();},restore))return;
            bool playing=presentation.Play("crypt.infection.v1",4.8f,t=>
            {
                presentationProgress=t;
                if(t>=3f/4.8f && !released)ReleaseAction();
            },()=>{if(!released)ReleaseAction();restore();},()=>restore(),true);
            if(playing){if(animator)animator.updateMode=AnimatorUpdateMode.UnscaledTime;presentation.Subtitle="The seal awakens...";}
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
            if(SessionBlocked)return;
            bool returnToPreparation = progress.echoAttuned &&
                (progress.InCombat || CurrentRoom == 5);
            if (setPieces) setPieces.ResetTransient();
            ClearBurstAim();
            navigationNoticeUntil=interruptNoticeUntil=0;
            Action=null; basicTarget=null;menu=false; CloseModal(); burstReadyAt=regenerationReadyAt=0; progress.Fail(); health.RestoreForRetry(); movement.ResetAfterFailure();
            progress.resumeRoom = returnToPreparation ? 5 : 4;
            ApplyWorld();
            RestoreSavedLocation();
            Save();
            Notice = returnToPreparation
                ? "05 preparation restored. When ready, begin the ritual fight again."
                : "Checkpoint restored. Infection and permanent consumptions retained.";
        }
        public void SetPreset(int index)
        {
            if(SessionBlocked || DemoGameplayGate.WorldBlocked)return;
            if(index<0 || index>4)throw new ArgumentOutOfRangeException(nameof(index));
            if(!DevelopmentSession && string.IsNullOrEmpty(saveDirectoryOverride))Save();
            DevelopmentSession=true;
            SyncPresentationStore();
            ClearBurstAim();
            navigationNoticeUntil=interruptNoticeUntil=0;
            Action=null;basicTarget=null; menu=false; CloseModal(); progress=CryptProgress.Preset(index); health.RestoreForRetry(); movement.ResetAfterFailure(); burstReadyAt=regenerationReadyAt=0;
            if (setPieces) setPieces.ResetTransient(true);
            Warp(index > 0 ? preparationSpawn.position : preInfectionSpawn.position); ApplyWorld(); Save();
            Notice="Development preset loaded. Normal play progress is protected.";
        }
        public void ReturnToNormalSave()
        {
            if(SessionBlocked || !DevelopmentSession || DemoGameplayGate.WorldBlocked)return;
            ClearBurstAim();Action=null;basicTarget=null;menu=false;CloseModal();
            DevelopmentSession=false;progress=new CryptProgress();Load();
            if (setPieces) setPieces.ResetTransient(true);
            SyncPresentationStore();
            health.RestoreChapterHealth(progress.savedHP);movement.ResetAfterFailure();
            GetComponent<CryptCombatDriver>()?.HealthRestored(health.Health,true);
            burstReadyAt=regenerationReadyAt=0;navigationNoticeUntil=interruptNoticeUntil=0;
            ApplyWorld();RestoreSavedLocation();
            Notice=SaveRecoveryRequired?"Your normal save could not be read.":"Normal play save restored.";
            ApplyPause();
        }
        public void Warp(Vector3 point)
        {
            if (NavMesh.SamplePosition(point,out var sample,3,NavMesh.AllAreas)){agent.Warp(sample.position);GetComponent<CryptCombatDriver>()?.Teleport(sample.position);}
        }
        public void RestoreSavedLocation()
        {
            Warp(progress.infected?(progress.resumeRoom==5?preparationSpawn.position:postInfectionSpawn.position):preInfectionSpawn.position);
        }
        void SyncPresentationStore()
        {
            var presentation=movement && movement.viewCamera?movement.viewCamera.GetComponent<DemoPresentation>():null;
            if(presentation)
            {
                presentation.SaveDirectoryOverride=Path.Combine(SaveDirectory,"Presentations");
                presentation.GetComponent<CryptCinematics>()?.RefreshWatchedState();
            }
        }
        public void ApplyWorld()
        {
            ApplyEssencePosition();
            if (arenaGate) arenaGate.SetActive(progress.InCombat);
            if (fragmentObject) fragmentObject.SetActive(progress.cleared && !progress.fragment);
            if (sealGlow) sealGlow.SetActive(!progress.infected);
            if(echoGate)echoGate.SetActive(!progress.echoAttuned || (setPieces && setPieces.PassageOpening));
            if(setPieces)setPieces.SyncPassage();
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
        void OnApplicationQuit() { if (health) Save(); }
        public void OpenModal(string title,string text)
        {
            CompletionOpen=false;
            GetComponent<CryptCombatDriver>()?.CloseInspection();
            modalTitle=title; modalText=text; movement.TakeManualControl();
            if(!GetComponent<CryptCombatDriver>())GetComponent<HunterGameplayAnimator>()?.SetState("Idle");
            if(backdrop) Destroy(backdrop);
            // Batch validation has no presented screen buffer to capture.
            backdrop=Application.isBatchMode?null:ScreenCapture.CaptureScreenshotAsTexture();
            ApplyPause();
        }
        public void CloseModal() { CompletionOpen=false;modalTitle=null; modalText=null; if(backdrop) Destroy(backdrop); backdrop=null;ApplyPause(); }
        void SetMenu(bool value)
        {
            if(value && (SessionBlocked || health.IsDead))return;
            var combat=GetComponent<CryptCombatDriver>();
            if(value)combat?.CloseInspection();
            menu=value;movement.TakeManualControl();
            // Pausing must preserve committed strikes, hit de-duplication and their remaining motion.
            if(!combat)GetComponent<HunterGameplayAnimator>()?.SetState("Idle");
            ApplyPause();
        }
        public bool TogglePreparation()
        {
            if(SessionBlocked || health.IsDead || DemoGameplayGate.InputBlocked || ModalOpen || EvidenceInspection.IsOpen)return false;
            if(Action=="Basic Attack")TryCancelBasicAttack();
            if(!string.IsNullOrEmpty(Action))return false;
            SetMenu(!menu);return true;
        }
        void ApplyPause()
        {
            bool paused=menu || ModalOpen || SessionBlocked || InspectingMotion;
            GetComponent<CryptSoundscape>()?.RefreshPause();
            if(paused)GetComponent<CryptCombatDriver>()?.PauseImmediately();
            if(paused && !ownsPause && !DemoPresentation.Active){previousTimeScale=Time.timeScale;ownsPause=true;Time.timeScale=0;}
            else if(!paused && ownsPause){ownsPause=false;Time.timeScale=previousTimeScale;}
        }
        void ClearBurstAim(){if(burstAim){burstAim.SetActive(false);Destroy(burstAim);}burstAim=null;}
        void OnDestroy() { ReleaseSessionPause();ClearBurstAim();if(movement)movement.NavigationFailed-=OnNavigationFailed;if(backdrop) Destroy(backdrop);if(ownsPause)Time.timeScale=previousTimeScale; }

        void OnGUI()
        {
            if(health && DrawSessionOverlay())return;
            if (!health || DemoPresentation.Active || EvidenceInspection.IsOpen) return;
            GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1440f,Screen.height/900f,1));
            if(titleStyle==null)
            {
                titleStyle=new GUIStyle(GUI.skin.label){fontSize=28,fontStyle=FontStyle.Bold,wordWrap=true};
                textStyle=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};
                smallStyle=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};
            }
            GUI.skin.button.fontSize=16;
            Panel(ChapterHud); GUI.color=gold;
            GUI.Label(new Rect(42,27,390,34),CurrentRoom==5 ? "05 / THE LAST RITUAL" : "04 / BENEATH THE SEAL",titleStyle);
            GUI.color=Color.white; GUI.Label(new Rect(42,66,390,24),"CRYPT  /  VAMPIRE HUNTER",smallStyle);
            if(!health.IsDead && ShowPreparationButton && GUI.Button(PreparationButton,"Preparation / Esc"))TogglePreparation();
            Panel(ObjectiveHud); GUI.color=gold; GUI.Label(new Rect(1117,130,280,28),"OBJECTIVE / "+ObjectivePhase,smallStyle); GUI.color=Color.white;
            GUI.Label(new Rect(1117,167,270,110),ObjectiveText,textStyle);
            Panel(StatusHud);
            Bar(new Rect(43,811,235,12),health.Health/100f,new Color(.67f,.35f,.28f)); GUI.Label(new Rect(43,830,235,27),"HP  "+health.Health+" / 100",textStyle);
            if(progress.infected)
            {
                GUI.color=new Color(1,1,1,Action=="Infection"?Mathf.InverseLerp(.62f,.76f,ActionProgress):1);
                Bar(new Rect(310,811,235,12),progress.bp/(float)progress.MaxBP,red); GUI.Label(new Rect(310,836,260,27),"BP  "+progress.bp+" / "+progress.MaxBP,textStyle);
                GUI.color=new Color(1,1,1,Action=="Infection"?Mathf.InverseLerp(.76f,.94f,ActionProgress):1);
                Bar(new Rect(577,811,235,12),progress.EffectiveC/100f,new Color(.57f,.38f,.64f));
                GUI.Label(new Rect(577,836,300,27),"C  "+progress.EffectiveC+" / 100   "+(progress.permanentFallen?"FALLEN":progress.TemporaryFallen?"TEMPORARY":"INFECTED"),smallStyle);
                GUI.color=Color.white;
            }
            DrawSkillHUD();
            DrawUnifiedCombatHUD();
            GUI.Label(new Rect(42,748,1040,38),Notice,textStyle);
            if(NavigationNotice!=null){GUI.color=gold;GUI.Label(new Rect(42,711,1040,34),NavigationNotice,textStyle);GUI.color=Color.white;}
            if(InterruptNotice!=null){GUI.color=gold;GUI.Label(new Rect(490,161,580,45),InterruptNotice,textStyle);GUI.color=Color.white;}
            if(ShowMemoryHud)
            {
                Panel(MemoryHud);
                GUI.color=gold;
                GUI.Label(new Rect(472,723,496,29), "A trace of the villagers. They were led north.", smallStyle);
                GUI.color=Color.white;
            }
            if (RitualHint != null)
            {
                GUI.color = gold;
                GUI.Label(new Rect(490, 153, 600, 45), RitualHint, smallStyle);
                GUI.color = Color.white;
            }
            if(ShowActionHud)
            {
                Panel(ActionHud); GUI.Label(new Rect(517,649,410,28),Action=="Infection"?"The seal awakens...":Action+"...",textStyle);
                Bar(new Rect(517,688,405,5),ActionProgress,red);
            }
            if(ShowGuardianHud)
            {
                Panel(GuardianHud);
                GUI.Label(new Rect(500,36,440,25),elite.Shielded?"RITUAL GUARDIAN  /  BLOOD SHIELD":"RITUAL GUARDIAN  /  SHIELD BROKEN",smallStyle);
                Bar(new Rect(500,70,440,8),elite.HealthFraction,red);
                var indicator=GetComponent<CryptTargetIndicator>();
                if(indicator && indicator.Visible){GUI.color=gold;GUI.Label(new Rect(500,96,440,18),"TARGET / "+indicator.Mode,smallStyle);GUI.color=Color.white;}
            }
            if(ritual && ritual.Warning){GUI.color=new Color(1,.38f,.28f);GUI.Label(new Rect(490,113,580,45),"RITUAL PULSE — leave the marked ground",textStyle);GUI.color=Color.white;}
            if(Action=="Infection"){GUI.color=new Color(.18f,.015f,.025f,Mathf.Sin(ActionProgress*Mathf.PI)*.25f);GUI.DrawTexture(new Rect(0,0,1440,900),Texture2D.whiteTexture);GUI.color=Color.white;}
            if(menu) DrawPreparation();
            if(health.IsDead) { Panel(new Rect(410,320,620,165)); GUI.Label(new Rect(450,350,550,50),"THE CRYPT CLAIMED YOU",titleStyle); if(GUI.Button(new Rect(450,420,530,42),GetComponent<CryptCombatDriver>()?"Return to checkpoint / Enter":"Return to checkpoint / R"))Retry(); }
            if(ModalOpen)
            {
                GUI.color=new Color(.15f,.15f,.18f,1); if(backdrop) GUI.DrawTexture(new Rect(0,0,1440,900),backdrop,ScaleMode.StretchToFill); GUI.color=Color.white;
                Panel(new Rect(300,190,840,500)); GUI.color=gold; GUI.Label(new Rect(350,232,740,65),modalTitle,titleStyle); GUI.color=Color.white;
                GUI.Label(new Rect(350,325,740,235),modalText,textStyle);
                if (CompletionOpen)
                {
                    if (GUI.Button(new Rect(350,610,350,44),"Continue exploring / Esc")) CloseModal();
                    if (GUI.Button(new Rect(720,610,370,44),"End playtest")) EndPlaytest();
                }
                else if(GUI.Button(new Rect(350,610,740,44),"Close / Esc"))CloseModal();
            }
            DrawInteractionHint();GUI.matrix=Matrix4x4.identity; GUI.color=Color.white;
            DrawSaveNotice();
        }
        void EndPlaytest()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        void DrawPreparation()
        {
            Panel(new Rect(330,150,780,600)); GUI.color=gold;GUI.Label(new Rect(370,180,700,55),"PREPARATION / CONTROLS",titleStyle);GUI.color=Color.white;
            GUI.Label(new Rect(370,242,700,78),PreparationGuidance,textStyle);
            GUI.Label(new Rect(370,329,700,72),FullControls,new GUIStyle(smallStyle){fontSize=14});
            if(!progress.InCombat && progress.infected && GUI.Button(new Rect(370,416,700,38),progress.burstEquipped?"Blood Burst equipped — click to unequip":"Equip Blood Burst")){progress.burstEquipped=!progress.burstEquipped;Save();}
            if(!progress.InCombat && progress.infected && !progress.cleared && InBattlePreparationArea && GUI.Button(new Rect(370,462,700,38),"Begin ritual fight"))BeginBattle();
            if(DevelopmentEntriesEnabled)
            {
                GUI.Label(new Rect(370,514,700,28),"DEVELOPMENT ENTRIES / isolated saves / F8 motion library",smallStyle);
                string[] names={"04 / Human","05 / Ready","05 / BP = 0","05 / No Burst","05 / High C"};
                for(int i=0;i<5;i++){int index=i;if(GUI.Button(new Rect(370+i*141,548,135,40),names[i]))SetPreset(index);}
            }
            if(DevelopmentSession && GUI.Button(new Rect(370,604,700,35),"Restore normal play save"))ReturnToNormalSave();
            if(GUI.Button(new Rect(370,660,700,42),"Return to the crypt"))SetMenu(false);
        }
        void Panel(Rect rect) { GUI.color=new Color(.025f,.03f,.04f,.94f);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=Color.white; }
        void Bar(Rect rect,float amount,Color color){var tint=GUI.color;GUI.color=new Color(.12f,.12f,.14f,tint.a);GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=new Color(color.r,color.g,color.b,color.a*tint.a);GUI.DrawTexture(new Rect(rect.x,rect.y,rect.width*Mathf.Clamp01(amount),rect.height),Texture2D.whiteTexture);GUI.color=tint;}
    }
}
