using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    public WaypointStorage WaypointStorage;
    public List<Waypoint> AdjacentWaypoints;
    public Waypoint Parent;
    public Waypoint AlternativeWaypoint;
    public float GCost;
    public float HCost;
    public float FCost;
    public string ID;
    public int XCoordinate;
    public int YCoordinate;
    public float SideLength;
    public bool IsBlocked = false;
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private BoxCollider2D _collider;
    private Sprite _sprite;

    void Awake()
    {
        DisableSprite();
    }

    private void OnEnable()
    {
        AStarAlgorithm.OnAlgorithmCleared += ResetWaypoint;
    }

    private void OnDisable()
    {
        AStarAlgorithm.OnAlgorithmCleared -= ResetWaypoint;
    }

    // Initializes this waypoint, depending on if the waypoint is located on an obstacle or not
    public void Initialize(int xCoordinate, int yCoordinate, List<Collider2D> obstacles, float sideLength, 
        float tolerance, float playerRadius, bool isRadius, WaypointStorage waypointStorage)
    {
        AStarAlgorithm.OnAlgorithmCleared += ResetWaypoint;

        WaypointStorage = waypointStorage;
        SideLength = sideLength;

        _sprite = _spriteRenderer.sprite; 

        SetCoordinates(xCoordinate, yCoordinate);

        CheckWaypointBlocked(obstacles, isRadius, false, playerRadius, sideLength, tolerance);
    }

    // Checks if the waypoint is blocked (set on an obstacle) or not and sets it as active or blocked
    public void CheckWaypointBlocked(List<Collider2D> obstacles, bool isRadius, bool isRebuild, float playerRadius, float sideLength, float tolerance)
    {
        _collider.enabled = false; 

        if(isRadius)
        {        
            if(!CheckForObstacles(obstacles, playerRadius))
            {
                SetWaypointActive(isRebuild);
            }
            else
            {
                SetWaypointBlocked(isRebuild);
            }
        }
        else
        {
            if(CheckForGround(obstacles, sideLength, tolerance))
            {
                SetWaypointActive(isRebuild);
            }
            else
            {
                SetWaypointBlocked(isRebuild);
            }     
        }

        if(!isRebuild)
        {
            WaypointStorage.Storage.Add(ID, this);     
        }
    }

    private void SetWaypointActive(bool isRebuild)
    {
        _collider.enabled = true;
        IsBlocked = false;

        if(!isRebuild)
        {           
            EnableSprite();
        }
    }

    private void SetWaypointBlocked(bool isRebuild)
    {
        IsBlocked = true;

        if(!isRebuild)
        {          
            DisableSprite();
        }
    }

    // Sets coordinates and adds waypoint to the dictionary of unblocked waypoints
    private void SetCoordinates(int xCoordinate, int yCoordinate)
    {
        XCoordinate = xCoordinate;
        YCoordinate = yCoordinate;

        ID = CreateID(XCoordinate, YCoordinate);
    }

    // Checks if the waypoint sits on a walkable area or if the area is blocked by an obstacle
    private bool CheckForGround(List<Collider2D> obstacles, float sideLength, float tolerance)
    {
        // https://docs.unity3d.com/2017.3/Documentation/ScriptReference/Physics2D.OverlapBox.html
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, new Vector2(sideLength / tolerance, sideLength / tolerance), 0);

        foreach(Collider2D hit in hits)
        {
            if(obstacles.Contains(hit))
            {
                return false;
            }
        }

        return true;
    }

    // Ckecks for obstacles based on the player radius
    private bool CheckForObstacles(List<Collider2D> obstacles, float playerRadius)
    {
        // https://docs.unity3d.com/2017.3/Documentation/ScriptReference/Physics2D.OverlapBox.html
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, new Vector2(playerRadius / 2, playerRadius / 2), 0);

        foreach(Collider2D hit in hits)
        {
            if(obstacles.Contains(hit))
            {
                return true;
            }
        }

        return false;
    }

    // Searches for adjacent waypoints
    public void SearchForNeighbors()
    {
        LookForUpperLeftNeighbor();
        LookForUpperNeighbor();
        LookForUpperRightNeighbor();
        LookForLeftNeighbor();
        LookForRightNeighbor();
        LookForBottomLeftNeighbor();
        LookForBottomNeighbor();
        LookForBottomRightNeighbor();
    }

    // Reenables the collider of a blocked waypoint after all searches are throught
    public void ReenableCollider()
    {
        _collider.enabled = true;
        return;
    }

    private void LookForUpperLeftNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate - 1, YCoordinate + 1));
    }

    private void LookForUpperNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate, YCoordinate + 1));
    }

    private void LookForUpperRightNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate + 1, YCoordinate + 1));
    }

    private void LookForLeftNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate - 1, YCoordinate));
    }

    private void LookForRightNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate + 1, YCoordinate));
    }

    private void LookForBottomLeftNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate - 1, YCoordinate - 1));
    }

    private void LookForBottomNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate, YCoordinate - 1));
    }

    private void LookForBottomRightNeighbor()
    {
        CheckForAdjacentWaypoint(CreateID(XCoordinate + 1, YCoordinate - 1));
    }

    // Checks if the adjacent waypoint can be found in the area of unblocked waypoints
    private void CheckForAdjacentWaypoint(string coordinate)
    {
        Waypoint waypoint;

        if(WaypointStorage.Storage.ContainsKey(coordinate))
        {
            waypoint = WaypointStorage.Storage[coordinate];

            if(!waypoint.IsBlocked)
            {
                AdjacentWaypoints.Add(waypoint);
            }
        }
    }

    // Calculates the diagonal distance between two waypoints for the a*-heuristic
    // https://www.geeksforgeeks.org/dsa/a-search-algorithm/
    public float ReturnDistance(Waypoint currentWaypoint, Waypoint targetWaypoint)
    {
        int distanceX = Mathf.Abs(currentWaypoint.XCoordinate - targetWaypoint.XCoordinate);
        int distanceY = Mathf.Abs(currentWaypoint.YCoordinate - targetWaypoint.YCoordinate);

        return SideLength * (distanceX + distanceY) + (Mathf.Sqrt(SideLength) - 2 * SideLength) * Mathf.Min(distanceX, distanceY);
    }

    // Calculates the h-value, meaning the distance between this waypoint and the target waypoint
    public void CalculateH(Waypoint targetWaypoint)
    {
        HCost = ReturnDistance(this, targetWaypoint);
    }

    // Adds g and h to get the f-values that is used to compare possible successor waypoints
    public void CalculateF()
    {
        FCost = GCost + HCost;
    }

    // Changes the sprite to indicate that this waypoint has been explored
    public void MarkExplored()
    {
        _spriteRenderer.color = Color.red;
    }

    // Resets the waypoint's color and parent for a new iteration of the algorithm
    // Not necessary for blocked waypoints since their color is never changed and their parent never set
    private void ResetWaypoint()
    {
        if(IsBlocked)
        {
            return;
        }

        Parent = null;

        _spriteRenderer.color = Color.white;
    }

    // Returns the ID of a waypoint as a string consisting of the x- and y-coordinate
    private string CreateID(int xCoordinate, int yCoordinate)
    {
        return $"{xCoordinate}/{yCoordinate}";
    }

    // If the waypoint is blocked, then look for the closest non-blocked waypoint
    // Give that one as an alternative target if this waypoint is clicked
    public void SearchForClosestWaypoint(float length)
    {
        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/LayerMask.html
        LayerMask layerMask = LayerMask.GetMask("Waypoint");

        RaycastHit2D[] hits = new RaycastHit2D[4];
        List<Waypoint> foundWaypoints = new List<Waypoint>();

        hits[0] = Physics2D.Raycast(this.transform.position, Vector2.left, 10f, layerMask);
        hits[1] = Physics2D.Raycast(this.transform.position, Vector2.up, 10f, layerMask);
        hits[2] = Physics2D.Raycast(this.transform.position, Vector2.right, 10f, layerMask);
        hits[3] = Physics2D.Raycast(this.transform.position, Vector2.down, 10f, layerMask);

        foreach(RaycastHit2D hit in hits)
        {
            if(!hit)
            {
                continue;
            }

            foundWaypoints.Add(hit.collider.GetComponent<Waypoint>());
        }

        if(foundWaypoints.Count > 0)
        {
            AlternativeWaypoint = foundWaypoints.OrderBy(hit => Vector2.Distance(this.transform.position, hit.transform.position)).First();        
        }
    }

    public void DisableSprite()
    {
        _spriteRenderer.enabled = false;
    }

    public void EnableSprite()
    {
        if(IsBlocked)
        {
            return;
        }

        _spriteRenderer.enabled = true;
    }

    // This method initializes the rebuild of this specific waypoint
    public void RebuildWaypoint(List<Collider2D> obstacles, bool isRadius, bool areSpritesVisible, float playerRadius, float sideLength, float tolerance)
    {
        AdjacentWaypoints.Clear();
        AlternativeWaypoint = null;

        CheckWaypointBlocked(obstacles, isRadius, true, playerRadius, sideLength, tolerance);

        if(areSpritesVisible)
        {
            EnableSprite();
        }
    }
}
