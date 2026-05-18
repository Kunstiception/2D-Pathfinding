using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AStarAlgorithm
{
    public Waypoint StartingWaypoint;
    public Waypoint TargetWaypoint;
    public Waypoint CurrentWaypoint;
    public List<Vector2> Path = new List<Vector2>();
    public List<Waypoint> OpenList = new List<Waypoint>();
    public List<Waypoint> ClosedList = new List<Waypoint>();
    public LineRenderer LineRenderer;

    public static event Action OnAlgorithmCleared;

    // Runs the a*-algorithm and then draws the returnd path
    // Gives an error if starting or target waypints are not correctly set or no path can be found 
    // (e.g. waypoints are completely divided by an obstacle)
    public List<Vector2> RundAndDrawPath(Waypoint startingWaypoint, Waypoint targetWaypoint, bool showPath)
    {
        StartingWaypoint = startingWaypoint;
        TargetWaypoint = targetWaypoint;

        if(StartingWaypoint == null || TargetWaypoint == null)
        {
            Debug.LogError("Some variables are missing!");
            return null;
        }

        if(RunAlgorithm() )
        {
            TracePath(showPath);
        }
        else
        {
            Debug.LogError("No path found!");
        }

        if(Path.Count > 0)
        {
            //_playerMover.AcceptPath(Path);

            return Path;             
        }

        return null;
    }

    // This method contains the a*-algorithm
    // https://medium.com/@hanxuyang0826/mastering-pathfinding-with-a-star-a-practical-guide-and-c-implementation-f76f1643d8c3
    // https://www.gatevidyalay.com/tag/a-algorithm-example-pdf/
    private bool RunAlgorithm()
    {
        // Adds the starting waypoint to the open list and calculates its g, h and f costs
        OpenList.Add(StartingWaypoint);
        StartingWaypoint.GCost = 0;
        StartingWaypoint.CalculateH(TargetWaypoint);
        StartingWaypoint.CalculateF();

        // Only run the algorithm if there any waypoints in the open list
        // Otherwise no path can be found
        while (OpenList.Count > 0)
        {   
            // Orders the waypoints in the open list firstly by their f-cost (combined g and h) and then by their h-cost
            // So if there are waypoints with the exact same f-cost it will choose the on with the lowest h-cost
            // The lowest h-cost means this waypoint it the closest to the target waypoint
            // https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.orderby?view=net-10.0
            CurrentWaypoint = OpenList.OrderBy(waypoint => waypoint.FCost).ThenBy(waypoint => waypoint.HCost).First();

            // If the target is reached, return true
            if(CurrentWaypoint == TargetWaypoint)
            {
                return true;
            }

            // Remove the chosen waypoint from the open list and put it on the closed list
            // This marks the waypoint as fully explored, so we can skip it later on
            OpenList.Remove(CurrentWaypoint);
            ClosedList.Add(CurrentWaypoint);

            // Looks at all adjacent waypoints of the current waypoint
            // This can be up to 8 waypoints
            foreach(Waypoint waypoint in CurrentWaypoint.AdjacentWaypoints)
            {
                // If the waypoint has been fully explored before, we can skip it
                if(ClosedList.Contains(waypoint))
                {
                    continue;
                }

                // Marks the waypoints as explored visually in the editor
                // This simply means they have been looked at, not that they have been fully explored
                waypoint.MarkExplored();

                // This value is a combination of the current g-cost (the cost from the starting waypoint to the current one)
                // and the cost of getting from the current waypoint to the adjacent waypoint we are looking at in the foreach-loop
                // "Cost" here describes the diagonal distance between two waypoints
                float tentativeG = CurrentWaypoint.GCost + waypoint.ReturnDistance(CurrentWaypoint, waypoint);

                // If this adjacent waypoint is not in the open list:
                // Do all the necessary calculations for it and add to the open list
                // Also set the current waypoint to be this adjacent waypoint's parent
                // We need this information later to trace the path the player should be taking
                if(!OpenList.Contains(waypoint))
                {
                    waypoint.GCost = tentativeG;
                    waypoint.CalculateH(TargetWaypoint);
                    waypoint.CalculateF();

                    OpenList.Add(waypoint);  
                    waypoint.Parent = CurrentWaypoint;

                    continue;
                }
                
                // If this adjacent waypoint IS ALREADY in the open list:
                // Compare its previously calculated the g-cost with the tentative g-cost we calculated for this waypoint
                // Should this tentative g-cost be smaller than the previously calculated cost we know
                // that we have found a better (shorter) path
                // So we set the adjacent waypoint's parent to the current waypoint
                if(tentativeG < waypoint.GCost)
                {
                    waypoint.GCost = tentativeG;
                    waypoint.CalculateF();

                    waypoint.Parent = CurrentWaypoint;
                }
            }
        }

        return false;
    }

    // Traces the path by going from the target waypoint to the starting waypoint
    // These are connected via the set parents
    // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/LineRenderer.html
    private void TracePath(bool showPath)
    {
        Waypoint currentParent = TargetWaypoint;

        while(currentParent != null)
        {
            Path.Add(currentParent.transform.position);

            currentParent = currentParent.Parent;
        }
        
        // Since we started from the target waypoint we need to reverse the list so we can start at the first waypoint
        // https://learn.microsoft.com/de-de/dotnet/api/system.collections.generic.list-1.reverse?view=net-8.0
        Path.Reverse();

        if(showPath)
        {
            LineRenderer.positionCount = Path.Count;

            for(int i = 0; i < Path.Count; i++)
            {
                LineRenderer.SetPosition(i, Path[i]);
            }         
        }
    }

    // Resets the algorithm and it's components if this wasn't the first click
    public void ResetAlgorithm()
    {
        OpenList.Clear();
        ClosedList.Clear();
        Path.Clear();
        LineRenderer.positionCount = 0;

        OnAlgorithmCleared?.Invoke();
    }
}
