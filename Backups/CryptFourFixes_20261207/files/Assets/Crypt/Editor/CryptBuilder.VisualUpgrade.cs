using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using VampireHunter.Crypt;

public static partial class CryptBuilder
{
    static Material torchHaloMat, crimsonHaloMat, fireParticleMat, emberParticleMat, dustParticleMat, ritualCircleMat, sealCircleMat;
    static int cryptRendererIndex = -1;

    public static void ConfigureTelegraphMaterial(CryptChapter chapter)
    {
        const string path = Root + "Telegraph.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!material)
        {
            var shader = Shader.Find("VampireHunter/CryptTelegraph");
            if (!shader) throw new System.InvalidOperationException("Crypt telegraph shader is missing.");
            material = new Material(shader) { name = "Crypt telegraph" };
            AssetDatabase.CreateAsset(material, path);
        }
        chapter.telegraphMaterial = material;
        EditorUtility.SetDirty(chapter);
    }

    static void InitStylizedMaterials()
    {
        var haloShader = Shader.Find("VampireHunter/CryptLightHalo");
        torchHaloMat = new Material(haloShader);
        torchHaloMat.SetColor("_Color", new Color(1.65f, 0.56f, 0.15f, 0.34f));
        torchHaloMat.SetFloat("_Softness", 2.0f);
        torchHaloMat.SetFloat("_DepthFade", 1.1f);
        torchHaloMat.SetFloat("_PulseSpeed", 4.2f);
        torchHaloMat.SetFloat("_PulseAmp", 0.12f);
        Asset(torchHaloMat, Root + "TorchHalo.mat");

        crimsonHaloMat = new Material(haloShader);
        crimsonHaloMat.SetColor("_Color", new Color(2.1f, 0.06f, 0.06f, 0.32f));
        crimsonHaloMat.SetFloat("_Softness", 2.0f);
        crimsonHaloMat.SetFloat("_DepthFade", 1.4f);
        crimsonHaloMat.SetFloat("_PulseSpeed", 2.2f);
        crimsonHaloMat.SetFloat("_PulseAmp", 0.16f);
        Asset(crimsonHaloMat, Root + "CrimsonHalo.mat");

        var smokeTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Demo/ThirdParty/Kenney_Particles/smoke_03.png");
        var particleShader = Shader.Find("Universal Render Pipeline/Particles/Unlit");

        fireParticleMat = new Material(particleShader);
        fireParticleMat.SetFloat("_Surface", 1f);
        fireParticleMat.SetFloat("_Blend", 2f); // Additive
        fireParticleMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        fireParticleMat.SetFloat("_DstBlend", (float)BlendMode.One);
        fireParticleMat.SetFloat("_ZWrite", 0f);
        fireParticleMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        fireParticleMat.EnableKeyword("_BLENDMODE_ADD");
        fireParticleMat.SetColor("_BaseColor", new Color(2.4f, 0.85f, 0.22f, 0.92f));
        if (smokeTex) fireParticleMat.SetTexture("_BaseMap", smokeTex);
        fireParticleMat.renderQueue = 3100;
        Asset(fireParticleMat, Root + "StylizedFireParticle.mat");

        emberParticleMat = new Material(particleShader);
        emberParticleMat.SetFloat("_Surface", 1f);
        emberParticleMat.SetFloat("_Blend", 2f);
        emberParticleMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        emberParticleMat.SetFloat("_DstBlend", (float)BlendMode.One);
        emberParticleMat.SetFloat("_ZWrite", 0f);
        emberParticleMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        emberParticleMat.EnableKeyword("_BLENDMODE_ADD");
        emberParticleMat.SetColor("_BaseColor", new Color(3.2f, 1.05f, 0.25f, 1f));
        emberParticleMat.renderQueue = 3110;
        Asset(emberParticleMat, Root + "StylizedEmberParticle.mat");

        dustParticleMat = new Material(particleShader);
        dustParticleMat.SetFloat("_Surface", 1f);
        dustParticleMat.SetFloat("_Blend", 2f);
        dustParticleMat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        dustParticleMat.SetFloat("_DstBlend", (float)BlendMode.One);
        dustParticleMat.SetFloat("_ZWrite", 0f);
        dustParticleMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        dustParticleMat.EnableKeyword("_BLENDMODE_ADD");
        dustParticleMat.SetColor("_BaseColor", new Color(0.55f, 0.68f, 1.15f, 0.35f));
        if (smokeTex) dustParticleMat.SetTexture("_BaseMap", smokeTex);
        dustParticleMat.renderQueue = 3050;
        Asset(dustParticleMat, Root + "StylizedDustParticle.mat");

        var circleShader = Shader.Find("VampireHunter/CryptRitualCircle");
        ritualCircleMat = new Material(circleShader);
        ritualCircleMat.SetColor("_MainColor", new Color(1.35f, 0.045f, 0.04f, 0.56f));
        ritualCircleMat.SetColor("_AccentColor", new Color(0.55f, 0.02f, 0.03f, 0.22f));
        ritualCircleMat.SetFloat("_Speed", 0.14f);
        ritualCircleMat.SetFloat("_Pulse", 0.30f);
        Asset(ritualCircleMat, Root + "RitualCircleMat.mat");

        sealCircleMat = new Material(circleShader);
        sealCircleMat.SetColor("_MainColor", new Color(1.45f, 0.055f, 0.05f, 0.62f));
        sealCircleMat.SetColor("_AccentColor", new Color(0.45f, 0.03f, 0.08f, 0.22f));
        sealCircleMat.SetFloat("_Speed", -0.20f);
        sealCircleMat.SetFloat("_Pulse", 0.32f);
        Asset(sealCircleMat, Root + "SealCircleMat.mat");
    }

