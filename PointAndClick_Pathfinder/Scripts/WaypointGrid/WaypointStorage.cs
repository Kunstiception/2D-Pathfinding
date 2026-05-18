using System.Collections.Generic;
using UnityEngine;

// This class stores two dictionaries
// One for all the unblocked waypoints
// One for all blocked waypoints
public class WaypointStorage : MonoBehaviour
{
    public List<GameObject> StorageAll = new List<GameObject>();
    public Dictionary<string, Waypoint> Storage = new Dictionary<string, Waypoint>();

    private void Awake()
    {
        SetStorage();
    }

    // Returns the waypoint by providing its ID
    // Necessary after grid rebuild
    public Waypoint ReturnWaypoint(string id)
    {
        Waypoint waypoint = Storage[id];

        if(waypoint.IsBlocked)
        {
            return waypoint.AlternativeWaypoint;
        }

        return waypoint;
    }

    // Fills the storage-dictionary in case it is empty
    public void SetStorage()
    {
        foreach(GameObject waypointObject in StorageAll)
        {
            Waypoint waypoint = waypointObject.GetComponent<Waypoint>();
            Storage.Add(waypoint.ID, waypoint);
        }
    }
}
