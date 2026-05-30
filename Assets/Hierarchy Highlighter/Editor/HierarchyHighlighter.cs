using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System;
namespace Hierarchy.Highlighter
{
    
[InitializeOnLoad]
public static class HierarchyHighlighter
{
    private static Dictionary<string, HighlightData> _highlightedObjects = new Dictionary<string, HighlightData>();
    private static bool _isEnabled = true;
    private static bool _isReloading = false;

    private static readonly Color[] presetColors = new Color[]
    {
        Color.red,
        new Color(0, 0.5f, 0),
        Color.blue,
        Color.yellow,
        new Color(1, 0.5f, 0),
        Color.magenta,
        Color.cyan,
        Color.gray
    };

    [System.Serializable]
    private class HighlightData
    {
        public Color color;
        public string hexColor;
        public string name;
        public string path;
        public string guid;
    }

    [System.Serializable]
    private class SaveData
    {
        public List<string> guids = new List<string>();
        public List<string> paths = new List<string>();
        public List<string> hexColors = new List<string>();
        public List<string> names = new List<string>();
    }

    static HierarchyHighlighter()
    {
        EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyGUI;
        EditorApplication.quitting += SaveBeforeQuit;
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        UnityEditor.SceneManagement.EditorSceneManager.sceneOpened += OnSceneOpened;
        UnityEditor.SceneManagement.EditorSceneManager.sceneSaved += OnSceneSaved;
        AssemblyReloadEvents.beforeAssemblyReload += OnBeforeAssemblyReload;
        AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
        EditorApplication.update += OnEditorUpdate;
        EditorApplication.hierarchyChanged += OnHierarchyChanged;
        LoadHighlights();
    }

    #region Event Handlers
    private static void OnEditorUpdate()
    {
        if (_isReloading && !EditorApplication.isCompiling)
        {
            _isReloading = false;
            LoadHighlights();
        }
    }

    private static void OnBeforeAssemblyReload()
    {
        _isReloading = true;
        SaveHighlights();
    }

    private static void OnAfterAssemblyReload()
    {
    }

    private static void OnHierarchyChanged()
    {
        UpdateObjectPaths();
    }

    private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, UnityEditor.SceneManagement.OpenSceneMode mode)
    {
        LoadHighlights();
    }