    static void ConfigureCryptRendererFeatures(UniversalRendererData renderer)
    {
        // Copy PostProcessData and SSAO feature from the project's HighFidelity URP renderer so post-processing and contact shadows work reliably.
        var reference = AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/URP-HighFidelity-Renderer.asset");
        if (reference != null)
        {
            var srcSO = new SerializedObject(reference);
            var dstSO = new SerializedObject(renderer);
            var srcPP = srcSO.FindProperty("postProcessData");
            var dstPP = dstSO.FindProperty("postProcessData");
            if (srcPP != null && dstPP != null && srcPP.objectReferenceValue != null)
                dstPP.objectReferenceValue = srcPP.objectReferenceValue;
            dstSO.ApplyModifiedPropertiesWithoutUndo();

            foreach (var feature in reference.rendererFeatures)
            {
                if (feature == null || !feature.GetType().Name.Contains("AmbientOcclusion")) continue;
                var ssao = Object.Instantiate(feature);
                ssao.name = "CryptSSAO";
                var ssaoSO = new SerializedObject(ssao);
                var settings = ssaoSO.FindProperty("m_Settings");
                if (settings != null)
                {
                    var intensity = settings.FindPropertyRelative("Intensity");
                    var radius = settings.FindPropertyRelative("Radius");
                    var direct = settings.FindPropertyRelative("DirectLightingStrength");
                    var downsample = settings.FindPropertyRelative("Downsample");
                    if (intensity != null) intensity.floatValue = 0.88f;
                    if (radius != null) radius.floatValue = 0.42f;
                    if (direct != null) direct.floatValue = 0.32f;
                    if (downsample != null) downsample.boolValue = false;
                }
                ssaoSO.ApplyModifiedPropertiesWithoutUndo();
                AssetDatabase.AddObjectToAsset(ssao, renderer);

                var featuresProp = dstSO.FindProperty("m_RendererFeatures");
                var mapProp = dstSO.FindProperty("m_RendererFeatureMap");
                if (featuresProp != null)
                {
                    int idx = featuresProp.arraySize;
                    featuresProp.InsertArrayElementAtIndex(idx);
                    featuresProp.GetArrayElementAtIndex(idx).objectReferenceValue = ssao;
                }
                if (mapProp != null)
                {
                    int idx = mapProp.arraySize;
                    mapProp.InsertArrayElementAtIndex(idx);
                    mapProp.GetArrayElementAtIndex(idx).longValue = ssao.GetInstanceID();
                }
                dstSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(renderer);
                break;
            }
        }

        // Register CryptRenderer in the active pipeline's renderer list without disturbing index 0 (Settlement).
        cryptRendererIndex = -1;
        var activePipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (activePipeline != null)
        {
            var pipeSO = new SerializedObject(activePipeline);
            var listProp = pipeSO.FindProperty("m_RendererDataList");
            if (listProp != null)
            {
                for (int i = 0; i < listProp.arraySize; i++)
                {
                    var existing = listProp.GetArrayElementAtIndex(i).objectReferenceValue as ScriptableRendererData;
                    if (existing == renderer || (existing != null && existing.name == "CryptRenderer"))
                    {
                        listProp.GetArrayElementAtIndex(i).objectReferenceValue = renderer;
                        cryptRendererIndex = i;
                        break;
                    }
                }
                if (cryptRendererIndex < 0)
                {
                    cryptRendererIndex = listProp.arraySize;
                    listProp.InsertArrayElementAtIndex(cryptRendererIndex);
                    listProp.GetArrayElementAtIndex(cryptRendererIndex).objectReferenceValue = renderer;
                }
                pipeSO.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(activePipeline);
            }
        }
    }

