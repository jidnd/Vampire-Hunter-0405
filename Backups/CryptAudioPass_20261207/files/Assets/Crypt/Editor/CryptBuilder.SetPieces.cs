using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using VampireHunter.Crypt;

public static partial class CryptBuilder
{
    static void BuildSetPieces(CryptChapter chapter, Transform[] gateBars, Vector3[] returnRoute)
    {
        var sceneBeats = new GameObject("Crypt memory and ritual feedback").AddComponent<CryptSetPieces>();
        sceneBeats.transform.SetParent(decor);
        chapter.setPieces = sceneBeats;
        sceneBeats.chapter = chapter;
        sceneBeats.energy = chapter.pulseMaterial;
        sceneBeats.gateBars = gateBars;
        var route = new List<Vector3>(returnRoute.Reverse());
        route.Add(new Vector3(0, .38f, 21.8f));
        route.Add(new Vector3(1.3f, .10f, 23.3f));
        route.Add(new Vector3(1.3f, .10f, 25.8f));
        route.Add(new Vector3(0, .10f, 27));
        sceneBeats.passageRoute = route.Select(point => point + Vector3.up * .035f).ToArray();
        sceneBeats.passageTorches = new[]
        {
            DormantTorch(new Vector3(-3.5f, 1.6f, 12.7f)),
            DormantTorch(new Vector3(7.7f, 1.6f, 17.9f)),
            DormantTorch(new Vector3(-7.7f, 1.6f, 22f)),
            DormantTorch(new Vector3(2.85f, 1.6f, 26.45f))
        };
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Demo/Characters/NPC/Villager/NPC_Villager_Gesture.prefab");
        var memoryMaterial = new Material(Shader.Find("VampireHunter/CryptMemory"));
        Asset(memoryMaterial, Root + "VillagerMemory.mat");
        sceneBeats.villagers = new[]
        {
            MemoryFigure(prefab, memoryMaterial, new Vector3(-1.35f, .05f, 16.7f), 0),
            MemoryFigure(prefab, memoryMaterial, new Vector3(.28f, .05f, 18.05f), 2.3f)
        };
    }

    static GameObject DormantTorch(Vector3 position)
    {
        Box("Old processional torch bracket", position + Vector3.down * .34f, new Vector3(.09f, .56f, .09f), iron, false);
        Box("Old processional torch cup", position + Vector3.down * .08f, new Vector3(.22f, .11f, .22f), iron, false);
        var glow = new GameObject("Sealed passage torch flame");
        glow.transform.SetParent(decor);
        var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flame.transform.SetParent(glow.transform);
        flame.transform.position = position + Vector3.up * .02f;
        flame.transform.localScale = new Vector3(.11f, .16f, .11f);
        Object.DestroyImmediate(flame.GetComponent<Collider>());
        flame.GetComponent<Renderer>().sharedMaterial = Mat("Ember", new Color(1f, .42f, .08f), 0, new Color(4.5f, 1.55f, .22f));
        CreateHaloBillboard("Passage torch halo", glow.transform, position + Vector3.up * .14f, 1.55f, torchHaloMat);
        CreateTorchFireParticles(glow.transform, position + Vector3.up * .05f, 0.95f);
        var l = LightAt(position + Vector3.up * .18f, new Color(1f, .44f, .12f), 4.2f, 8.2f);
        l.transform.SetParent(glow.transform, true);
        var flicker = l.gameObject.AddComponent<CryptTorchFlicker>();
        flicker.baseIntensity = 4.2f;
        flicker.amplitude = 0.6f;
        glow.SetActive(false);
        return glow;
    }

    static CryptMemoryFigure MemoryFigure(GameObject prefab, Material material, Vector3 position, float phase)
    {
        var npc = (GameObject)PrefabUtility.InstantiatePrefab(prefab, decor);
        npc.name = "Villager procession echo";
        npc.transform.SetPositionAndRotation(position, Quaternion.Euler(0, 8, 0));
        foreach (var component in npc.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(component);
        foreach (var component in npc.GetComponentsInChildren<UnityEngine.AI.NavMeshAgent>(true)) Object.DestroyImmediate(component);
        foreach (var component in npc.GetComponentsInChildren<MonoBehaviour>(true)) Object.DestroyImmediate(component);
        foreach (var renderer in npc.GetComponentsInChildren<Renderer>(true))
        {
            renderer.sharedMaterials = renderer.sharedMaterials.Select(_ => material).ToArray();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.enabled = false;
        }
        var figure = npc.AddComponent<CryptMemoryFigure>();
        figure.animator = npc.GetComponentInChildren<Animator>(true);
        figure.strideOffset = phase;
        figure.travel = new Vector3(.32f, 0, 2.1f);
        return figure;
    }
}