    private static void OnSceneSaved(UnityEngine.SceneManagement.Scene scene)
    {
        SaveHighlights();
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            SaveHighlights();
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            LoadHighlights();
        }
    }
    #endregion

    #region Core Functionality
    private static void OnHierarchyGUI(int instanceID, Rect rect)
    {
        var obj = EditorUtility.InstanceIDToObject(instanceID) as GameObject;
        if (obj == null || !_isEnabled) return;

        foreach (var pair in _highlightedObjects)
        {
            var data = pair.Value;
            if (obj.GetInstanceID() == instanceID && 
                (GetGameObjectPath(obj) == data.path || GetObjectGUID(obj) == data.guid))
            {
                var bgRect = new Rect(rect.x, rect.y, rect.width + 500, rect.height);
                EditorGUI.DrawRect(bgRect, data.color);
                
                var style = new GUIStyle(EditorStyles.label)
                {
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = GetContrastColor(data.color) }
                };
                
                EditorGUI.LabelField(rect, obj.name, style);
                break;
            }
        }
    }

    private static Color GetContrastColor(Color bg)
    {
        float luminance = (0.299f * bg.r + 0.587f * bg.g + 0.114f * bg.b);
        return luminance > 0.6f ? Color.black : Color.white;
    }

    public static void HighlightObject(GameObject obj, Color color)
    {
        if (obj == null) return;
        
        string guid = GetObjectGUID(obj);
        string path = GetGameObjectPath(obj);
        
        _highlightedObjects[guid] = new HighlightData
        {
            color = color,
            hexColor = ColorUtility.ToHtmlStringRGBA(color),
            name = obj.name,
            path = path,
            guid = guid
        };
        
        SaveHighlights();
        EditorApplication.RepaintHierarchyWindow();
    }

    public static void RemoveHighlight(GameObject obj)
    {
        if (obj == null) return;
        
        string guid = GetObjectGUID(obj);
        if (_highlightedObjects.Remove(guid))
        {
            SaveHighlights();
            EditorApplication.RepaintHierarchyWindow();
        }
    }
    #endregion

    #region Persistence
    private static string GetSceneHighlightPath()
    {
        string scenePath = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(scenePath)) return null;
        
        string directory = Path.GetDirectoryName(scenePath);
        string sceneName = Path.GetFileNameWithoutExtension(scenePath);
        return Path.Combine(directory, $".{sceneName}.highlights.json");
    }

    private static string GetGameObjectPath(GameObject obj)
    {
        string path = "/" + obj.name;
        while (obj.transform.parent != null)
        {
            obj = obj.transform.parent.gameObject;
            path = "/" + obj.name + path;
        }
        return path;
    }

    private static string GetObjectGUID(GameObject obj)
    {
        if (PrefabUtility.IsPartOfPrefabInstance(obj) || PrefabUtility.IsPartOfPrefabAsset(obj))
        {
            string assetPath = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(obj);
            if (!string.IsNullOrEmpty(assetPath))
            {
                return AssetDatabase.AssetPathToGUID(assetPath) + "_" + GetGameObjectPath(obj);
            }
        }
        
        string scenePath = UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path;
        string sceneGuid = AssetDatabase.AssetPathToGUID(scenePath);
        return sceneGuid + "_" + GetGameObjectPath(obj);
    }

    private static void UpdateObjectPaths()
    {
        bool changed = false;
        var newHighlightedObjects = new Dictionary<string, HighlightData>();
        
        foreach (var pair in _highlightedObjects)
        {
            var data = pair.Value;
            GameObject obj = FindObjectByGuidOrPath(data.guid, data.path);
            
            if (obj != null)
            {
                string newPath = GetGameObjectPath(obj);
                if (newPath != data.path)
                {
                    data.path = newPath;
                    changed = true;
                }
                newHighlightedObjects[data.guid] = data;
            }

        }
        
        if (changed)
        {
            _highlightedObjects = newHighlightedObjects;
            SaveHighlights();
        }
    }

    private static GameObject FindObjectByGuidOrPath(string guid, string oldPath)
    {
        if (guid.Contains("_"))
        {
            string[] parts = guid.Split('_');
            if (parts.Length >= 2)
            {
                string assetGuid = parts[0];
                string assetPath = AssetDatabase.GUIDToAssetPath(assetGuid);
                if (!string.IsNullOrEmpty(assetPath))
                {
                    GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                    if (prefab != null)
                    {
                        return prefab;
                    }
                }
            }
        }
        
        GameObject[] rootObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        return FindGameObjectByPath(rootObjects, oldPath);
    }

    private static void SaveBeforeQuit()
    {
        SaveHighlights();
    }

    private static void SaveHighlights()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        var saveData = new SaveData();
        
        foreach (var pair in _highlightedObjects)
        {
            saveData.guids.Add(pair.Key);
            saveData.paths.Add(pair.Value.path);
            saveData.hexColors.Add(pair.Value.hexColor);
            saveData.names.Add(pair.Value.name);
        }
        
        string json = JsonUtility.ToJson(saveData, true);
        string filePath = GetSceneHighlightPath();

        if (!string.IsNullOrEmpty(filePath))
        {
            try
            {
                File.WriteAllText(filePath, json);
                AssetDatabase.Refresh();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save highlights: {e.Message}");
            }
        }
    }

    private static void LoadHighlights()
    {
        _highlightedObjects.Clear();
        
        string filePath = GetSceneHighlightPath();
        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath)) return;

        try
        {
            string json = File.ReadAllText(filePath);
            var saveData = JsonUtility.FromJson<SaveData>(json);
            if (saveData == null || saveData.guids == null) return;

            for (int i = 0; i < saveData.guids.Count; i++)
            {
                string guid = saveData.guids[i];
                string path = i < saveData.paths.Count ? saveData.paths[i] : "";
                
                GameObject obj = FindObjectByGuidOrPath(guid, path);
                
                if (obj != null && i < saveData.hexColors.Count && 
                    ColorUtility.TryParseHtmlString("#" + saveData.hexColors[i], out Color color))
                {
                    string newPath = GetGameObjectPath(obj);
                    _highlightedObjects[guid] = new HighlightData
                    {
                        color = color,
                        hexColor = saveData.hexColors[i],
                        name = i < saveData.names.Count ? saveData.names[i] : obj.name,
                        path = newPath,
                        guid = guid
                    };
                }
            }
            EditorApplication.RepaintHierarchyWindow();
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Failed to load highlights: {e.Message}");
        }
    }

    private static GameObject FindGameObjectByPath(GameObject[] rootObjects, string path)
    {
        if (string.IsNullOrEmpty(path)) return null;
        
        string[] parts = path.Split('/');
        if (parts.Length < 2) return null;

        GameObject current = null;
        foreach (var root in rootObjects)
        {
            if (root.name == parts[1])
            {
                current = root;
                break;
            }
        }
        if (current == null) return null;

        for (int i = 2; i < parts.Length; i++)
        {
            bool found = false;
            foreach (Transform child in current.transform)
            {
                if (child.name == parts[i])
                {
                    current = child.gameObject;
                    found = true;
                    break;
                }
            }
            if (!found) return null;
        }
        return current;
    }
    #endregion

    #region Menu Items
    [MenuItem("GameObject/Highlight/Set Custom Color", false, 20)]
    private static void SetHighlight(MenuCommand command)
    {
        var go = command.context as GameObject;
        if (go == null) return;

        var window = EditorWindow.GetWindow<HighlightColorWindow>(true, "Select Highlight Color");
        window.SetGameObject(go);
        window.ShowUtility();
    }

    [MenuItem("GameObject/Highlight/Red", false, 21)]
    private static void SetRed(MenuCommand command) => SetPresetColor(command, Color.red);
    
    [MenuItem("GameObject/Highlight/Green", false, 22)]
    private static void SetGreen(MenuCommand command) => SetPresetColor(command, new Color(0, 0.5f, 0));
    
    [MenuItem("GameObject/Highlight/Blue", false, 23)]
    private static void SetBlue(MenuCommand command) => SetPresetColor(command, Color.blue);
    
    [MenuItem("GameObject/Highlight/Yellow", false, 24)]
    private static void SetYellow(MenuCommand command) => SetPresetColor(command, Color.yellow);
    
    [MenuItem("GameObject/Highlight/Orange", false, 25)]
    private static void SetOrange(MenuCommand command) => SetPresetColor(command, new Color(1, 0.5f, 0));
    
    [MenuItem("GameObject/Highlight/Magenta", false, 26)]
    private static void SetMagenta(MenuCommand command) => SetPresetColor(command, Color.magenta);
    
    [MenuItem("GameObject/Highlight/Cyan", false, 27)]
    private static void SetCyan(MenuCommand command) => SetPresetColor(command, Color.cyan);
    
    [MenuItem("GameObject/Highlight/Gray", false, 28)]
    private static void SetGray(MenuCommand command) => SetPresetColor(command, Color.gray);

    [MenuItem("GameObject/Highlight/Remove Highlight", false, 40)]
    private static void RemoveHighlight(MenuCommand command)
    {
        RemoveHighlight(command.context as GameObject);
    }

    [MenuItem("Tools/Hierarchy Highlighter/Toggle Highlighting")]
    private static void ToggleHighlighting()
    {
        _isEnabled = !_isEnabled;
        EditorApplication.RepaintHierarchyWindow();
    }

    private static void SetPresetColor(MenuCommand command, Color color)
    {
        var go = command.context as GameObject;
        if (go != null) HighlightObject(go, color);
    }
    #endregion
}

public class HighlightColorWindow : EditorWindow
{
    private GameObject _targetObject;
    private Color _selectedColor = Color.yellow;

    public void SetGameObject(GameObject go)
    {
        _targetObject = go;
    }

    private void OnGUI()
    {
        _selectedColor = EditorGUILayout.ColorField("Color", _selectedColor);
        
        GUILayout.Space(20);
        
        EditorGUILayout.BeginHorizontal();
        {
            if (GUILayout.Button("Cancel")) Close();
            if (GUILayout.Button("Apply"))
            {
                HierarchyHighlighter.HighlightObject(_targetObject, _selectedColor);
                Close();
            }
        }
        EditorGUILayout.EndHorizontal();
    }
}
}