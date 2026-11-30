using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SceneSetup
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    public static void CreateScene()
    {
        DirectoryUtil.Ensure("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox;
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 1f, -10f);

        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1f;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("SceneSetup: saved " + ScenePath);
    }

    public static void AddCube()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        cube.transform.position = Vector3.zero;
        var cam = Camera.main;
        if (cam != null) cam.transform.position += new Vector3(0f, 1f, 0f); // камера приподнята, чтобы куб был в кадре
        EditorSceneManager.SaveScene(scene);
        Debug.Log("SceneSetup: added Cube");
    }

    public static void MoveCamera()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath);
        var cam = Camera.main;
        if (cam != null) cam.transform.position = new Vector3(0f, 3f, -12f);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("SceneSetup: moved camera");
    }

    public static void AddDocsFolder() { DirectoryUtil.Ensure("Docs"); }
}

public static class DirectoryUtil
{
    public static void Ensure(string p)
    {
        if (!System.IO.Directory.Exists(p)) System.IO.Directory.CreateDirectory(p);
    }
}
