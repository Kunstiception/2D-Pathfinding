using UnityEngine;

[CreateAssetMenu(fileName = "WaypointSettings", menuName = "Scriptable Objects/WaypointSettings")]
public class WaypointSettings : ScriptableObject
{
    [SerializeField] public float LowDensitySize;
    [SerializeField] public float MediumDensitySize;
    [SerializeField] public float HighDensitySize;
}