    static void ConfigureStylizedCameraAndPostProcess(Camera camera)
    {
        var camData = camera.GetUniversalAdditionalCameraData();
        camData.renderPostProcessing = true;
        camData.requiresDepthOption = CameraOverrideOption.On;
        camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        camData.antialiasingQuality = AntialiasingQuality.High;
        if (cryptRendererIndex >= 0) camData.SetRenderer(cryptRendererIndex);

        var volume = new GameObject("Crypt post-processing").AddComponent<Volume>();
        volume.isGlobal = true;
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();

        var tone = profile.Add<Tonemapping>(true);
        tone.mode.Override(TonemappingMode.ACES);

        var bloom = profile.Add<Bloom>(true);
        bloom.threshold.Override(0.78f);
        bloom.intensity.Override(0.58f);
        bloom.scatter.Override(0.72f);
        bloom.tint.Override(new Color(1f, 0.94f, 0.97f));
        bloom.highQualityFiltering.Override(true);

        var colorAdj = profile.Add<ColorAdjustments>(true);
        colorAdj.postExposure.Override(0.22f);
        colorAdj.contrast.Override(18f);
        colorAdj.saturation.Override(15f);

        var split = profile.Add<SplitToning>(true);
        split.shadows.Override(new Color(0.30f, 0.40f, 0.78f));
        split.highlights.Override(new Color(1.0f, 0.87f, 0.70f));
        split.balance.Override(-14f);

        var vignette = profile.Add<Vignette>(true);
        vignette.color.Override(new Color(0.03f, 0.02f, 0.07f));
        vignette.intensity.Override(0.27f);
        vignette.smoothness.Override(0.45f);

        var grain = profile.Add<FilmGrain>(true);
        grain.type.Override(FilmGrainLookup.Thin1);
        grain.intensity.Override(0.14f);
        grain.response.Override(0.65f);

        Asset(profile, Root + "CryptVolume.asset");
        foreach (var component in profile.components) AssetDatabase.AddObjectToAsset(component, profile);
        EditorUtility.SetDirty(profile);
        volume.sharedProfile = profile;
    }

