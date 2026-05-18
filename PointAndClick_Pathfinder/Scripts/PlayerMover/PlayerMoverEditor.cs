using UnityEditor;
using UnityEngine;

// How the path should be smoothed
// Standard is a linecast
// Precise is a boxcast
public enum PathSmoothing
{
    Off,
    Standard,
    Precise
}

// When the script should check for path smoothing
public enum PathSmoothingFrequency
{
    Off,
    BeforePathfinding,
    DuringWalking,
    Both
}

public enum SpeedVariation
{
    Off,
    Light,
    Strong
}

// This is the custom editor of the waypoint ceator script
// https://www.youtube.com/watch?v=fyrOfHWTtqs
[CustomEditor(typeof(PlayerMover))]
public class PlayerMoverEditor : Editor
{

    //public List<Collider2D> Obstacles = new List<Collider2D>();
    public AgentProfile AgentProfile;
    [Tooltip("The transform that is actually being moved.")]
    public Transform TransformToMove;
    [Tooltip("The transform from where the script checks its current position.")]
    public Transform TransformToCheck;
    [Tooltip("This Line Renderer draws the path the agent will take.")]
    public LineRenderer LineRenderer;
    [Tooltip("Deactivates movement by the player mover itself (in case you want another script to trigger movement).")]
    private bool _deactivateMover;
    [Tooltip("Specifies if the transform is moved with some kind of offset.")]
    private bool _hasOffset;
    [Tooltip("Shows the path the player mover will take.")]
    private bool _showPath;
    [Tooltip("The waypont creator of the grid that the players walks on.")]
    private WaypointCreator _waypointCreator;
    private PlayerMover _playerMover;
    private SerializedProperty _agentProfileProp;
    private SerializedProperty _transformToMoveProp;
    private SerializedProperty _transformToCheckProp;
    private SerializedProperty _lineRendererProp;
    private SerializedProperty _deactivateMoverProp;
    private SerializedProperty _hasOffsetProp;
    private SerializedProperty _showPathProp;
    private SerializedProperty _waypointCreatorProp;

    // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/EditorGUILayout.PropertyField.html
    private void OnEnable()
    {
        _agentProfileProp = serializedObject.FindProperty("AgentProfile");
        _transformToMoveProp = serializedObject.FindProperty("TransformToMove");
        _transformToCheckProp = serializedObject.FindProperty("TransformToCheck");
        _lineRendererProp = serializedObject.FindProperty("LineRenderer");
        _waypointCreatorProp = serializedObject.FindProperty("WaypointCreator");
        _deactivateMoverProp = serializedObject.FindProperty("_deactivateMover");
        _hasOffsetProp= serializedObject.FindProperty("_hasOffset");
        _showPathProp = serializedObject.FindProperty("_showPath");
    }

    // This method stores all the ui components (mainly buttons)
    public override void OnInspectorGUI()
    {
        _playerMover = (PlayerMover)target;
        
        // https://docs.unity3d.com/ScriptReference/EditorGUILayout.EnumPopup.html
        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/GUIContent-ctor.html   
        // https://stackoverflow.com/questions/41453848/editorguilayout-enumpopup-resetting-value-in-custom-editor
        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/EditorGUILayout.PropertyField.html

        EditorGUILayout.PropertyField(_agentProfileProp, new GUIContent("Agent Profile", 
            "The corresponding agent profile for this player mover."), true);

        EditorGUILayout.PropertyField(_transformToMoveProp, new GUIContent("Transform To Move", 
            "The transform that is actually being moved."), true);   

        EditorGUILayout.PropertyField(_transformToCheckProp, new GUIContent("Transform To Check", 
            "The transform from where the script checks its current position."), true);

        EditorGUILayout.PropertyField(_lineRendererProp, new GUIContent("Line Renderer", 
            "This Line Renderer draws the path the agent will take."), true);

        EditorGUILayout.PropertyField(_deactivateMoverProp, new GUIContent("Deactivate Mover", 
            "Deactivates movement by the player mover itself (in case you want another script to trigger movement)."), true);

        EditorGUILayout.PropertyField(_hasOffsetProp, new GUIContent("Has Offset", 
            "Specifies if the transform is moved with some kind of offset."), true);

        EditorGUILayout.PropertyField(_showPathProp, new GUIContent("Show Path", 
            "Shows the path the player mover will take."), true);

        EditorGUILayout.PropertyField(_waypointCreatorProp, new GUIContent("Waypoint Creator", 
            "The waypont creator of the grid that the players walks on."), true);

        serializedObject.ApplyModifiedProperties();
    }
}
