using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointCreator : MonoBehaviour
{
    public GridDensity GridDensity;
    public OverlapTolerance OverlapTolerance;
    public GridProfile GridProfile;

    [SerializeField] public PlayerMover PlayerMover;
    [SerializeField] public WaypointSettings WaypointsSettings;
    [SerializeField] private BoxCollider2D _collider;
    [SerializeField] private bool _isRadius;
    private List<Collider2D> _obstacles = new List<Collider2D>();
    private GameObject _waypointPrefab;
    private int _numberOfColumns;
    private int _numberOfRows;
    private float _waypointscale;
    private float _tolerance;
    private Vector2 _topLeftCorner;
    private Vector2 _previousWaypointPosition;
    private GameObject _waypointStorageObject;
    private WaypointStorage _waypointStorage;
    private bool _areSpritesVisible;

    public event Action OnGridRebuild;

    void Awake()
    {
        _waypointStorage = GetComponentInChildren<WaypointStorage>();

        GetObstacles();

        PlayerMover.Obstacles = _obstacles;

        _areSpritesVisible = false;
    }

    // Adds a box collider to the object
    public void Initialize()
    {
        _collider = gameObject.AddComponent<BoxCollider2D>();
        _collider.size = new Vector2(5, 5);
    }

    // If there is no waypoint storage object under this waypoint creator, a new one will be created
    public void SpawnWaypoints(int density, int tolerance)
    {
        if(transform.childCount > 0)
        {
            _waypointStorageObject = GetWaypointStorage().gameObject;
            
            if(_waypointStorageObject)
            {
                ResetWaypoints(_waypointStorageObject);
            }      
        }

        GridProfile.Density = density;
        GridProfile.Tolerance = tolerance;

        StartCoroutine(SpawnWaypointsCoroutine(GridProfile.Density, GridProfile.Tolerance));
        
        _areSpritesVisible = true;
    }

    // Checks if all necessary variables are set
    private void CheckVariables()
    {
        if(!PlayerMover)
        {
            throw new NullReferenceException("There is no Player Mover attached to this Waypoint Creator!");
        }

        if(!WaypointsSettings)
        {
            throw new NullReferenceException("There is no Waypoints Settings object attached to this Waypoint Creator!");
        }
    }

    // Use this method to rebuild the grid during runtime in case something dynamically changed in the scene
    // (Maybe an object moved or appeared during a cutscene?)
    public void RebuildGrid()
    {
        if(_waypointStorageObject == null)
        {
            _waypointStorageObject = GetWaypointStorage().gameObject;
        }

        _collider.enabled = false;

        GetObstacles();

        foreach(Waypoint waypoint in _waypointStorage.Storage.Values)
        {
            waypoint.RebuildWaypoint(_obstacles, _isRadius, _areSpritesVisible, PlayerMover.AgentProfile.Radius,
            _waypointscale, _tolerance);
        }

        // All blocked waypoints look for their closes unblocked waypoint and save it
        // Length is taken from the collider's height and width to have some reference of how long the raycast needs to be
        foreach(Waypoint waypoint in _waypointStorage.Storage.Values)
        {
            if(!waypoint || !waypoint.IsBlocked)
            {
                continue;
            }

            waypoint.SearchForClosestWaypoint(_collider.size.x + _collider.size.y);
        }

        // All unblocked waypoints search for their adjacent waypoints and save them
        foreach(Waypoint waypoint in _waypointStorage.Storage.Values)
        {
            if(!waypoint || waypoint.IsBlocked)
            {
                continue;
            }

            waypoint.SearchForNeighbors();
        }

        // All blocked waypoints reenable their colliders (which needed to be disabled for searching for unblocked neighbors earlier)
        foreach(Waypoint waypoint in _waypointStorage.Storage.Values)
        {
            if(!waypoint || !waypoint.IsBlocked)
            {
                continue;
            }
            
            waypoint.ReenableCollider();
        }

        _collider.enabled = true;

        PlayerMover.Obstacles = _obstacles;

        OnGridRebuild?.Invoke();
    }

    // Verteilt die Wegpunkte im Collider
    // Creates a new waypoint storage object and loads the waypoint prefab from the resources folder
    private void LoadResources()
    {
        _waypointPrefab = Resources.Load<GameObject>("Prefabs/Waypoint");

        // https://docs.unity3d.com/ScriptReference/GameObject-ctor.html
        _waypointStorageObject = new GameObject("WaypointStorage");
        _waypointStorageObject.transform.parent = this.transform;
        _waypointStorageObject.AddComponent<WaypointStorage>(); 
        _waypointStorage = _waypointStorageObject.GetComponent<WaypointStorage>();      
    }

    // This method spawns the waypoints on the surface of the collider
    private IEnumerator SpawnWaypointsCoroutine(int density, int tolerance)
    {
        CheckVariables();

        LoadResources();

        SetOverlapTolerance(tolerance);

        SetWaypointSideLength(density);

        SetColumnsAndRows();

        _topLeftCorner = GetTopLeftCorner();

        _collider.enabled = false;

        GetObstacles();

        SpawnWayPoints();

        // Waits a frame until all waypoints are set
        yield return null;

        // All blocked waypoints look for their closes unblocked waypoint and save it
        // Length is taken from the collider's height and width to have some reference of how long the raycast needs to be
        foreach(Waypoint waypoint in _waypointStorage.Storage.Values)
        {
            if(!waypoint || !waypoint.IsBlocked)
            {
                continue;
            }

            waypoint.SearchForClosestWaypoint(_collider.size.x + _collider.size.y);
        }

        yield return null;

        // All unblocked waypoints search for their adjacent waypoints and save them
        foreach(Waypoint waypoint in _waypointStorage.Storage.Values)
        {
            if(!waypoint || waypoint.IsBlocked)
            {
                continue;
            }

            waypoint.SearchForNeighbors();
        }

        // All blocked waypoints reenable their colliders (which needed to be disabled for searching for unblocked neighbors earlier)
        foreach(Waypoint waypoint in _waypointStorage.Storage.Values)
        {
            if(!waypoint || !waypoint.IsBlocked)
            {
                continue;
            }
            
            waypoint.ReenableCollider();
        }

        _collider.enabled = true;
    }

    // Sets the size of the waypoints
    // Higher density means smaller size
    private void SetWaypointSideLength(int density)
    {
        switch(density)
        {
            case 0:
                _waypointscale = WaypointsSettings.LowDensitySize;
                break;

            case 1:
                _waypointscale = WaypointsSettings.MediumDensitySize;
                break;

            case 2:
                _waypointscale = WaypointsSettings.HighDensitySize;

                break;
        }
    }

    // Higher tolerance means that waypoints can be set closer to an obstacle and even overlap it
    // No tolerance means that absolutely no overlap is allowed, resulting in more blocked waypoints but a more accurate grid
    private void SetOverlapTolerance(int tolerance)
    {
        switch(tolerance)
        {
            case 0:
                _tolerance = 1.5f;
                break;

            case 1:
                _tolerance = 2;
                break;

            case 2:
                _tolerance = 3;

                break;
        }
    }

    // Calculates how many rows and columns of waypoints there must be to fill the collider as much as possible
    private void SetColumnsAndRows()
    {
        float columns = _collider.size.x / _waypointscale;
        float rows = _collider.size.y / _waypointscale;

        _numberOfColumns = (int)columns;
        _numberOfRows = (int)rows;
    }

    // Returns the top left corner of the collider by checking its bounds
    // The spawning of waypoints will begin here, so the waypoint with the coordinates 0/0 will sit here
    private Vector2 GetTopLeftCorner()
    { 
        var colliderBounds = _collider.bounds;
        
        // https://discussions.unity.com/t/how-to-get-top-right-bottom-right-corner-of-boxcollider2d/737615
        return new Vector2(colliderBounds.center.x - colliderBounds.extents.x, colliderBounds.center.y + colliderBounds.extents.y);
    }
    
    // Gets all obstacles in the scene
    private void GetObstacles()
    {
        ObstacleComponent[] obstacles = FindObjectsByType<ObstacleComponent>(FindObjectsSortMode.None);

        _obstacles.Clear();

        foreach(ObstacleComponent obstacle in obstacles)
        {
            _obstacles.AddRange(obstacle.ReturnColliders());
        }   
    }

    // Sets the first waypoint into the top left corner and all other waypoints depending on the waypoint set before them
    // https://www.youtube.com/watch?v=kkAjpQAM-jE
    private void SpawnWayPoints()
    {
        int waypointCount = 0;

        for(int i = 0; i < _numberOfRows; i++)
        {
            for(int j = 0; j < _numberOfColumns; j++)
            {
                if(i == 0 && j == 0)
                {
                    SetInitialWaypoint(j, i);

                    continue;
                }

                waypointCount++;

                SetFollowingWaypoint(j, i, waypointCount);
            }
        }
    }

    // Sets the first waypoint into the top left corner
    private void SetInitialWaypoint(int xCoordinate, int yCoordinate)
    {
        Vector2 spawnPosition = new Vector2(_topLeftCorner.x + _waypointscale/2, _topLeftCorner.y - _waypointscale/2);
        _previousWaypointPosition = spawnPosition;
        
        SpawnWaypoint(xCoordinate, yCoordinate, spawnPosition);
    }

    // Sets all other waypoints that are not the initial waypoint depending on the waypoints that got set before them
    private void SetFollowingWaypoint(int xCoordinate, int yCoordinate, int waypointCount)
    {
        Vector2 spawnPosition;

        if(waypointCount % _numberOfColumns == 0)
        {
            spawnPosition = new Vector2(_topLeftCorner.x + _waypointscale/2, _previousWaypointPosition.y - _waypointscale);
        }
        else
        {
            spawnPosition = new Vector2(_previousWaypointPosition.x + _waypointscale, _previousWaypointPosition.y);
        }

        _previousWaypointPosition = spawnPosition;
        
        SpawnWaypoint(xCoordinate, yCoordinate, spawnPosition);
    }

    // Instantiates the waypoint at the given coordinates, names the object and initializes the waypoint
    private void SpawnWaypoint(int xCoordinate, int yCoordinate, Vector2 spawnPosition)
    {
        var spawnedWaypoint = Instantiate(_waypointPrefab, _waypointStorageObject.transform);

        spawnedWaypoint.gameObject.name = $"{xCoordinate}/{yCoordinate}";
        spawnedWaypoint.transform.localScale = new Vector3(_waypointscale, _waypointscale, _waypointscale);
        spawnedWaypoint.transform.position = spawnPosition;

        _waypointStorage.StorageAll.Add(spawnedWaypoint);

        spawnedWaypoint.GetComponent<Waypoint>().Initialize(xCoordinate, yCoordinate, _obstacles, 
            _waypointscale, _tolerance, PlayerMover.AgentProfile.Radius, _isRadius, _waypointStorage);
    }

    // Deletes all waypoints and the waypoint storage
    public void ResetWaypoints(GameObject storage)
    {
        if(storage == null)
        {
            return;
        }
        
        DestroyImmediate(storage);
    }

    // Makes the waypoints' sprites visible or invisible
    public void ToggleWaypointSprites(WaypointStorage storage)
    {
        if(storage.Storage.Count == 0)
        {
            storage.SetStorage();
        }

        if(_areSpritesVisible)
        {
            foreach(Waypoint waypoint in storage.Storage.Values)
            {
                waypoint.DisableSprite();
            }

            _areSpritesVisible = false;
        }
        else
        {
            foreach(Waypoint waypoint in storage.Storage.Values)
            {
                waypoint.EnableSprite();
            }

            _areSpritesVisible = true;
        }
    }

    // Returns the waypoint storage
    public WaypointStorage GetWaypointStorage()
    {
        WaypointStorage storage = this.transform.GetChild(0).gameObject.GetComponent<WaypointStorage>();

        if(storage)
        {
            return storage;        
        }
        else
        {
            return null;
        }
    }
}
