using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using VampireHunter.Crypt;

public sealed partial class CryptCinematicVerificationDriver
{
    CryptInputFrame interactionFrame;
    Vector2 InteractionPointer(Vector3 point)
    {
        var camera=Camera.main;camera.transform.position=chapter.transform.position+camera.GetComponent<DemoCamera>().offset;camera.transform.LookAt(chapter.transform.position);Physics.SyncTransforms();
        return camera.WorldToScreenPoint(point);
    }
    IEnumerator ClickFrame(Vector2 point){interactionFrame=new CryptInputFrame{Click=true,Pointer=point};yield return null;interactionFrame=default;}
    IEnumerator InteractionChecks()
    {
        var oldInput=chapter.InputOverride;chapter.InputOverride=()=>interactionFrame;
        try
        {
            var plinth=GameObject.Find("Carved circular blood-seal plinth");
            Check(plinth.GetComponent<MeshCollider>() && !plinth.GetComponent<CapsuleCollider>() && plinth.GetComponent<Collider>().bounds.size.y<.5f,"blood-seal collision follows the low stone mesh instead of an invisible tall capsule");
            Check(UnityEngine.Object.FindObjectsOfType<CryptClickTarget>().Where(p=>p.name.Contains("click surface")).All(p=>p.gameObject.layer==2),"flat click surfaces stay out of ordinary skill and attack line-of-sight rays");
            Fresh(0,"hidden-echo");chapter.Warp(new Vector3(-2.4f,0,8));yield return null;yield return null;yield return null;
            Check(chapter.InteractionHintAt(InteractionPointer(new Vector3(-2.4f,.24f,10)))==null,"Human cannot discover an old-seal interaction through its hidden click surface");
            int sample=0;
            foreach(var point in new[]{new Vector3(0,.4f,21),new Vector3(1.9f,.055f,21),new Vector3(-1.9f,.055f,21)})
            {
                Fresh(0,"click-blood-"+sample);chapter.Warp(new Vector3(0,0,sample==0?16:18.8f));yield return null;yield return null;yield return null;
                Vector2 pointer=InteractionPointer(point);
                Check(!chapter.IsHudPoint(pointer) && chapter.InteractionHintAt(pointer)?.Contains("investigate")==true,"visible blood-seal center or ring presents an investigation hint / sample="+sample);
                yield return ClickFrame(pointer);float deadline=Time.realtimeSinceStartup+4;
                while(sequence.Current!=CryptSequence.Infection && Time.realtimeSinceStartup<deadline)yield return null;
                Check(sequence.Current==CryptSequence.Infection,"real sampled mouse click approaches and starts infection without calling Interact directly / sample="+sample);
                Check(!chapter.progress.infected && chapter.progress.committedC==10,"the click does not pay infection before its original event point / sample="+sample);
                presentation.Cancel();yield return null;yield return null;yield return null;sample++;
            }
            sample=0;
            foreach(var point in new[]{new Vector3(-2.4f,.24f,10),new Vector3(-3.15f,.16f,10)})
            {
                Fresh(1,"click-echo-"+sample);chapter.progress.echoAttuned=false;chapter.ApplyWorld();chapter.Warp(new Vector3(-2.4f,0,5));yield return null;yield return null;yield return null;
                var pointer=InteractionPointer(point);
                Check(chapter.InteractionHintAt(pointer)?.Contains("attune")==true,"old-seal stone or visible left ring is labeled as clickable / sample="+sample);
                yield return ClickFrame(pointer);float deadline=Time.realtimeSinceStartup+4+CryptSetPieces.PassageDuration;
                while ((!chapter.progress.echoAttuned || chapter.echoGate.activeSelf) && Time.realtimeSinceStartup < deadline) yield return null;
                Check(chapter.progress.echoAttuned && !chapter.echoGate.activeSelf && chapter.progress.bp==20 && chapter.progress.committedC==25,"mouse click walks to and attunes the old seal exactly once without another cost / sample="+sample);sample++;
            }
            Fresh(1,"click-completed");chapter.Warp(new Vector3(-2.4f,0,8));yield return null;yield return null;yield return null;
            var completed=InteractionPointer(new Vector3(-2.4f,.24f,10));
            Check(chapter.InteractionHintAt(completed)?.Contains("Attuned")==true,"the already-attuned visible stone explains that its passage is open");
            yield return ClickFrame(completed);yield return null;
            Check(chapter.Notice.Contains("northern passage") && chapter.progress.bp==20 && chapter.progress.committedC==25,"reclicking a completed old seal gives the next destination without repeating its event");
            chapter.Warp(new Vector3(0,0,18.8f));yield return null;
            completed=InteractionPointer(new Vector3(0,.4f,21));yield return ClickFrame(completed);yield return null;
            Check(chapter.Notice.Contains("05") && !presentation.IsPlaying && chapter.progress.committedC==25,"reclicking a used blood seal points an existing completed-04 save toward 05");

            Fresh(0,"click-occluded");chapter.Warp(new Vector3(0,0,16));yield return null;yield return null;yield return null;
            var hidden=InteractionPointer(new Vector3(0,.4f,21));var ray=Camera.main.ScreenPointToRay(hidden);
            var wall=new GameObject("Click test opaque blocker");wall.transform.position=ray.GetPoint(3);wall.AddComponent<BoxCollider>().size=Vector3.one*2;Physics.SyncTransforms();
            Check(chapter.InteractionHintAt(hidden)==null,"an opaque blocker suppresses the interaction hint instead of selecting through geometry");
            yield return ClickFrame(hidden);yield return new WaitForSecondsRealtime(.2f);
            Check(!presentation.IsPlaying && !chapter.progress.infected,"an occluded click cannot activate the blood seal through a wall");UnityEngine.Object.Destroy(wall);
            yield return null;chapter.GetComponent<DemoMovement>().TakeManualControl();
            var hud=new Vector2(Screen.width*.9f,Screen.height*.8f);
            Check(chapter.IsHudPoint(hud) && chapter.InteractionHintAt(hud)==null,"HUD regions do not expose a world interaction through the new picker");

            Fresh(1,"click-melee-interruption");chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,43.2f));yield return null;yield return null;
            var movement=chapter.GetComponent<DemoMovement>();var enemy=chapter.elite.GetComponent<DemoEnemy>();movement.SelectEnemy(enemy);
            if(!chapter.BasicAttackPending)chapter.TryBeginBasicAttack(enemy);
            Check(chapter.BasicAttackPending,"interaction-switch check begins during a real pending basic attack");
            int hp=enemy.Health;
            var clue=new GameObject("Click test clue");clue.transform.position=new Vector3(1,.5f,43.7f);clue.AddComponent<BoxCollider>().size=Vector3.one*.6f;var info=clue.AddComponent<DemoInteractable>();info.range=2.8f;info.clueId="click-test-clue";clue.AddComponent<CryptInteractable>().action="cloth";
            yield return ClickFrame(InteractionPointer(clue.transform.position));float until=Time.realtimeSinceStartup+2;
            while(!chapter.ModalOpen && Time.realtimeSinceStartup<until)yield return null;
            Check(chapter.ModalOpen && !chapter.BasicAttackPending && movement.Target==null && enemy.Health==hp,"clicking a clue cancels the pending melee hit, walks to the interaction and opens its story");chapter.CloseModal();UnityEngine.Object.Destroy(clue);
            chapter.SetPreset(0);
        }
        finally{chapter.InputOverride=oldInput;interactionFrame=default;}
    }
}