    static void ConfigureStylizedLighting()
    {
        // High-contrast V Rising / Hades gothic palette: readable cold blue-violet moonlight + warm amber torches + deep ruby-crimson ritual accents.
        var sun = new GameObject("Cold vaulted moonlight").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(0.48f, 0.60f, 0.94f);
        sun.intensity = 0.68f;
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.78f;
        sun.shadowBias = 0.04f;
        sun.shadowNormalBias = 0.35f;
        sun.transform.rotation = Quaternion.Euler(44, -32, 0);

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.22f, 0.28f, 0.45f);
        RenderSettings.ambientEquatorColor = new Color(0.13f, 0.12f, 0.22f);
        RenderSettings.ambientGroundColor = new Color(0.065f, 0.055f, 0.095f);

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.045f, 0.055f, 0.095f);
        RenderSettings.fogDensity = 0.0115f;
    }

    static void BuildStylizedTorch(Vector3 p, bool wall, bool castShadows = false, Transform parentOverride = null)
    {
        var host = parentOverride ? parentOverride : decor;
        // Sculpted gothic iron sconce + cup instead of a single raw cube
        var bracket = Box("Iron torch bracket", p + Vector3.down * 0.34f, new Vector3(0.09f, 0.56f, 0.09f), iron, false);
        bracket.transform.SetParent(host, true);
        var cup = Box("Iron torch cup", p + Vector3.down * 0.08f, new Vector3(0.22f, 0.11f, 0.22f), iron, false);
        cup.transform.SetParent(host, true);
        var rim = Box("Iron torch collar", p + Vector3.down * 0.02f, new Vector3(0.26f, 0.045f, 0.26f), gold, false);
        rim.transform.SetParent(host, true);

        // Glowing hot ember coal core inside the cup
        var coal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        coal.name = "Warm crypt flame";
        coal.transform.SetParent(host, true);
        coal.transform.position = p + Vector3.up * 0.02f;
        coal.transform.localScale = new Vector3(0.11f, 0.16f, 0.11f);
        Object.DestroyImmediate(coal.GetComponent<Collider>());
        coal.GetComponent<Renderer>().sharedMaterial = Mat("Ember", new Color(1f, 0.42f, 0.08f), 0, new Color(4.5f, 1.55f, 0.22f));

        // Stylized volumetric light halo billboard
        CreateHaloBillboard("Torch volumetric halo", host, p + Vector3.up * 0.14f, wall ? 1.55f : 1.75f, torchHaloMat);

        // Multi-layer fire & rising ember particles
        CreateTorchFireParticles(host, p + Vector3.up * 0.05f, 1.0f);

        // Warm flickering point light
        var light = LightAt(p + Vector3.up * 0.18f, new Color(1f, 0.47f, 0.15f), wall ? 4.8f : 5.4f, wall ? 10.5f : 13.0f);
        light.transform.SetParent(host, true);
        if (castShadows)
        {
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.72f;
            light.shadowBias = 0.04f;
        }
        var flicker = light.gameObject.AddComponent<CryptTorchFlicker>();
        flicker.baseIntensity = light.intensity;
        flicker.amplitude = 0.65f;
        flicker.speed = 7.2f;
    }

    static GameObject CreateHaloBillboard(string name, Transform parent, Vector3 position, float size, Material mat)
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        quad.transform.SetParent(parent, true);
        quad.transform.position = position;
        quad.transform.localScale = Vector3.one * size;
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        var r = quad.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        return quad;
    }

    static void CreateTorchFireParticles(Transform parent, Vector3 position, float scale)
    {
        var go = new GameObject("Stylized torch fire");
        go.transform.SetParent(parent, true);
        go.transform.position = position;

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.32f, 0.55f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.45f * scale, 1.05f * scale);
        main.startSize = new ParticleSystem.MinMaxCurve(0.22f * scale, 0.38f * scale);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.maxParticles = 28;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 24f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 12f;
        shape.radius = 0.06f * scale;
        shape.rotation = new Vector3(-90f, 0f, 0f);

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.92f, 0.52f), 0f), new GradientColorKey(new Color(1f, 0.38f, 0.06f), 0.45f), new GradientColorKey(new Color(0.65f, 0.08f, 0.04f), 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.95f, 0.18f), new GradientAlphaKey(0f, 1f) }
        );
        col.color = grad;

        var sizeOver = ps.sizeOverLifetime;
        sizeOver.enabled = true;
        sizeOver.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.65f), new Keyframe(0.25f, 1.0f), new Keyframe(1f, 0.08f)));

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = fireParticleMat;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        // Rising glowing embers child system
        var emberGo = new GameObject("Torch embers");
        emberGo.transform.SetParent(go.transform, false);
        var eps = emberGo.AddComponent<ParticleSystem>();
        var emain = eps.main;
        emain.loop = true;
        emain.prewarm = true;
        emain.startLifetime = new ParticleSystem.MinMaxCurve(0.75f, 1.4f);
        emain.startSpeed = new ParticleSystem.MinMaxCurve(0.6f * scale, 1.35f * scale);
        emain.startSize = new ParticleSystem.MinMaxCurve(0.028f * scale, 0.055f * scale);
        emain.maxParticles = 16;
        emain.simulationSpace = ParticleSystemSimulationSpace.World;

        var eem = eps.emission;
        eem.rateOverTime = 7f;

        var eshape = eps.shape;
        eshape.shapeType = ParticleSystemShapeType.Cone;
        eshape.angle = 24f;
        eshape.radius = 0.08f * scale;
        eshape.rotation = new Vector3(-90f, 0f, 0f);

        var noise = eps.noise;
        noise.enabled = true;
        noise.strength = 0.35f;
        noise.frequency = 1.6f;

        var ecol = eps.colorOverLifetime;
        ecol.enabled = true;
        var egrad = new Gradient();
        egrad.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.82f, 0.35f), 0f), new GradientColorKey(new Color(1f, 0.25f, 0.06f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        ecol.color = egrad;

        var erenderer = eps.GetComponent<ParticleSystemRenderer>();
        erenderer.sharedMaterial = emberParticleMat;
        erenderer.shadowCastingMode = ShadowCastingMode.Off;
        erenderer.receiveShadows = false;
    }

    static GameObject BuildRitualCircleDisc(string name, Vector3 position, float diameter, Material material)
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        quad.transform.SetParent(decor, true);
        quad.transform.position = position;
        quad.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        quad.transform.localScale = new Vector3(diameter, diameter, 1f);
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        var r = quad.GetComponent<Renderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
        return quad;
    }

    static void BuildStylizedAtmosphereAndDressing()
    {
        // Glowing stylized arcane ritual circles on the floor (burial seal + ritual hall arena)
        BuildRitualCircleDisc("Stylized blood seal sigil", new Vector3(0f, 0.062f, 21f), 5.6f, sealCircleMat);
        BuildRitualCircleDisc("Stylized arena ritual sigil", new Vector3(0f, 0.052f, 45f), 11.4f, ritualCircleMat);

        // Volumetric crimson halo on the blood conduit source (z=48.8)
        CreateHaloBillboard("Blood conduit crimson halo", decor, new Vector3(0f, 0.85f, 48.8f), 2.3f, crimsonHaloMat);
        // Subtle glow right around the sealed antidote vial on the altar
        CreateHaloBillboard("Altar vial halo", decor, new Vector3(0f, 1.32f, 51.6f), 0.95f, torchHaloMat);

        // Reflection probes for wet flagstones, armor, brass, and standing water
        CreateReflectionProbe("Burial chamber reflection probe", new Vector3(0f, 2.2f, 19.5f), new Vector3(17f, 6f, 16f));
        CreateReflectionProbe("Ritual hall reflection probe", new Vector3(0f, 2.5f, 44.5f), new Vector3(23f, 7f, 23f));

        // Ambient floating dust motes & arcane embers across both chambers
        CreateAmbientDustField("Crypt floating dust motes", new Vector3(0f, 1.8f, 19.5f), new Vector3(14f, 3.2f, 15f), new Color(0.45f, 0.62f, 1.1f, 0.32f), 28f);
        CreateAmbientDustField("Hall floating crimson ash", new Vector3(0f, 2.0f, 45f), new Vector3(20f, 3.8f, 20f), new Color(1.4f, 0.25f, 0.38f, 0.36f), 40f);

        // Flickering miniature flames on the 3 altar candles
        for (int i = 0; i < 3; i++)
        {
            Vector3 cp = new Vector3(-1.25f + i * 0.23f, 1.18f + i * 0.025f, 52.35f);
            CreateTorchFireParticles(decor, cp, 0.26f);
            CreateHaloBillboard("Candle halo", decor, cp + Vector3.up * 0.04f, 0.42f, torchHaloMat);
        }
        var altarCandleLight = LightAt(new Vector3(-1.02f, 1.45f, 52.35f), new Color(1f, 0.56f, 0.22f), 1.9f, 4.5f);
        var cf = altarCandleLight.gameObject.AddComponent<CryptTorchFlicker>();
        cf.baseIntensity = 1.9f;
        cf.amplitude = 0.32f;
        cf.speed = 9.5f;
        cf.positionJitter = 0.015f;

        // Subtle gothic set dressing from existing Viking Village props (strictly decorative, outside walk paths)
        PlaceDecorativePrefab("Assets/Viking Village/Prefabs/Props/pf_skull_01.prefab", new Vector3(-5.1f, 0.04f, 14.5f), Quaternion.Euler(0, 34, 0), 0.9f);
        PlaceDecorativePrefab("Assets/Viking Village/Prefabs/Props/pf_skull_02.prefab", new Vector3(5.2f, 0.04f, 21.8f), Quaternion.Euler(0, -52, 0), 0.85f);
        PlaceDecorativePrefab("Assets/Viking Village/Prefabs/Props/pf_skull_01.prefab", new Vector3(-7.4f, 0.05f, 41.2f), Quaternion.Euler(0, 118, 0), 0.95f);
        PlaceDecorativePrefab("Assets/Viking Village/Prefabs/Props/pf_skull_02.prefab", new Vector3(7.1f, 0.05f, 47.4f), Quaternion.Euler(0, -140, 0), 0.9f);
        PlaceDecorativePrefab("Assets/Viking Village/Prefabs/Props/pf_skull_01.prefab", new Vector3(2.3f, 0.05f, 51.6f), Quaternion.Euler(0, -25, 0), 0.85f);
        PlaceDecorativePrefab("Assets/Viking Village/Prefabs/Props/pf_rune_01.prefab", new Vector3(-6.8f, 0.0f, 52.2f), Quaternion.Euler(0, 22, 0), 0.72f);
        PlaceDecorativePrefab("Assets/Viking Village/Prefabs/Props/pf_rune_01.prefab", new Vector3(6.6f, 0.0f, 36.2f), Quaternion.Euler(0, -165, 0), 0.68f);
    }

    static void CreateReflectionProbe(string name, Vector3 position, Vector3 size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(decor, true);
        go.transform.position = position;
        var probe = go.AddComponent<ReflectionProbe>();
        probe.mode = ReflectionProbeMode.Realtime;
        probe.refreshMode = ReflectionProbeRefreshMode.OnAwake;
        probe.timeSlicingMode = ReflectionProbeTimeSlicingMode.NoTimeSlicing;
        probe.size = size;
        probe.intensity = 0.85f;
        probe.boxProjection = true;
        probe.resolution = 128;
        probe.clearFlags = ReflectionProbeClearFlags.SolidColor;
        probe.backgroundColor = new Color(0.05f, 0.07f, 0.14f, 1f);
    }

    static void CreateAmbientDustField(string name, Vector3 center, Vector3 boxSize, Color tint, float rate)
    {
        var go = new GameObject(name);
        go.transform.SetParent(decor, true);
        go.transform.position = center;
        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.prewarm = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 8.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.24f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.11f);
        main.startColor = tint;
        main.maxParticles = 140;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = boxSize;

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.18f;
        noise.frequency = 0.35f;

        var col = ps.colorOverLifetime;
        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.85f, 0.3f), new GradientAlphaKey(0.85f, 0.7f), new GradientAlphaKey(0f, 1f) }
        );
        col.color = grad;

        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = dustParticleMat;
        r.shadowCastingMode = ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    static void PlaceDecorativePrefab(string assetPath, Vector3 position, Quaternion rotation, float scale)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (!prefab) return;
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, decor);
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.transform.localScale = Vector3.one * scale;
        foreach (var col in instance.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(col);
        foreach (var rb in instance.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
    }
}
