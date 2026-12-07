using System;
using System.IO;
using System.Linq;
using UnityEditor;

public static class CryptBuildProfile
{
    [MenuItem("Vampire Demo/Crypt/Use 04 and 05 Build Profile")]
    public static void Configure()
    {
        if (!File.Exists(CryptBuilder.ScenePath) || string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(CryptBuilder.ScenePath)))
            throw new InvalidOperationException("Generate the 04 / 05 scene before configuring its build profile.");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(CryptBuilder.ScenePath, true) };
    }
    public static void Validate()
    {
        Configure();
        var dependencies = AssetDatabase.GetDependencies(CryptBuilder.ScenePath, true);
        const string telegraphShader = "Assets/Crypt/Shaders/CryptTelegraph.shader";
        if (!dependencies.Contains(telegraphShader))
            throw new InvalidOperationException("The saved Crypt scene must reference its telegraph material before building.");
        var failures = dependencies.Where(path =>
        {
            if (!path.StartsWith("Assets/", StringComparison.Ordinal)) return false;
            if (!File.Exists(path)) return true;
            var info = new FileInfo(path);
            return info.Length < 1024 && File.ReadAllText(path).StartsWith("version https://git-lfs.github.com/spec/v1", StringComparison.Ordinal);
        }).ToArray();
        if (failures.Length > 0) throw new InvalidOperationException("Restore missing 04 / 05 dependencies before building:\n" + string.Join("\n", failures));
    }
}
