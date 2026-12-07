using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEditor.Build.Reporting;
using VampireCombatTest;
using VampireHunter.Crypt;
using Object=UnityEngine.Object;

public static class CryptCombatIntegration
{
    public static string Evidence
    {
        get
        {
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-crypt-evidence");
            return index>=0 && index+1<args.Length?args[index+1]:"Evidence/crypt-new-motion-20261206";
        }
    }
    [MenuItem("Vampire Demo/Crypt/Install New Combat Module")]
    public static void Install()
    {
        var scene=EditorSceneManager.OpenScene(CryptBuilder.ScenePath);
        var chapter=Object.FindObjectOfType<CryptChapter>();
        if(chapter.GetComponent<CryptCombatDriver>()){Debug.Log("Crypt already uses the new combat module.");return;}
        var source=EditorSceneManager.OpenScene("Assets/Demo/CombatTest_20261129/CombatTest_20261129.unity",OpenSceneMode.Additive);
        try
        {
            var sourceHero=source.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<CombatFighter>(true)).Single(x=>x.player);
            SceneManager.SetActiveScene(scene);
            var oldAnimator=chapter.GetComponentInChildren<Animator>();
            foreach(var collider in chapter.GetComponentsInChildren<Collider>())collider.enabled=false;
            oldAnimator.gameObject.SetActive(false);
            foreach(var script in chapter.GetComponents<MonoBehaviour>())if(script && script.GetType().Name.Contains("Torch"))script.enabled=false;
            var clone=Object.Instantiate(sourceHero.gameObject,chapter.transform);clone.name="Hooded Rogue - imported combat visual";
            clone.transform.localPosition=Vector3.zero;clone.transform.localRotation=Quaternion.identity;
            var cloneMotion=clone.GetComponent<CombatMotion>();var motion=chapter.gameObject.AddComponent<CombatMotion>();EditorUtility.CopySerialized(cloneMotion,motion);
            var cloneWeapon=clone.GetComponent<CombatWeapon>();var weapon=chapter.gameObject.AddComponent<CombatWeapon>();EditorUtility.CopySerialized(cloneWeapon,weapon);weapon.motion=motion;
            var cloneFighter=clone.GetComponent<CombatFighter>();var fighter=chapter.gameObject.AddComponent<CombatFighter>();EditorUtility.CopySerialized(cloneFighter,fighter);
            var body=chapter.gameObject.AddComponent<CharacterController>();body.height=1.8f;body.center=Vector3.up*.9f;body.radius=.32f;body.stepOffset=.25f;body.skinWidth=.025f;
            fighter.motion=motion;fighter.weapon=weapon;fighter.body=body;fighter.player=true;fighter.intro="";
            Object.DestroyImmediate(cloneFighter);Object.DestroyImmediate(cloneWeapon);Object.DestroyImmediate(cloneMotion);Object.DestroyImmediate(clone.GetComponent<CharacterController>());
            var arena=new GameObject("Crypt new combat arbitration").AddComponent<CombatArena>();arena.chapterDriven=true;arena.automated=true;
            arena.hero=fighter;arena.view=Camera.main;arena.yaw=0;arena.pitch=30;arena.distance=5;fighter.arena=arena;
            var enemy=chapter.elite.gameObject.AddComponent<CombatFighter>();enemy.player=false;enemy.enabled=false;enemy.maxHealth=chapter.elite.GetComponent<DemoEnemy>().maxHealth;enemy.health=enemy.maxHealth;enemy.arena=arena;
            chapter.elite.gameObject.AddComponent<CryptCombatReceiver>().elite=chapter.elite;arena.enemies=new[]{enemy};
            var driver=chapter.gameObject.AddComponent<CryptCombatDriver>();driver.Fighter=fighter;driver.Arena=arena;driver.Chapter=chapter;
            var legacy=chapter.GetComponent<DemoMovement>();legacy.enabled=false;legacy.groundMask=1<<8;
            var animatorBridge=chapter.GetComponent<HunterGameplayAnimator>();animatorBridge.enabled=false;animatorBridge.animator=motion.actor;
            var agent=chapter.GetComponent<NavMeshAgent>();agent.updatePosition=false;agent.updateRotation=false;
            arena.view.GetComponent<DemoCamera>().enabled=false;arena.view.fieldOfView=58;arena.view.nearClipPlane=.1f;
            foreach(var collider in scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Collider>(true)))
            {
                if(collider.transform.IsChildOf(chapter.transform) || collider.transform.IsChildOf(chapter.elite.transform))collider.gameObject.layer=9;
                else if(!collider.GetComponentInParent<DemoInteractable>() && !collider.GetComponentInParent<CryptClickTarget>())collider.gameObject.layer=8;
            }
            var lamp=new GameObject("Hunter carried warm light").AddComponent<Light>();lamp.transform.SetParent(chapter.transform,false);lamp.transform.localPosition=new Vector3(0,1.5f,0);lamp.type=LightType.Point;lamp.color=new Color(1,.55f,.25f);lamp.intensity=2;lamp.range=6;lamp.shadows=LightShadows.None;
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"/integration.txt","Imported commit 03741ed73c16193057a36b09813604dc133231d5\nCharacterController / manual combat / Hooded Rogue / held guard / orbit-lock camera installed in existing 04/05.\nMap geometry retained. Runtime validation pending.\n");
        }
        finally{EditorSceneManager.CloseScene(source,true);}
    }
    public static void InstallBatch(){try{Install();EditorApplication.Exit(0);}catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}}
    public static void BuildPlayer()
    {
        try
        {
            CryptBuildProfile.Validate();
            PlayerSettings.productName="Vampire Hunter - Crypt Prototype";PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=900;
            var args=Environment.GetCommandLineArgs();int index=Array.IndexOf(args,"-crypt-player-output");
            string output=Path.GetFullPath(index>=0 && index+1<args.Length?args[index+1]:"Builds/CryptNewMotion_20261206/VampireHunter_Crypt.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{CryptBuilder.ScenePath},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
            Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"/build-player.txt",report.summary.result+"\nErrors="+report.summary.totalErrors+"\nWarnings="+report.summary.totalWarnings+"\nOutput="+output);
            EditorApplication.Exit(report.summary.result==BuildResult.Succeeded?0:1);
        }
        catch(Exception error){Debug.LogException(error);EditorApplication.Exit(1);}
    }
}
