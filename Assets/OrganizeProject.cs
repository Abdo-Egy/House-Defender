#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class OrganizeProject
{
    [MenuItem("Tools/Organize Project")]

    public static void Organize()
    {
        CreateDefaultFolders();
        CreateScene();
        OrganizeHierarchy();

    }
    public static void CreateDefaultFolders()
    {
        AssetDatabase.CreateFolder("Assets", "_project");
        AssetDatabase.CreateFolder("Assets/_project", "Scripts");
        AssetDatabase.CreateFolder("Assets/_project/Scripts", "Core");
        AssetDatabase.CreateFolder("Assets/_project/Scripts/Core", "Interfaces");
        AssetDatabase.CreateFolder("Assets/_project/Scripts/Core", "ScriptableObjects");
        AssetDatabase.CreateFolder("Assets/_project/Scripts/Core", "Data");
		AssetDatabase.CreateFolder("Assets/_project/Scripts/Core", "Input");
        AssetDatabase.CreateFolder("Assets/_project/Scripts", "Utilities");
        AssetDatabase.CreateFolder("Assets/_project/Scripts", "Network");
        AssetDatabase.CreateFolder("Assets/_project/Scripts", "Systems");
        AssetDatabase.CreateFolder("Assets/_project/Scripts/Systems", "Shared");
        AssetDatabase.CreateFolder("Assets/_project/Scripts/Systems", "Player");
        AssetDatabase.CreateFolder("Assets/_project", "Prefabs");
        AssetDatabase.CreateFolder("Assets/_project", "Materials");
        AssetDatabase.CreateFolder("Assets/_project", "Textures");
        AssetDatabase.CreateFolder("Assets/_project", "Audios");
        AssetDatabase.CreateFolder("Assets/_project", "Scenes");
        AssetDatabase.CreateFolder("Assets/_project", "Animations");
        AssetDatabase.CreateFolder("Assets/_project", "Models");
        AssetDatabase.CreateFolder("Assets/_project", "Fonts");
        AssetDatabase.CreateFolder("Assets/_project", "ScriptableObjects");
		AssetDatabase.CreateFolder("Assets/_project", "UI");
		AssetDatabase.CreateFolder("Assets/_project/UI", "UXML");
		AssetDatabase.CreateFolder("Assets/_project/UI", "USS");
        AssetDatabase.CreateFolder("Assets/_project", "TEST");
        AssetDatabase.Refresh();
    }
    public static void CreateScene()
    {
        var MainMenu = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(MainMenu, "Assets/_project/Scenes/MainMenu.unity");

        var Game = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(Game, "Assets/_project/Scenes/Game.unity");

        EditorSceneManager.OpenScene("Assets/_project/Scenes/Game.unity");
    }
    public static void OrganizeHierarchy()
    {
        GameObject root = new GameObject("ROOT");

        new GameObject("======== Tools ========").transform.SetParent(root.transform);
        new GameObject(" ").transform.SetParent(root.transform);

        new GameObject("======== Scripts ========").transform.SetParent(root.transform);
        new GameObject(" ").transform.SetParent(root.transform);

        new GameObject("======== Base ========").transform.SetParent(root.transform);
        new GameObject(" ").transform.SetParent(root.transform);

        new GameObject("======== UI ========").transform.SetParent(root.transform);
        new GameObject(" ").transform.SetParent(root.transform);

        new GameObject("======== Environment ========").transform.SetParent(root.transform);
        new GameObject(" ").transform.SetParent(root.transform);

        new GameObject("======== Gameplay ========").transform.SetParent(root.transform);
        new GameObject(" ").transform.SetParent(root.transform);

        new GameObject("======== TEST ========").transform.SetParent(root.transform);
    }
}
#endif