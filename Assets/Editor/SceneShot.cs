using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneShot
{
    public static void Capture()
    {
        string outDir = GetArg("-outDir") ?? "Docs";
        string outName = GetArg("-outName") ?? "scene.png";
        string scenePath = GetArg("-scene") ?? "Assets/Scenes/Main.unity";
        Directory.CreateDirectory(outDir);

        var scene = EditorSceneManager.OpenScene(scenePath);
        scene = SceneManager.GetActiveScene();

        var cam = Camera.main;
        if (cam == null)
        {
            foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) { cam = c; break; }
        }

        const int w = 1280, h = 720;
        string pngPath = Path.Combine(outDir, outName);
        if (cam != null)
        {
            var rt = new RenderTexture(w, h, 24);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            cam.targetTexture = rt;
            cam.Render();
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            cam.targetTexture = null;
            RenderTexture.active = prev;
            rt.Release();
            File.WriteAllBytes(pngPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            Debug.Log("SceneShot: wrote " + pngPath);
        }
        else Debug.LogWarning("SceneShot: no camera found");

        var sb = new StringBuilder();
        sb.AppendLine("Unity " + Application.unityVersion);
        sb.AppendLine("Scene name=" + scene.name + " path=" + scene.path + " isLoaded=" + scene.isLoaded + " rootCount=" + scene.rootCount);
        sb.AppendLine("camera=" + (cam != null ? cam.name + " pos=" + cam.transform.position : "NONE"));
        sb.AppendLine("--- hierarchy ---");
        foreach (var root in scene.GetRootGameObjects()) Dump(sb, root.transform, 0);
        string baseName = Path.Combine(outDir, Path.GetFileNameWithoutExtension(outName));
        File.WriteAllText(baseName + ".hierarchy.txt", sb.ToString());
        File.WriteAllText(baseName + ".scenecheck.txt",
            "scene opened without errors: " + scene.isLoaded + "\n" +
            "unity version: " + Application.unityVersion + "\n" +
            sb.ToString());
        Debug.Log("SceneShot: hierarchy dumped");
    }

    static void Dump(StringBuilder sb, Transform t, int depth)
    {
        sb.Append(new string(' ', depth * 2));
        sb.Append(t.gameObject.name + " active=" + t.gameObject.activeInHierarchy + " pos=" + t.position);
        sb.Append(" components=[");
        foreach (var comp in t.gameObject.GetComponents<Component>()) sb.Append((comp != null ? comp.GetType().Name : "MISSING") + " ");
        sb.AppendLine("]");
        foreach (Transform child in t) Dump(sb, child, depth + 1);
    }

    static string GetArg(string name)
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++) if (args[i] == name) return args[i + 1];
        return null;
    }
}
