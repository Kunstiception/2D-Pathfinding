using UnityEngine;

[CreateAssetMenu(fileName = "AgentProfile", menuName = "Scriptable Objects/AgentProfile")]
public class AgentProfile : ScriptableObject
{
    [Tooltip("Choose between no pathsmoothing, standard using linecast or precise using boxcast.")]
    public PathSmoothing PathSmoothing;
    [Tooltip("Either pathsmoothing is never applied, before pathfinding, during walking or both.")]
    public PathSmoothingFrequency PathSmoothingFrequency;
    [Tooltip("Defines how strongly the player should accelerate und decelerate.")]
    public SpeedVariation SpeedVariation;
    [Tooltip("Defines the radius of the player character that can be used to set waypoints in the waypoint creator.")]
    [SerializeField] public float Radius;
    [Tooltip("Defines how fast the player character can move.")]
    [SerializeField] public float Speed;
    [Tooltip("How close the player character needs to get to its destination. This should be a very small number (e.g. 0.1) to not lead to unnatural movement.")]
    [SerializeField] public float StoppingDistance;
}
