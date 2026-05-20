using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Unity6NetworkMigration
{
    private const string FightScenePath = "Assets/_Project/Scenes/FightScene.unity";
    private const string PlayerPrefabPath = "Assets/_Project/Prefabs/RPG-Character Variant.prefab";
    private const string MagicFirePrefabPath = "Assets/_Project/Prefabs/Magic fire 1.prefab";
    private const string NetworkPrefabsPath = "Assets/DefaultNetworkPrefabs.asset";

    [MenuItem("Tools/Unity 6 Migration/Fix Netcode Scene")]
    public static void FixNetcodeScene()
    {
        EditorSettings.serializationMode = SerializationMode.ForceText;

        GameObject playerPrefab = FixPlayerPrefab();
        GameObject magicFirePrefab = FixNetworkPrefab(MagicFirePrefabPath, false);
        NetworkPrefabsList prefabsList = BuildNetworkPrefabsList(playerPrefab, magicFirePrefab);

        Scene scene = EditorSceneManager.OpenScene(FightScenePath, OpenSceneMode.Single);
        int removed = RemoveMissingScriptsInScene(scene);
        NetworkManager networkManager = EnsureNetworkManager(playerPrefab, prefabsList);
        AssignMyNetManagerReferences(networkManager, playerPrefab, prefabsList);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Unity 6 migration finished. Removed {removed} missing script component(s), configured NetworkManager, UnityTransport, player prefab, and NetworkPrefabs list.");
    }

    private static GameObject FixPlayerPrefab()
    {
        GameObject prefab = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        RemoveMissingScriptsRecursive(prefab);

        if (prefab.GetComponent<NetworkObject>() == null)
            prefab.AddComponent<NetworkObject>();

        if (prefab.GetComponent<NetworkAnimator>() == null)
            prefab.AddComponent<NetworkAnimator>();

        NetworkAnimator networkAnimator = prefab.GetComponent<NetworkAnimator>();
        Animator animator = prefab.GetComponent<Animator>();
        if (networkAnimator != null && animator != null)
            networkAnimator.Animator = animator;

        PrefabUtility.SaveAsPrefabAsset(prefab, PlayerPrefabPath);
        PrefabUtility.UnloadPrefabContents(prefab);
        return AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
    }

    private static GameObject FixNetworkPrefab(string path, bool addNetworkAnimator)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null)
            return null;

        GameObject contents = PrefabUtility.LoadPrefabContents(path);
        RemoveMissingScriptsRecursive(contents);

        if (contents.GetComponent<NetworkObject>() == null)
            contents.AddComponent<NetworkObject>();

        if (addNetworkAnimator && contents.GetComponent<NetworkAnimator>() == null)
            contents.AddComponent<NetworkAnimator>();

        PrefabUtility.SaveAsPrefabAsset(contents, path);
        PrefabUtility.UnloadPrefabContents(contents);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    private static NetworkPrefabsList BuildNetworkPrefabsList(params GameObject[] prefabs)
    {
        NetworkPrefabsList list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(NetworkPrefabsPath);
        if (list == null)
        {
            list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
            AssetDatabase.CreateAsset(list, NetworkPrefabsPath);
        }

        SerializedObject serializedList = new SerializedObject(list);
        SerializedProperty prefabList = serializedList.FindProperty("List");
        prefabList.ClearArray();

        foreach (GameObject prefab in prefabs)
        {
            if (prefab == null || prefab.GetComponent<NetworkObject>() == null)
                continue;

            int index = prefabList.arraySize;
            prefabList.InsertArrayElementAtIndex(index);
            SerializedProperty element = prefabList.GetArrayElementAtIndex(index);
            element.FindPropertyRelative("Override").enumValueIndex = (int)NetworkPrefabOverride.None;
            element.FindPropertyRelative("Prefab").objectReferenceValue = prefab;
            element.FindPropertyRelative("SourcePrefabToOverride").objectReferenceValue = null;
            element.FindPropertyRelative("SourceHashToOverride").uintValue = 0;
            element.FindPropertyRelative("OverridingTargetPrefab").objectReferenceValue = null;
        }

        serializedList.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(list);
        return list;
    }

    private static NetworkManager EnsureNetworkManager(GameObject playerPrefab, NetworkPrefabsList prefabsList)
    {
        NetworkManager[] managers = Object.FindObjectsByType<NetworkManager>(FindObjectsInactive.Include);
        NetworkManager manager = managers.Length > 0 ? managers[0] : null;

        if (manager == null)
        {
            GameObject managerObject = new GameObject("NetworkManager");
            manager = managerObject.AddComponent<NetworkManager>();
        }

        UnityTransport transport = manager.GetComponent<UnityTransport>();
        if (transport == null)
            transport = manager.gameObject.AddComponent<UnityTransport>();

        transport.SetConnectionData("127.0.0.1", 7777, "0.0.0.0");
        manager.NetworkConfig.NetworkTransport = transport;
        manager.NetworkConfig.PlayerPrefab = playerPrefab;
        manager.NetworkConfig.EnableSceneManagement = false;
        manager.NetworkConfig.ForceSamePrefabs = true;
        manager.NetworkConfig.Prefabs.NetworkPrefabsLists.Clear();
        manager.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(prefabsList);

        EditorUtility.SetDirty(manager);
        EditorUtility.SetDirty(transport);
        return manager;
    }

    private static void AssignMyNetManagerReferences(NetworkManager networkManager, GameObject playerPrefab, NetworkPrefabsList prefabsList)
    {
        MyNetManager[] menuManagers = Object.FindObjectsByType<MyNetManager>(FindObjectsInactive.Include);
        foreach (MyNetManager menuManager in menuManagers)
        {
            SerializedObject serialized = new SerializedObject(menuManager);
            serialized.FindProperty("networkManager").objectReferenceValue = networkManager;
            serialized.FindProperty("transport").objectReferenceValue = networkManager.GetComponent<UnityTransport>();
            serialized.FindProperty("playerPrefab").objectReferenceValue = playerPrefab;
            serialized.FindProperty("networkPrefabsList").objectReferenceValue = prefabsList;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(menuManager);
        }
    }

    private static int RemoveMissingScriptsInScene(Scene scene)
    {
        int removed = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
            removed += RemoveMissingScriptsRecursive(root);
        return removed;
    }

    private static int RemoveMissingScriptsRecursive(GameObject gameObject)
    {
        int removed = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(gameObject);
        foreach (Transform child in gameObject.transform)
            removed += RemoveMissingScriptsRecursive(child.gameObject);
        return removed;
    }
}
