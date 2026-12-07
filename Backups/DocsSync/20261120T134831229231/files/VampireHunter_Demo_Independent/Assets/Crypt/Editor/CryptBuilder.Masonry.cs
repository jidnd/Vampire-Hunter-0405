using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static partial class CryptBuilder
{
    static Material cryptPaving, dampStone, ashPaving, ashPavingWorn, ashPavingEdge, ashWall, mortar, ashMortar;
    static Material coffinBody, coffinLid, limestoneCut, burialIron, altarStone, altarSoot, altarCut;

    static void BuildMasonryMaterials()
    {
        var limestoneSource = LoadStoneSource("Limestone");
        var sandstoneSource = LoadStoneSource("Sandstone");
        var limestone = BakeStoneMaps("Limestone", limestoneSource, .59f, 23, 2.8f, .42f);
        var damp = BakeStoneMaps("Salt-stained limestone", limestoneSource, .59f, 37, 2.8f, .42f, true);
        var slate = BakeStoneMaps("Flagstone", limestoneSource, .59f, 49, 1.3f, .22f);
        var sandstone = BakeStoneMaps("Sandstone", sandstoneSource, .38f, 71, 1.65f, .52f);
        var worn = BakeStoneMaps("Worn sandstone", sandstoneSource, .38f, 83, 1.25f, .15f);
        Object.DestroyImmediate(limestoneSource);
        Object.DestroyImmediate(sandstoneSource);

        stone = StoneMaterial("Stone", new Color(.49f,.48f,.455f), limestone, .64f);
        trim = StoneMaterial("Worn edges", new Color(.52f,.50f,.46f), limestone, .48f);
        dark = StoneMaterial("Charcoal", new Color(.31f,.315f,.32f), limestone, .62f);
        dampStone = StoneMaterial("Damp wall limestone", new Color(.49f,.48f,.455f), damp, .63f);
        cryptPaving = StoneMaterial("Crypt flagstone", new Color(.44f,.445f,.435f), slate, .48f);
        stoneWarm = StoneMaterial("Stone warm", new Color(.46f,.43f,.393f), slate, .53f);
        stoneCold = StoneMaterial("Stone cold", new Color(.40f,.435f,.46f), slate, .49f);
        mortar = StoneMaterial("Crypt mortar", new Color(.365f,.353f,.327f), worn, .26f);
        coffinLid = StoneMaterial("Hewn coffin limestone", new Color(.48f,.51f,.54f), limestone, .74f);
        coffinBody = StoneMaterial("Weathered coffin limestone", new Color(.407f,.425f,.442f), limestone, .77f);
        limestoneCut = StoneMaterial("Exposed limestone fracture", new Color(.58f,.563f,.525f), limestone, 1.02f);

        ashPaving = StoneMaterial("Worn hall sandstone", new Color(.435f,.418f,.389f), worn, .42f);
        ashPavingWorn = StoneMaterial("Hall sandstone worn faces", new Color(.457f,.439f,.407f), worn, .36f);
        ashPavingEdge = StoneMaterial("Hall sandstone edges", new Color(.402f,.382f,.35f), sandstone, .65f);
        ashWall = StoneMaterial("Hall masonry", new Color(.424f,.398f,.36f), sandstone, .59f);
        ashMortar = StoneMaterial("Hall mortar", new Color(.312f,.292f,.267f), worn, .29f);
        altarStone = StoneMaterial("Carved altar sandstone", new Color(.46f,.422f,.364f), sandstone, .78f);
        altarSoot = StoneMaterial("Soot in altar recesses", new Color(.30f,.282f,.256f), sandstone, .65f);
        altarCut = StoneMaterial("Exposed sandstone fracture", new Color(.54f,.481f,.397f), sandstone, .9f);
        burialIron = Mat("Oxidized burial iron", new Color(.203f,.16f,.112f), .39f);
        burialIron.SetFloat("_Smoothness", .14f);
        burialIron.SetTexture("_BaseMap", limestone.color);
    }

    static Material StoneMaterial(string name, Color tint,
        (Texture2D color, Texture2D normal) maps, float relief)
    {
        var material = Mat(name, tint);
        material.SetTexture("_BaseMap", maps.color);
        material.SetTexture("_BumpMap", maps.normal);
        material.SetFloat("_BumpScale", relief);
        material.SetFloat("_Smoothness", .055f);
        material.SetFloat("_EnvironmentReflections", 0);
        material.EnableKeyword("_NORMALMAP");
        material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
        return material;
    }

    static Texture2D LoadStoneSource(string name)
    {
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        string path = Path.Combine(Application.dataPath, "Crypt/Editor/MasonryTextures", name + ".png");
        if (!texture.LoadImage(File.ReadAllBytes(path)))
            throw new InvalidDataException("Cannot decode masonry source: " + path);
        return texture;
    }

    static (Texture2D color, Texture2D normal) BakeStoneMaps(string name, Texture2D source,
        float referenceGrey, int seed, float bedding, float erosion, bool dampWall = false)
    {
        const int size = 256;
        var samples = new float[size * size];
        var albedo = new Color32[samples.Length];
        var normals = new Color32[samples.Length];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            int index = y * size + x;
            float u = (float)x / size, v = (float)y / size;
            float masses = StoneNoise(u, v, 4, 5, seed);
            float shift = .11f * (StoneNoise(u, v, 4, 4, seed + 3) - .5f);
            float bands = StoneNoise(u, v + shift, 4, Mathf.RoundToInt(13 * bedding), seed + 5);
            float grain = StoneNoise(u + shift, v, 31, 39, seed + 7);
            float pits = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.17f, .42f, grain));
            var original = TileStoneSource(source, u, v);
            float weathering = (masses - .5f) * (.046f + .09f * erosion)
                + (bands - .5f) * erosion * .052f;
            samples[index] = weathering + grain * erosion * .14f - pits * erosion * .093f
                + original.grayscale * erosion * .2f;
            float value = .74f + (original.grayscale - referenceGrey) * (1f + .85f * erosion) + weathering;
            float wet = 0;
            if (dampWall)
            {
                // The damp map is sampled upright on the lowest course only, with its bottom kept at the floor.
                float tide = .13f + .48f * StoneNoise(u, .2f, 8, 3, 89)
                    + .065f * StoneNoise(u, v, 27, 12, 91);
                wet = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(tide-.18f, tide+.04f, v));
                float crust = Mathf.Max(0, 1 - Mathf.Abs(v - tide) / .065f)
                    * Mathf.InverseLerp(.38f, .9f, grain);
                value = value * (1 - wet * .36f) + crust * .18f;
            }
            albedo[index] = new Color(value + (original.r - original.grayscale) * .23f, value + wet * .014f,
                value + (original.b - original.grayscale) * .23f - wet * .027f);
        }

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = samples[y * size + (x + 1) % size] - samples[y * size + (x + size - 1) % size];
            float dy = samples[((y + 1) % size) * size + x] - samples[((y + size - 1) % size) * size + x];
            var normal = new Vector3(-dx * 7, -dy * 7, 1).normalized;
            // Alpha 1 supports both RGB unpacking and URP's packed RG/AG unpacking.
            normals[y * size + x] = new Color(normal.x * .5f + .5f, normal.y * .5f + .5f, normal.z * .5f + .5f, 1);
        }

        return (SaveStoneMap(name + " color", albedo, size, false),
            SaveStoneMap(name + " relief", normals, size, true));
    }

    static Color TileStoneSource(Texture2D source, float u, float v)
    {
        const float blendWidth = .065f;
        float a = Mathf.SmoothStep(.5f, 0, Mathf.Min(u, 1-u)/blendWidth);
        float b = Mathf.SmoothStep(.5f, 0, Mathf.Min(v, 1-v)/blendWidth);
        var main = Color.Lerp(source.GetPixelBilinear(u,v), source.GetPixelBilinear(1-u,v), a);
        var opposing = Color.Lerp(source.GetPixelBilinear(u,1-v), source.GetPixelBilinear(1-u,1-v), a);
        return Color.Lerp(main, opposing, b);
    }

    static Texture2D SaveStoneMap(string name, Color32[] pixels, int size, bool linear)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true, linear)
        {
            name = name, wrapMode = TextureWrapMode.Repeat,
            filterMode = FilterMode.Trilinear, anisoLevel = 4
        };
        texture.SetPixels32(pixels);
        texture.Apply(true, false);
        Asset(texture, Root + name + ".asset");
        return texture;
    }

    // Periodic value noise keeps both the surface color and its normal continuous at UV seams.
    static float StoneNoise(float u, float v, int width, int height, int seed)
    {
        float sx = Mathf.Repeat(u, 1) * width, sy = Mathf.Repeat(v, 1) * height;
        int x0 = Mathf.FloorToInt(sx), y0 = Mathf.FloorToInt(sy);
        int x1 = (x0 + 1) % width, y1 = (y0 + 1) % height;
        float x = sx - x0, y = sy - y0;
        x = x*x*(3-2*x);
        y = y*y*(3-2*y);
        return Mathf.Lerp(Mathf.Lerp(StoneHash(x0,y0,seed), StoneHash(x1,y0,seed), x),
            Mathf.Lerp(StoneHash(x0,y1,seed), StoneHash(x1,y1,seed), x), y);
    }

    static float StoneHash(int x, int y, int seed)
    {
        unchecked
        {
            uint key = (uint)x * 0x8DA6B343u ^ (uint)y * 0xD8163841u ^ (uint)seed * 0xCB1AB31Fu;
            key ^= key >> 16;
            key *= 0x7FEB352Du;
            key ^= key >> 15;
            key *= 0x846CA68Bu;
            return ((key ^ (key >> 16)) & 0xFFFF) / 65535f;
        }
    }

    static void HewnBlock(string name, Vector3 center, Vector3 size, Material surface,
        Material cut, float angle, int chippedCorner, float chipDepth, Material lowerFace = null)
    {
        float offset = Vector3.Dot(center, new Vector3(.19f,.11f,.27f));
        var mesh = HewnStoneMesh(name, size, chippedCorner, chipDepth, offset, cut, lowerFace);
        Asset(mesh, Root + "CarvedDetail_" + detailMeshIndex++ + ".asset");
        var gameObject = new GameObject(name);
        gameObject.transform.SetParent(decor);
        gameObject.transform.SetPositionAndRotation(center, Quaternion.Euler(0, angle, 0));
        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        gameObject.AddComponent<MeshRenderer>().sharedMaterials = lowerFace
            ? new[] {surface, cut, lowerFace} : new[] {surface, cut};
    }

    static Mesh HewnStoneMesh(string name, Vector3 size, int chippedCorner, float chipDepth,
        float offset, bool hasFractureMaterial, bool hasLowerMaterial, float bevelRatio = .13f)
    {
        float x = size.x * .5f, y = size.y * .5f, z = size.z * .5f;
        float bevel = Mathf.Min(x, z) * bevelRatio;
        float shoulder = Mathf.Min(.087f, y * .74f);
        var bottom = StoneOutline(x, z, -y, bevel, chippedCorner, 0);
        var rim = StoneOutline(x, z, y - shoulder, bevel, chippedCorner, chipDepth * .18f);
        var top = StoneOutline(x - .012f, z - .012f, y, bevel, chippedCorner, chipDepth);
        var vertices = new List<Vector3>(96);
        var uv = new List<Vector2>(96);
        var body = new List<int>();
        var fractures = new List<int>();
        var underside = new List<int>();

        void Face(List<int> indices, bool cap, params Vector3[] points)
        {
            int start = vertices.Count;
            Vector3 axis = (points[points.Length - 1] - points[0]).normalized;
            foreach (var point in points)
            {
                vertices.Add(point);
                uv.Add(cap ? new Vector2(point.x, point.z) * .67f + Vector2.one*offset :
                    new Vector2(Vector3.Dot(point, axis) * .67f + offset, point.y * .74f + offset));
            }
            for (int i = 1; i + 1 < points.Length; i++)
            {
                indices.Add(start);
                indices.Add(start + i);
                indices.Add(start + i + 1);
            }
        }

        for (int i = 0; i < 8; i++)
        {
            int next = (i + 1) % 8;
            Face(hasLowerMaterial ? underside : body, false, bottom[i], rim[i], rim[next], bottom[next]);
            var strip = hasFractureMaterial && i == (chippedCorner * 2 + 7) % 8 ? fractures : body;
            Face(strip, false, rim[i], top[i], top[next], rim[next]);
        }
        System.Array.Reverse(top); // The top cap faces up in Unity's XZ plane.
        Face(body, true, top);
        Face(body, true, bottom);
        var mesh = new Mesh { name = name, subMeshCount = hasLowerMaterial ? 3 : hasFractureMaterial ? 2 : 1 };
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(body, 0);
        if (hasFractureMaterial) mesh.SetTriangles(fractures, 1);
        if (hasLowerMaterial) mesh.SetTriangles(underside, 2);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Vector3[] StoneOutline(float x, float z, float y, float bevel, int corner, float chip)
    {
        float a = bevel * .8f + (corner == 0 ? chip : 0);
        float b = bevel * 1.1f + (corner == 1 ? chip : 0);
        float c = bevel * .64f + (corner == 2 ? chip : 0);
        float d = bevel + (corner == 3 ? chip : 0);
        return new[] {new Vector3(-x+a,y,-z),new Vector3(x-b,y,-z),
            new Vector3(x,y,-z+b*.74f),new Vector3(x,y,z-c),
            new Vector3(x-c*.86f,y,z),new Vector3(-x+d,y,z),
            new Vector3(-x,y,z-d*.76f),new Vector3(-x,y,-z+a*.8f)};
    }
}
