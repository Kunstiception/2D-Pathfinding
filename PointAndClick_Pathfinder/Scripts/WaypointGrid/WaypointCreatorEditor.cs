using UnityEngine;
using UnityEditor;

// The grid density dictates the size of each waypoint
public enum GridDensity
{
    Low,
    Medium,
    High
}

// Describes how close a waypoint can be to an obstacle
public enum OverlapTolerance
{
    Low,
    Medium,
    High
}

// This is the custom editor of the waypoint ceator script
// https://www.youtube.com/watch?v=fyrOfHWTtqs
[CustomEditor(typeof(WaypointCreator))]
public class WaypointCreatorEditor: Editor
{
    public GridDensity GridDensity;
    public OverlapTolerance OverlapTolerance;
    public PlayerMover PlayerMover;
    public WaypointSettings WaypointSettings;
    private WaypointCreator _waypointCreator;
    private SerializedProperty _gridProfileProp;
    private SerializedProperty _playerMoverProp;
    private SerializedProperty _waypointsSettingsProp;
    private SerializedProperty _isRadiusProp;
    private SerializedProperty _densityProp;

    // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/EditorGUILayout.PropertyField.html
    private void OnEnable()
    {
        _playerMoverProp = serializedObject.FindProperty("PlayerMover");
        _gridProfileProp = serializedObject.FindProperty("GridProfile");
        _waypointsSettingsProp = serializedObject.FindProperty("WaypointsSettings");
        _isRadiusProp = serializedObject.FindProperty("_isRadius");
        _densityProp = serializedObject.FindProperty("GridDensity");
    }

    // This method stores all the ui components (mainly buttons)
    public override void OnInspectorGUI()
    {
        _waypointCreator = (WaypointCreator)target;
        
        // https://docs.unity3d.com/ScriptReference/EditorGUILayout.EnumPopup.html
        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/GUIContent-ctor.html   
        // https://stackoverflow.com/questions/41453848/editorguilayout-enumpopup-resetting-value-in-custom-editor
        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/EditorGUILayout.PropertyField.html

        _waypointCreator.GridDensity = (GridDensity)EditorGUILayout.EnumPopup(new GUIContent("Density:", 
            "Desinity determines the size of each waypoint. A higher density spawns more waypoints creating a denser, more accurate grid.")
            , _waypointCreator.GridDensity);

        _waypointCreator.OverlapTolerance = (OverlapTolerance)EditorGUILayout.EnumPopup(new GUIContent("Overlap Tolerance:",
            "Describes how close a waypoint can be spawned next to an obstacle. A high tolerance can lead a waypoint's area sitting partially on top of an obstacle.")
            , _waypointCreator.OverlapTolerance);

        if(GUILayout.Button(new GUIContent("Spawn Waypoint Grid", 
            "Spawns waypoints to completely fill the collider. Size of waypoints depends on the selected density.")))
        {
            TriggerWaypointSpawn();
        }

        if(GUILayout.Button(new GUIContent("Reset Waypoints", 
            "Deletes all waypoints and their waypoint storage from the scene.")))
        {
            if(_waypointCreator.gameObject.transform.childCount == 0)
            {
                return;
            }

            WaypointStorage storage = _waypointCreator.GetWaypointStorage();

            if(storage == null)
            {
                Debug.LogError($"This waypoint creator ({_waypointCreator.gameObject.name}) has no waypoint storage attached! Maybe you haven't spawned a grid yet?");
            }
            else
            {
                _waypointCreator.ResetWaypoints(storage.gameObject);           
            }
        }

        if(GUILayout.Button(new GUIContent("Toggle Waypoint Visibility",
            "Changes the visibilty of the waypoints in the scene.")))
        {
            if(_waypointCreator.gameObject.transform.childCount == 0)
            {
                return;
            }

            WaypointStorage storage = _waypointCreator.GetWaypointStorage();

            if(storage == null)
            {
                Debug.LogError($"This waypoint creator ({_waypointCreator.gameObject.name}) has no waypoint storage attached! Maybe you haven't spawned a grid yet?");
            }
            else
            {
                _waypointCreator.ToggleWaypointSprites(storage);               
            }
        }

        EditorGUILayout.PropertyField(_playerMoverProp, new GUIContent("Player Mover", 
            "Drag the Player Mover of the transform you want to move in here."), true);

        EditorGUILayout.PropertyField(_gridProfileProp, new GUIContent("Grid Profile", 
            "Drag the Grid Profile you want to use in here."), true);

        EditorGUILayout.PropertyField(_waypointsSettingsProp, new GUIContent("Waypoints Settings", 
            "Drag the Waypoint Settings you want to use in here."), true);

        EditorGUILayout.PropertyField(_isRadiusProp, new GUIContent("Use Player Radius", 
            "Defines if the waypoints should be set using the player radius or using the selected overlap tolerance."), true);

        serializedObject.ApplyModifiedProperties();
    }

    // Makes the waypoint creator spawn the waypoints based on the desired density
    private void TriggerWaypointSpawn()
    {
        _waypointCreator.SpawnWaypoints((int)_waypointCreator.GridDensity, (int)_waypointCreator.OverlapTolerance);
    }
}
