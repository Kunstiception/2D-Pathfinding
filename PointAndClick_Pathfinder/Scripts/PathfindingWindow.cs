using System;
using UnityEditor;
using UnityEngine;

// This is the window for the point and click path finder tool that can be accessed in the unity editor
public class PathfindingWindow : EditorWindow
{
    //public static event Action OnAgentCreated;
    
    public static string FilePath = "PointAndClickPathfinderFilePath";

    private string _filePath;

    [MenuItem("Window/ Point and Click Pathfinder")]
    public static void DisplayWindow()
    {
        GetWindow(typeof(PathfindingWindow));
    }

    void OnEnable()
    {
        if (EditorPrefs.GetString(FilePath) != null)
        {
            _filePath = EditorPrefs.GetString(FilePath);
        }
    }

    void OnDisable()
    {
        EditorPrefs.SetString(FilePath, _filePath);
    }

    void OnGUI()
    {
        EditorGUILayout.BeginHorizontal();

        EditorGUIUtility.labelWidth = 250f;

        // This button instantiates a waypoint creator object in the scene hierarchy
        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/GUIContent-ctor.html
        if (GUILayout.Button(new GUIContent("Load Waypoint Creator", 
            "Adds a new instance of the waypoint creator object to your scene."), GUILayout.Height(25)))
        {
            WaypointCreator[] creators = FindObjectsByType<WaypointCreator>(FindObjectsSortMode.None);
            
            // https://docs.unity3d.com/ScriptReference/Resources.Load.html
            var waypointCreator = Instantiate(Resources.Load<GameObject>("Prefabs/WaypointCreator"));

            Debug.Log("New Wayoint Creator instantiated.");

            GridProfile newGridProfile = CreateInstance<GridProfile>();
            string objectPath = AssetDatabase.GenerateUniqueAssetPath($"{TrimToMarker(_filePath, "Assets")}/NewGridProfile.asset");

            AssetDatabase.CreateAsset(newGridProfile, objectPath);
            
            PrintAssetCreatedFeedback(newGridProfile.name, objectPath);

            waypointCreator.GetComponent<WaypointCreator>().GridProfile = newGridProfile;

            if(creators.Length == 0)
            {       
                waypointCreator.name = "WaypointCreator";
            }
            else
            {
               waypointCreator.name = $"WaypointCreator({creators.Length})"; 
            }

            waypointCreator.GetComponent<WaypointCreator>().Initialize();

            // https://docs.unity3d.com/ScriptReference/PrefabUtility.InstantiatePrefab.html
            Selection.activeObject = waypointCreator;
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();

        // This button creates a new layer variables object
        if (GUILayout.Button(new GUIContent("Load new Agent Profile", 
            "Adds a new agent profile object."), GUILayout.Height(25)))
        {
            AgentProfile newAgentProfile = CreateInstance<AgentProfile>();
            string objectPath = AssetDatabase.GenerateUniqueAssetPath($"{TrimToMarker(_filePath, "Assets")}/NewAgentProfile.asset");
            newAgentProfile.Speed = 3f;
            newAgentProfile.Radius = 1f;
            newAgentProfile.StoppingDistance = 0.1f;
            AssetDatabase.CreateAsset(newAgentProfile, objectPath);

            PrintAssetCreatedFeedback(newAgentProfile.name, objectPath);

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = newAgentProfile;
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button(new GUIContent("Load new Waypoint Settings", 
            "Adds a new waypoints settings object."), GUILayout.Height(25)))
        {
            WaypointSettings newWaypointsSettings = CreateInstance<WaypointSettings>();
            string objectPath = AssetDatabase.GenerateUniqueAssetPath($"{TrimToMarker(_filePath, "Assets")}/NewWaypointsSettings.asset");

            AssetDatabase.CreateAsset(newWaypointsSettings, objectPath);

            PrintAssetCreatedFeedback(newWaypointsSettings.name, objectPath);

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = newWaypointsSettings;
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();

        GUIContent scriptableObjectsPath = new GUIContent("File Path", "Select the path you want to store your variables.");
        EditorGUIUtility.labelWidth = 120f;
        EditorGUILayout.TextField(scriptableObjectsPath, _filePath, GUILayout.MinWidth(120), GUILayout.MaxWidth(500));
        if (GUILayout.Button("Search for path", GUILayout.Height(25)))
        {
            _filePath = EditorUtility.OpenFolderPanel("Select the path you want to store your variables in", _filePath, Application.dataPath);
        }

        EditorGUILayout.EndHorizontal();
    }

    // Trimmt den Pfad
    private string TrimToMarker(string inputString, string marker)
    {
        int index = inputString.IndexOf(marker);

        if (index >= 0)
        {
            return inputString.Substring(index);
        }

        return inputString;
    }

    private void PrintAssetCreatedFeedback(string assetName, string path)
    {
        Debug.Log($"{assetName} created at {path}.");
    }
}
