using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

[InitializeOnLoad]
public static class CryptBrazierLecternVerification
{
    static CryptBrazierLecternVerification() { EditorApplication.playModeStateChanged += Changed; }
    public static void CaptureBefore() { Start("before"); }
    public static void Run() { Start("after"); }
    static void Start(string phase)
    {
        Directory.CreateDirectory(CryptBrazierLecternPass.Evidence + "/" + phase); EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter = UnityEngine.Object.FindObjectOfType<CryptChapter>(); chapter.autoLoad = false;
        chapter.saveDirectoryOverride = Path.GetFullPath(CryptBrazierLecternPass.Evidence + "/" + phase + "/isolated-saves");
        chapter.GetComponent<CryptCombatDriver>().Automated = true;
        SessionState.SetString("CryptBL.Capture", phase); EditorApplication.isPlaying = true;
    }
    static void Changed(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredPlayMode) return;
        string phase = SessionState.GetString("CryptBL.Capture", ""); if (phase.Length == 0) return;
        SessionState.SetString("CryptBL.Capture", ""); new GameObject("Brazier lectern review").AddComponent<CryptBrazierLecternReviewDriver>().Phase = phase;
    }
}
public sealed class CryptBrazierLecternReviewDriver : MonoBehaviour
{
    public string Phase;
    readonly List<string> checks = new List<string>(), errors = new List<string>();
    CryptChapter chapter; CryptCombatDriver driver; CryptInputFrame input;
    void OnEnable() { Application.logMessageReceived += Logged; }
    void OnDisable() { Application.logMessageReceived -= Logged; }
    void Logged(string text, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) errors.Add(text + "\n" + stack); }
    void Check(bool pass, string name) { checks.Add((pass ? "PASS " : "FAIL ") + name); Debug.Log(checks.Last()); if (!pass) throw new Exception(name); }
    IEnumerator Start()
    {
        yield return null; yield return null; chapter = FindObjectOfType<CryptChapter>(); driver = chapter.GetComponent<CryptCombatDriver>();
        chapter.InputOverride = () => input;
        var run = Cases();
        while (true) { object next; try { if (!run.MoveNext()) break; next = run.Current; } catch (Exception error) { checks.Add("FAIL " + error); Finish(1); yield break; } yield return next; }
        Finish(0);
    }
    IEnumerator Cases()
    {
        chapter.SetPreset(0); chapter.elite.enabled = false;
        if (Phase == "after")
        {
            var art = FindObjectOfType<CryptBrazierLecternSet>();
            Check(FindObjectsOfType<CryptBrazierLecternSet>().Length == 1 && art.braziers.Length == 9, "idempotent pass retains exactly nine braziers and one inventory");
            Check(art.braziers.Count(b => b.transform.position.z < 33) == 3 && art.braziers.Count(b => b.transform.position.z >= 33) == 6, "three 04 and six 05 original torch positions are replaced");
            Check(art.lectern && art.lectern.GetComponentInChildren<MeshFilter>().sharedMesh.triangles.Length / 3 == 1012, "imported open-book lectern retains the downloaded 1012-triangle geometry");
            Check(art.braziers.All(b => b.GetComponentsInChildren<MeshFilter>().Length == 5), "braziers contain all five original tripod components and exclude the other kit variants");
            Check(art.originals.All(s => s.renderer && !s.renderer.enabled), "old torch blocks, halo, sphere, reading cube and flat book are hidden");
            Check(art.stoppedEffects.Length == 9 && art.stoppedEffects.All(e => !e.activeInHierarchy), "nine old torch fire and square-ember systems are stopped");
            Check(art.GetComponentsInChildren<Collider>(true).Length == 0 && art.GetComponentsInChildren<DemoInteractable>(true).Length == 0, "imported visuals introduce no colliders or competing investigation targets");
            Check(File.ReadAllText(CryptBrazierLecternPass.Evidence + "/core-before.txt") == File.ReadAllText(CryptBrazierLecternPass.Evidence + "/core-after.txt"), "original collider and interaction serialization is unchanged");
            var meshes = art.GetComponentsInChildren<MeshRenderer>();
            Check(meshes.All(r => r.sharedMaterial.shader.name == "Universal Render Pipeline/Lit" && r.sharedMaterial.shader.isSupported), "all model surfaces use supported URP Lit materials");
            Check(meshes.All(r => r.sharedMaterial.GetTexture("_BaseMap") && r.sharedMaterial.GetTexture("_BumpMap") && r.sharedMaterial.GetTexture("_MetallicGlossMap") && r.sharedMaterial.GetTexture("_OcclusionMap")), "model color, normal, metal-smoothness and ambient-occlusion textures are present");
            var particles = art.GetComponentsInChildren<ParticleSystem>();
            Check(particles.Length == 18 && particles.All(p => p.main.maxParticles <= 32), "new fire and sparse ember particle counts are bounded");
            yield return new WaitForSeconds(.5f);
            Check(particles.All(p => p.isPlaying && p.particleCount > 0), "new flame and ember systems emit live particles");
            File.WriteAllText(CryptBrazierLecternPass.Evidence + "/particle-diagnostics.txt", string.Join("\n", particles.Select(p =>
            {
                var live = new ParticleSystem.Particle[p.main.maxParticles]; int count = p.GetParticles(live); var renderer = p.GetComponent<ParticleSystemRenderer>();
                return p.name + " origin=" + p.transform.position.ToString("F3") + " bounds=" + renderer.bounds + " enabled=" + renderer.enabled + " visible=" + renderer.isVisible + " simulation=" + p.main.simulationSpace + " positions=" + string.Join(";", live.Take(Math.Min(3,count)).Select(x => x.position.ToString("F3") + " size=" + x.GetCurrentSize(p) + " color=" + x.GetCurrentColor(p)));
            })));
            Check(particles.All(p => p.GetComponent<Renderer>().sharedMaterial.GetTexture("_BaseMap") && p.GetComponent<Renderer>().sharedMaterial.shader.isSupported), "flame and embers use alpha-textured supported URP particle materials");
            var flames = particles.Where(p=>p.name=="Brazier tapered flame").ToArray();
            Check(flames.Length==9 && flames.All(p=>p.textureSheetAnimation.enabled && p.textureSheetAnimation.numTilesX==8 && p.textureSheetAnimation.numTilesY==4 && p.GetComponent<Renderer>().sharedMaterial.GetTexture("_BaseMap").name=="ParticleFlamesSheet"),"all nine flames use the existing authored 32-frame fire atlas");
            Check(flames.All(p=>p.main.startSize3D && p.main.startSizeY.constantMin>p.main.startSizeX.constantMin && p.main.startSpeed.constantMax<.06f && p.GetComponent<Renderer>().sharedMaterial.GetColor("_BaseColor").maxColorComponent<=1.2f),"flame tongues stay long and anchored with restrained color gain");
            Check(art.lights.Length == 9 && art.lights.All(s => s.light.range <= 6.2f && s.light.GetComponent<CryptTorchFlicker>().baseIntensity <= 1.4f), "warm torch light and flicker are retuned to avoid blown-out model surfaces");
            var previousArt = FindObjectOfType<CryptFreeAssetSet>(); Check(previousArt.stoneColumns.Length == 20 && previousArt.gravestones.Length == 6 && previousArt.altar, "existing stone columns, altar and gravestones remain present");
            chapter.Warp(new Vector3(-3.1f, 0, 17)); yield return null;
            Check(driver.NearestInteraction() && driver.NearestInteraction().action == "record", "the original notes target remains selectable beside the new lectern");
            input = new CryptInputFrame { Interact = true }; yield return null; input = default; yield return null;
            Check(chapter.ModalOpen, "actual E input opens the Voss field-notes dialogue"); chapter.CloseModal();
        }
        chapter.Warp(new Vector3(-3.35f, 0, 17.45f)); yield return View(55, 22, 3.5f); Capture("04-reading-lectern.png");
        if(Phase == "after") { chapter.Warp(new Vector3(-3.1f, 0, 16.7f)); yield return View(30, 40, 2.6f); Capture("04-reading-lectern-close.png"); }
        chapter.Warp(new Vector3(-4.1f, 0, 17.9f)); yield return View(300, 20, 3.8f); Capture("04-reading-area.png");
        chapter.SetPreset(1); chapter.elite.enabled = false; chapter.Warp(new Vector3(-6.3f, 0, 38)); yield return View(315, 20, 3.6f); Capture("05-iron-brazier.png");
        if(Phase == "after") CheckFireVisible();
        if(Phase == "after")
        {
            var earlier=FlameContribution(out int unused); yield return new WaitForSeconds(.45f);
            var later=FlameContribution(out unused);
            int moving=earlier.Zip(later,(a,b)=>Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b)).Count(delta=>delta>8);
            File.WriteAllText(CryptBrazierLecternPass.Evidence+"/flame-animation-check.txt","Particle-only render contributions compared after 0.45 seconds; changed pixels="+moving+"\n");
            Check(moving>=20,"animated flame contours change over time in the actual chapter camera"); Capture("05-iron-brazier-later.png");
        }
        chapter.Warp(new Vector3(0, 0, 43)); yield return View(0, 30, 9); Capture("05-hall.png");
        foreach (var route in new[] { new[] { new Vector3(0, 0, 3), new Vector3(0, 0, 20) }, new[] { new Vector3(0, 0, 35.5f), new Vector3(0, 0, 50.4f) } })
        {
            var path = new NavMeshPath(); Check(NavMesh.CalculatePath(route[0], route[1], NavMesh.AllAreas, path) && path.status == NavMeshPathStatus.PathComplete, "chapter route remains traversable " + route[0] + " to " + route[1]);
        }
        Check(errors.Count == 0, "both rooms render with the real character and camera without runtime errors");
    }
    IEnumerator View(float yaw, float pitch, float distance)
    {
        driver.Arena.yaw = yaw; driver.Arena.pitch = pitch; driver.Arena.distance = distance; driver.Arena.CameraRig.Reset();
        for (int i = 0; i < 20; i++) { driver.Arena.TickChapterCamera(.03f); yield return null; }
    }
    void Capture(string filename)
    {
        var camera = driver.Arena.view; var rt = new RenderTexture(1600, 1000, 24); var previous = camera.targetTexture; var active = RenderTexture.active;
        camera.targetTexture = rt; camera.Render(); RenderTexture.active = rt;
        var picture = new Texture2D(1600, 1000, TextureFormat.RGB24, false); picture.ReadPixels(new Rect(0, 0, 1600, 1000), 0, 0); picture.Apply();
        File.WriteAllBytes(CryptBrazierLecternPass.Evidence + "/" + Phase + "/" + filename, picture.EncodeToPNG());
        camera.targetTexture = previous; RenderTexture.active = active; Destroy(picture); rt.Release(); Destroy(rt);
    }
    void CheckFireVisible()
    {
        FlameContribution(out int changed);
        File.WriteAllText(CryptBrazierLecternPass.Evidence+"/flame-pixel-check.txt", "Same-frame camera renders with and without new particle renderers; changed RGB pixels (>6 total channel delta)="+changed+"\n");
        Check(changed>=20,"new flame and embers make a measurable visible contribution to the real camera image");
    }
    Color32[] FlameContribution(out int changed)
    {
        var flames = FindObjectOfType<CryptBrazierLecternSet>().GetComponentsInChildren<ParticleSystemRenderer>();
        var camera = driver.Arena.view; var rt = new RenderTexture(640, 400, 24); var previous = camera.targetTexture; var active = RenderTexture.active;
        var image = new Texture2D(640,400,TextureFormat.RGB24,false); camera.targetTexture = rt;
        camera.Render(); RenderTexture.active = rt; image.ReadPixels(new Rect(0,0,640,400),0,0); image.Apply(); var on = image.GetPixels32();
        foreach(var flame in flames) flame.enabled = false;
        camera.Render(); RenderTexture.active = rt; image.ReadPixels(new Rect(0,0,640,400),0,0); image.Apply(); var off = image.GetPixels32();
        foreach(var flame in flames) flame.enabled = true;
        changed = on.Zip(off,(a,b)=>Math.Abs(a.r-b.r)+Math.Abs(a.g-b.g)+Math.Abs(a.b-b.b)).Count(delta=>delta>6);
        var contribution=on.Zip(off,(a,b)=>new Color32((byte)Math.Abs(a.r-b.r),(byte)Math.Abs(a.g-b.g),(byte)Math.Abs(a.b-b.b),255)).ToArray();
        camera.targetTexture = previous; RenderTexture.active = active; Destroy(image); rt.Release(); Destroy(rt);
        return contribution;
    }
    void Finish(int code)
    {
        if (errors.Count > 0) code = 1;
        File.WriteAllText(CryptBrazierLecternPass.Evidence + "/" + Phase + "/review.txt", "Unity " + Application.unityVersion + " / " + Application.platform + " / " + SystemInfo.graphicsDeviceName + "\nActual chapter orbit-camera captures exclude native HUD.\n" + string.Join("\n", checks) + "\nRuntimeErrors=" + errors.Count + "\n" + string.Join("\n", errors) + "\nExit=" + code);
        EditorApplication.Exit(code);
    }
}
