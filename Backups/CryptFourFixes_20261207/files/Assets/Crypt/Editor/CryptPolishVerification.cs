using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptVerificationDriver
{
    IEnumerator PolishChecks()
    {
        var movement=chapter.GetComponent<DemoMovement>();var agent=chapter.GetComponent<NavMeshAgent>();var health=chapter.GetComponent<DemoHealth>();
        chapter.SetPreset(0);chapter.Warp(new Vector3(0,0,24));yield return new WaitForSeconds(.3f);
        movement.BeginInteraction(chapter.fragmentObject.GetComponent<DemoInteractable>());
        Check(chapter.NavigationNotice!=null && chapter.NavigationNotice.Contains("unreachable") && !agent.hasPath,"locked passage produces visible HUD navigation feedback without a stale path");
        string story=chapter.Notice;chapter.Interact("seal");
        Check(chapter.NavigationNotice!=null && chapter.Notice==story,"navigation feedback uses a separate HUD channel from story notices");
        // This check intentionally abandons the infection before testing another feature.
        Camera.main.GetComponent<DemoPresentation>().Cancel();
        yield return null;yield return null;yield return null;
        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,46));
        var ritual=chapter.ritual;ritual.BeginWarning(chapter.transform.position);chapter.progress.bp=40;
        Check(chapter.TryBurst(ritual.transform.position),"paid Burst starts the ritual interruption feedback check");
        yield return new WaitForSeconds(.62f);
        Check(chapter.InterruptNotice!=null && chapter.Notice.Contains("Ritual interrupted") && ritual.SourceSuppressed && !ritual.Warning,"ritual interrupt survives the ordinary release notice and suppresses the source");
        Check(ritual.GetComponentsInChildren<Light>().All(l=>l.intensity==0),"interrupted source extinguishes its own light without changing shared vein materials");
        Check(GameObject.Find("Dark blood burst core")!=null && chapter.bloodCoreMaterial.shader.isSupported,"blood burst includes a supported alpha-blended dark core distinct from additive danger rings");
        Screenshot("05-interrupted-dark-burst.png");
        yield return new WaitForSeconds(1);
        Check(chapter.InterruptNotice!=null && ritual.SourceSuppressed,"interrupt banner and source feedback outlast the short Burst effect");
        ritual.BeginWarning(chapter.transform.position);
        Check(!ritual.SourceSuppressed && ritual.GetComponentsInChildren<Light>().Any(l=>l.intensity>0),"next warning restores the source for a new readable hazard cycle");
        chapter.Retry();Check(chapter.InterruptNotice==null && !ritual.SourceSuppressed,"retry clears interrupt HUD and source suppression");

        foreach(var edge in new[]{new Vector3(-9.3f,0,40),new Vector3(9.3f,0,41),new Vector3(0,0,34.5f),new Vector3(-9.3f,0,52),new Vector3(9.3f,0,52),new Vector3(0,0,58)})
        {
            chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(edge);
            Vector3 stood=chapter.transform.position;
            Check(ritual.BeginWarning(stood) && Vector2.Distance(new Vector2(ritual.Target.x,ritual.Target.z),new Vector2(stood.x,stood.z))<.05f,"pulse tracks navigable edge or passage position "+edge);
            yield return new WaitForSeconds(1.9f);
            Check(health.Health==88 && ritual.CompletedPulses==1,"standing at arena edge does not permanently bypass the pulse "+edge);
        }
        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(9.3f,0,41));
        ritual.BeginWarning(chapter.transform.position);chapter.Warp(new Vector3(5.8f,0,41));
        yield return new WaitForSeconds(1.9f);
        Check(health.Health==100,"leaving an edge warning still avoids damage with no extra blood cost");

        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;
        Vector3 death=new Vector3(3,0,40);chapter.elite.GetComponent<NavMeshAgent>().Warp(death);
        chapter.elite.ReceiveBurst(120);
        Check(chapter.progress.cleared && chapter.progress.hasEssencePosition && Vector3.Distance(chapter.essencePoint.position,death)<.1f,"guardian essence spawns at the actual off-center death position");
        Check(Vector3.Distance(chapter.essenceVisual.transform.position,chapter.essencePoint.position+Vector3.up*.65f)<.001f,"essence visual and absorption anchor remain aligned");
        chapter.Save();chapter.progress.essenceX=-8;chapter.essencePoint.position=Vector3.zero;
        Check(chapter.Load(),"off-center essence save reloads");chapter.ApplyWorld();
        Check(Vector3.Distance(chapter.essencePoint.position,death)<.1f && chapter.essenceVisual.activeSelf,"unconsumed essence retains its death position after reload");
        chapter.Warp(new Vector3(-3,0,40));movement.BeginInteraction(chapter.essenceVisual.GetComponent<DemoInteractable>());
        float deadline=Time.time+4;
        while(agent.hasPath && Time.time<deadline)yield return null;
        Check(Vector3.Distance(chapter.transform.position,chapter.essencePoint.position)<2.5f && !chapter.progress.essenceConsumed,"clicking essence approaches its current drop without auto-absorbing");
        Check(chapter.TryAbsorb(),"off-center essence can be absorbed through the normal hold action");yield return new WaitForSeconds(1.6f);
        chapter.Save();chapter.Load();chapter.ApplyWorld();
        Check(chapter.progress.essenceConsumed && !chapter.essenceVisual.activeSelf && !chapter.TryAbsorb(),"consumed off-center essence stays absent after reload");
        // Version 2 had no death anchor. Keep its prior location for existing cleared saves.
        var old=new CryptProgress{schemaVersion=2,infected=true,cleared=true,phase="Cleared",echoAttuned=true};
        File.WriteAllText(Path.Combine(chapter.saveDirectoryOverride,"crypt-v1.json"),JsonUtility.ToJson(old));
        Check(chapter.Load() && chapter.progress.schemaVersion==3,"version-two saves migrate to the positional essence schema");chapter.ApplyWorld();
        Check(chapter.essencePoint.position==new Vector3(0,0,45),"legacy unconsumed essence keeps its original anchor without inventing a new reward");

        chapter.SetPreset(1);chapter.progress.echoAttuned=false;chapter.ApplyWorld();chapter.Warp(new Vector3(0,0,18));yield return null;
        var sight=chapter.perception.bloodSight.GetComponentsInChildren<Renderer>();
        Check(sight.Any(l=>l.sharedMaterial.name=="VeinBranches") && sight.Any(l=>l.name=="Veins toward the forgotten seal"),"blood-sight route uses slender primary veins and darker decorative branches");
        Screenshot("04-stone-seam-veins.png");
        chapter.SetPreset(1);chapter.BeginBattle();chapter.elite.enabled=false;chapter.Warp(new Vector3(0,0,42.6f));yield return null;
        Check(chapter.elite.GetComponentsInChildren<Light>().Any(l=>l.name=="Warden cold silhouette light" && l.shadows==LightShadows.None),"guardian has a local cool silhouette light without an additional shadow map");
        Screenshot("05-readable-guardian.png");
        Check(FindObjectsOfType<MeshRenderer>().Count(r=>r.enabled)<900 && FindObjectsOfType<MeshRenderer>().Any(r=>r.name=="Static stone chunk"),"decorative stone is combined in spatial chunks while active renderer count stays bounded");
    }
}
