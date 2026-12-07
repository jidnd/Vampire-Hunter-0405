using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using VampireHunter.Crypt;
using Object = UnityEngine.Object;

public static class CryptBrazierLecternPass
{
    public static string Evidence
    {
        get
        {
            var args = Environment.GetCommandLineArgs(); int index = Array.IndexOf(args, "-crypt-evidence");
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : "Evidence/brazier-lectern-20261206";
        }
    }
    public const string Source = "Assets/Crypt/Art/ThirdParty/BrazierLecternCC0/";
    const string Prepared = CryptFreeAssetPass.Prepared;
    const string Prefix = "BL_";
    static readonly string[] Slugs = { "tripod-brazier", "library-reading-lectern" };

    [MenuItem("Vampire Demo/Crypt/Replace brazier and reading plinth")]
    public static void ApplyMenu() { Import(); Apply(); }
    public static void ApplyBatch()
    {
        try
        {
            ApplyMenu();
            // The second application exercises restoration and prevents duplicated props/lights.
            Apply();
            EditorApplication.Exit(0);
        }
        catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
    }
    public static void ApplyIfAvailable()
    {
        if (File.Exists(Prepared + Prefix + "tripod-brazier.prefab")) Apply();
    }
    static T Save<T>(T asset, string path) where T : Object
    {
        var existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing) { EditorUtility.CopySerialized(asset, existing); Object.DestroyImmediate(asset); return existing; }
        AssetDatabase.CreateAsset(asset, path); return asset;
    }
    static Vector3[] Vectors(float[] data)
    { return Enumerable.Range(0, data.Length / 3).Select(i => new Vector3(data[i * 3], data[i * 3 + 1], data[i * 3 + 2])).ToArray(); }
    static void Import()
    {
        AssetDatabase.Refresh();
        foreach (string slug in Slugs)
        {
            string directory = Source + slug + "/";
            var spec = JsonUtility.FromJson<CryptFreeAssetPass.ModelSpec>(File.ReadAllText(directory + "model.json"));
            var materials = spec.materials.Select((m, i) => CryptFreeAssetPass.MakeMaterial(m, directory, Prefix + slug + "_" + i)).ToArray();
            foreach(var material in materials) { material.SetColor("_BaseColor", slug == "library-reading-lectern" ? new Color(.62f,.55f,.44f) : new Color(.55f,.57f,.6f)); EditorUtility.SetDirty(material); }
            var model = new GameObject(slug);
            foreach (var part in spec.parts)
            {
                var mesh = new Mesh { name = part.name };
                if (part.vertices.Length / 3 > 65535) mesh.indexFormat = IndexFormat.UInt32;
                mesh.vertices = Vectors(part.vertices); mesh.triangles = part.triangles;
                if (part.normals.Length > 0) mesh.normals = Vectors(part.normals); else mesh.RecalculateNormals();
                mesh.uv = Enumerable.Range(0, part.uv.Length / 2).Select(i => new Vector2(part.uv[i * 2], part.uv[i * 2 + 1])).ToArray();
                mesh.RecalculateTangents(); mesh.RecalculateBounds();
                var child = new GameObject(part.name); child.transform.SetParent(model.transform, false);
                child.AddComponent<MeshFilter>().sharedMesh = Save(mesh, Prepared + Prefix + slug + "_" + part.name + ".asset");
                child.AddComponent<MeshRenderer>().sharedMaterial = materials[part.material];
            }
            PrefabUtility.SaveAsPrefabAsset(model, Prepared + Prefix + slug + ".prefab"); Object.DestroyImmediate(model);
        }
        ParticleMaterial(false); ParticleMaterial(true); AssetDatabase.SaveAssets();
    }
    static Material ParticleMaterial(bool ember)
    {
        string path = Prepared + Prefix + (ember ? "SoftEmber" : "TaperedFlame");
        Texture2D image;
        if(!ember)
        {
            // Reuse the authored 8x4 flame sequence without modifying the shared source texture.
            image = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Viking Village/Textures/Effects/ParticleFlamesSheet.png");
            if(!image) throw new Exception("The existing 32-frame flame atlas is missing");
        }
        else
        {
            var texture = new Texture2D(64, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < texture.height; y++) for (int x = 0; x < texture.width; x++)
            {
                float u = (x + .5f) / texture.width * 2 - 1, v = (y + .5f) / texture.height;
                float distance = Mathf.Sqrt(u * u / (.75f * .75f) + Mathf.Pow((v - .38f) / .35f, 2));
                float alpha = Mathf.Pow(Mathf.Clamp01(1 - distance), 1.2f);
                alpha *= Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, .09f, v)) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.82f, 1, v)));
                texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
            texture.Apply(); File.WriteAllBytes(path + ".png", texture.EncodeToPNG()); Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path + ".png");
            var importer = (TextureImporter)AssetImporter.GetAtPath(path + ".png");
            importer.alphaIsTransparency = true; importer.wrapMode = TextureWrapMode.Clamp; importer.mipmapEnabled = true; importer.SaveAndReimport();
            image = AssetDatabase.LoadAssetAtPath<Texture2D>(path + ".png");
        }
        var material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = Path.GetFileName(path) };
        material.SetTexture("_BaseMap", image);
        // The atlas already contains the orange/red temperature variation. Strong yellow tint
        // and excessive additive gain would erase its internal flame detail.
        material.SetColor("_BaseColor", ember ? new Color(1.7f,.5f,.12f,1) : new Color(1.15f,1.15f,1.15f,1));
        material.SetFloat("_Surface", 1); material.SetFloat("_Blend", 2); material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.One); material.SetFloat("_ZWrite", 0); material.SetFloat("_Cull", 0);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); material.EnableKeyword("_BLENDMODE_ADD");
        if(!ember) { material.SetFloat("_FlipbookBlending",1); material.EnableKeyword("_FLIPBOOKBLENDING_ON"); }
        material.SetOverrideTag("RenderType", "Transparent"); material.renderQueue = 3100;
        return Save(material, path + ".mat");
    }
    static void Restore()
    {
        var previous = Object.FindObjectOfType<CryptBrazierLecternSet>(); if (!previous) return;
        foreach (var state in previous.originals) if (state.renderer) state.renderer.enabled = state.enabled;
        foreach (var state in previous.lights) if (state.light)
        {
            state.light.intensity = state.intensity; state.light.range = state.range;
            if(state.position != Vector3.zero) state.light.transform.position = state.position;
            var flicker = state.light.GetComponent<CryptTorchFlicker>();
            if (flicker) { flicker.baseIntensity = state.flickerBase; flicker.amplitude = state.flickerAmplitude; }
        }
        foreach (var effect in previous.stoppedEffects) if (effect) effect.SetActive(true);
        Object.DestroyImmediate(previous.gameObject);
    }
    static Bounds BoundsOf(GameObject go)
    {
        var renderers = go.GetComponentsInChildren<MeshRenderer>(); var bounds = renderers[0].bounds;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds); return bounds;
    }
    static GameObject Place(string slug, Transform parent, Vector3 position, float height, float yaw)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prepared + Prefix + slug + ".prefab"), parent);
        go.transform.rotation = Quaternion.Euler(0, yaw, 0); var bounds = BoundsOf(go);
        go.transform.localScale = Vector3.one * height / bounds.size.y; bounds = BoundsOf(go);
        go.transform.position += position - new Vector3(bounds.center.x, bounds.min.y, bounds.center.z); return go;
    }
    static void Apply()
    {
        Directory.CreateDirectory(Evidence); EditorSceneManager.OpenScene(CryptBuilder.ScenePath); Restore();
        string before = CryptFreeAssetPass.CoreSignature(); File.WriteAllText(Evidence + "/core-before.txt", before);
        var root = new GameObject("Crypt CC0 brazier and lectern pass").AddComponent<CryptBrazierLecternSet>();
        var originals = new List<CryptFreeAssetSet.RendererState>(); var lights = new List<CryptBrazierLecternSet.LightState>();
        var effects = new List<GameObject>(); var braziers = new List<GameObject>();
        var renderers = Object.FindObjectsOfType<Renderer>();
        Action<Renderer> hide = renderer => { originals.Add(new CryptFreeAssetSet.RendererState { renderer = renderer, enabled = renderer.enabled }); renderer.enabled = false; };
        var points = renderers.Where(r => r.name == "Iron torch cup").Select(r => r.transform.position + Vector3.up * .08f).ToArray();
        if (points.Length != 9) throw new Exception("Expected nine legacy chapter torch slots, found " + points.Length);
        foreach (var point in points)
        {
            foreach (var renderer in renderers.Where(r => new[] { "Iron torch bracket", "Iron torch cup", "Iron torch collar", "Warm crypt flame", "Torch volumetric halo" }.Contains(r.name) && Vector3.Distance(r.transform.position, point) < .8f)) hide(renderer);
            foreach (var effect in Object.FindObjectsOfType<ParticleSystem>().Where(p => p.name == "Stylized torch fire" && Vector3.Distance(p.transform.position, point) < .2f))
            { effects.Add(effect.gameObject); effect.gameObject.SetActive(false); }
            var replacement = Place("tripod-brazier", root.transform, new Vector3(point.x, .02f, point.z), 1.22f, 15);
            replacement.name = "Imported iron tripod brazier " + braziers.Count; braziers.Add(replacement);
            var bowl = replacement.GetComponentsInChildren<MeshRenderer>().Single(r => r.name.StartsWith("TB_Bowl"));
            Vector3 firePoint = new Vector3(bowl.bounds.center.x, bowl.bounds.max.y - .035f, bowl.bounds.center.z);
            CreateFire(replacement.transform, firePoint, false); CreateFire(replacement.transform, firePoint, true);
            var light = Object.FindObjectsOfType<Light>().Single(l => Vector3.Distance(l.transform.position, point + Vector3.up * .18f) < .08f);
            var flicker = light.GetComponent<CryptTorchFlicker>();
            lights.Add(new CryptBrazierLecternSet.LightState { light = light, position = light.transform.position, intensity = light.intensity, range = light.range, flickerBase = flicker.baseIntensity, flickerAmplitude = flicker.amplitude });
            light.transform.position = firePoint + Vector3.up * .18f + Vector3.right * (point.x < 0 ? .25f : -.25f);
            light.intensity = point.z >= 33 ? 1.4f : 1.1f; light.range = point.z >= 33 ? 6.2f : 5.2f;
            flicker.baseIntensity = light.intensity; flicker.amplitude = .3f;
        }
        foreach (var renderer in renderers.Where(r => r.name == "Reading plinth" || r.name == "Voss field notes")) hide(renderer);
        root.lectern = Place("library-reading-lectern", root.transform, new Vector3(-4, .02f, 17), 1.25f, 180);
        root.lectern.name = "Imported oak reading lectern with open book";
        var readingLight = new GameObject("Reading desk soft warm fill").AddComponent<Light>(); readingLight.transform.SetParent(root.transform);
        readingLight.transform.position = new Vector3(-4, 1.9f, 16.6f); readingLight.type = LightType.Point;
        readingLight.color = new Color(1, .83f, .64f); readingLight.intensity = .45f; readingLight.range = 2.2f; readingLight.shadows = LightShadows.None;
        root.braziers = braziers.ToArray(); root.originals = originals.ToArray(); root.lights = lights.ToArray(); root.stoppedEffects = effects.ToArray();
        string after = CryptFreeAssetPass.CoreSignature(); File.WriteAllText(Evidence + "/core-after.txt", after);
        if (before != after) throw new Exception("Replacement altered original collision or interaction data");
        EditorSceneManager.MarkSceneDirty(root.gameObject.scene); EditorSceneManager.SaveScene(root.gameObject.scene); AssetDatabase.SaveAssets();
        File.WriteAllText(Evidence + "/applied.txt", "Braziers=" + braziers.Count + "\nLectern=1\nLegacy fire systems disabled=" + effects.Count + "\nCore data unchanged; idempotent application.\n");
        Debug.Log("BRAZIER LECTERN PASS: nine iron braziers, open-book lectern, URP textures and local lights applied.");
    }
    public static void CreateFire(Transform parent, Vector3 position, bool ember, float scale = 1)
    {
        var go = new GameObject(ember ? "Brazier soft embers" : "Brazier tapered flame"); go.transform.SetParent(parent, true); go.transform.position = position + (ember ? Vector3.zero : Vector3.up * .11f * scale);
        var particles = go.AddComponent<ParticleSystem>(); particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = particles.main; main.loop = true; main.prewarm = true; main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(ember ? .7f : 1.1f, ember ? 1.2f : 1.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve((ember ? .45f : .025f) * scale, (ember ? .85f : .055f) * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(.006f * scale, .012f * scale);
        main.startColor = new Color(1, 1, 1, .7f); main.maxParticles = ember ? 10 : 12;
        if(!ember)
        {
            main.startSize3D = true; main.startSizeX = new ParticleSystem.MinMaxCurve(.65f * scale,.85f * scale);
            main.startSizeY = new ParticleSystem.MinMaxCurve(.72f * scale,1.0f * scale); main.startSizeZ = 1;
            var sheet = particles.textureSheetAnimation; sheet.enabled = true; sheet.numTilesX = 8; sheet.numTilesY = 4;
            sheet.animation = ParticleSystemAnimationType.WholeSheet; sheet.cycleCount = 1;
            sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,0,1,1));
        }
        var emission = particles.emission; emission.rateOverTime = ember ? 3 : 5;
        var shape = particles.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = ember ? 16 : 2; shape.radius = (ember ? .13f : .10f) * scale; shape.rotation = new Vector3(-90, 0, 0);
        var color = particles.colorOverLifetime; color.enabled = true;
        var gradient = new Gradient(); gradient.SetKeys(ember ? new[] { new GradientColorKey(new Color(1,.65f,.18f),0),new GradientColorKey(new Color(.65f,.14f,.025f),1) } : new[] { new GradientColorKey(Color.white,0),new GradientColorKey(new Color(1,.9f,.8f),1) }, new[] { new GradientAlphaKey(0,0),new GradientAlphaKey(.8f,.15f),new GradientAlphaKey(.7f,.65f),new GradientAlphaKey(0,1) }); color.color = gradient;
        var size = particles.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, ember ? 1 : .85f), new Keyframe(.3f,1),new Keyframe(1,ember ? .1f : .8f)));
        var renderer = particles.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Prepared + Prefix + (ember ? "SoftEmber" : "TaperedFlame") + ".mat");
        renderer.renderMode = ember ? ParticleSystemRenderMode.Billboard : ParticleSystemRenderMode.VerticalBillboard;
        if(!ember) renderer.SetActiveVertexStreams(new List<ParticleSystemVertexStream>{ParticleSystemVertexStream.Position,ParticleSystemVertexStream.Normal,ParticleSystemVertexStream.Color,ParticleSystemVertexStream.UV,ParticleSystemVertexStream.UV2,ParticleSystemVertexStream.AnimBlend});
        renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
    }
}
