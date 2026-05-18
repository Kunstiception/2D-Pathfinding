using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    public List<Collider2D> Obstacles = new List<Collider2D>();
    [Tooltip("The corresponding agent profile for this player mover.")]
    [SerializeField] public AgentProfile AgentProfile;
    [Tooltip("The transform that is actually being moved.")]
    [SerializeField] public Transform TransformToMove;
    [Tooltip("The transform from where the script checks its current position.")]
    [SerializeField] public Transform TransformToCheck;
    [Tooltip("This Line Renderer draws the path the agent will take.")]
    [SerializeField] public LineRenderer LineRenderer;
    [Tooltip("The waypont creator of the grid that the players walks on.")]
    [SerializeField] public WaypointCreator WaypointCreator;
    [Tooltip("Deactivates movement by the player mover itself (in case you want another script to trigger movement).")]
    [SerializeField] private bool _deactivateMover;
    [Tooltip("Specifies if the transform is moved with some kind of offset.")]
    [SerializeField] private bool _hasOffset;
    [Tooltip("Shows the path the player mover will take.")]
    [SerializeField] private bool _showPath;
    private Coroutine _movementCoroutine;
    private IObstacleChecker _obstacleChecker;
    private AStarAlgorithm _aStar;
    private bool _checkBeforePathfinding;
    private bool _checkDuringWalking;
    private bool _varySpeed;
    private float _pathLength;
    private float _currentWalkingDistance;
    private float _startingDistance;
    private float _endingDistance;
    private string _targetWaypointID;
    private Waypoint _targetWaypoint;
    private Waypoint _startingWaypoint;

    public static event Action<List<Vector2>> OnWalkingStarted;
    public static event Action OnWalkingEnded;

    private void Awake()
    {
        SetObstacleChecker(AgentProfile.PathSmoothing);
        SetPathSmootingType(AgentProfile.PathSmoothingFrequency);
        SetSpeedVariation(AgentProfile.SpeedVariation);

        _aStar = new AStarAlgorithm();
        _aStar.LineRenderer = LineRenderer;        
    }

    private void OnEnable()
    {
        WaypointCreator.OnGridRebuild += ResetPath;
    }

    private void OnDisable()
    {
        WaypointCreator.OnGridRebuild -= ResetPath;
    }

    // Sets the selected obstacle checker option
    private void SetObstacleChecker(PathSmoothing pathSmoothing)
    {
        switch(pathSmoothing)
        {
            case PathSmoothing.Off:
                _obstacleChecker = null;
                break;

            case PathSmoothing.Standard:
                _obstacleChecker = new LineCaster();
                break;

            case PathSmoothing.Precise:
                _obstacleChecker = new BoxCaster();
                break;
        }
    }

    // Sets the selected path smoothing option
    private void SetPathSmootingType(PathSmoothingFrequency pathSmoothingType)
    {
        switch(pathSmoothingType)
        {
            case PathSmoothingFrequency.Off:
                _checkBeforePathfinding = false;
                _checkDuringWalking = false;
                break;

            case PathSmoothingFrequency.BeforePathfinding:
                _checkBeforePathfinding = true;
                _checkDuringWalking = false;
                break;

            case PathSmoothingFrequency.DuringWalking:
                _checkBeforePathfinding = false;
                _checkDuringWalking = true;
                break;

            case PathSmoothingFrequency.Both:
                _checkBeforePathfinding = true;
                _checkDuringWalking = true;
                break;
        }
    }

    // Sets the selected speed variation option
    private void SetSpeedVariation(SpeedVariation speedVariation)
    {
        switch(speedVariation)
        {
            case SpeedVariation.Off:
                _startingDistance = 0;
                _varySpeed = false;
                break;

            case SpeedVariation.Light:
                _startingDistance = 0.25f;
                _varySpeed = true;
                break;

            case SpeedVariation.Strong:
                _startingDistance = 1f;
                _varySpeed = true;
                break;
        }
    }

    private void Update()
    {   
        // Checks if the player clicks the left mouse button
        if(Input.GetMouseButtonDown(0))
        {
            CheckForTarget();
        }

        // Uncommenting the following code enables you to test grid rebuild by pressing R
        // if(Input.GetKeyDown(KeyCode.R))
        // {
        //     _waypointCreator.RebuildGrid();
        // }
    }

    // Checks if this is a valid input to start the algorithm
    // Sets the starting waypoint by retrieving the currently occupied waypoint
    public void CheckForTarget()
    {
        Waypoint startingWaypoint;
        Waypoint targetWaypoint;

        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/LayerMask.html
        LayerMask layerMask = LayerMask.GetMask("Waypoint");
        RaycastHit2D[] hits;

        hits = Physics2D.RaycastAll(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero, layerMask);

        foreach(RaycastHit2D hit in hits)
        {
            if(hit.collider.CompareTag("Waypoint"))
            {
                startingWaypoint = ReturnCurrentWaypoint();

                if(startingWaypoint == null)
                {
                    return;
                }

                Waypoint potentialTarget = hit.collider.GetComponent<Waypoint>();

                if(potentialTarget == startingWaypoint)
                {
                    return;
                }

                if(potentialTarget.IsBlocked && potentialTarget.AlternativeWaypoint)
                {
                    targetWaypoint = potentialTarget.AlternativeWaypoint;
                }
                else
                {
                    targetWaypoint = potentialTarget;            
                }

                SetMovement(startingWaypoint, targetWaypoint, false);

                _startingWaypoint = startingWaypoint;
                _targetWaypoint = targetWaypoint;
                _targetWaypointID = _targetWaypoint.ID;

                return;
            }
        }
    }

    // Sets up movmement and starts the pathfinding algorithm
    private void SetMovement(Waypoint startingWaypoint, Waypoint targetWaypoint, bool isRebuild)
    {
        List<Vector2> path;

        // Resets the two lists and calls reset on all waypoints if this is not the first search
        _aStar.ResetAlgorithm();

        if(_checkBeforePathfinding && _obstacleChecker != null)
        {       
            if(CheckHits(_obstacleChecker.CheckForObstacles(this.transform.position, targetWaypoint.transform.position)))
            {
                path = _aStar.RundAndDrawPath(startingWaypoint, targetWaypoint, _showPath);  
            }
            else
            {
                path = new List<Vector2>{transform.position, targetWaypoint.transform.position};
            }
        }
        else
        {
            path = _aStar.RundAndDrawPath(startingWaypoint, targetWaypoint, _showPath);
        }

        CalculatePathLength(path);

        _currentWalkingDistance = 0;

        if(path == null || path.Count == 0)
        {
            return;
        }

        if(_movementCoroutine != null)
        {
            StopCoroutine(_movementCoroutine);
        }

        OnWalkingStarted?.Invoke(path);

        if(!_deactivateMover)
        {
            _movementCoroutine = StartCoroutine(MovePlayer(path, new Vector2(0, 0), isRebuild));      
        }
    }

    // Returns the waypoint that the player is currently occupying
    public Waypoint ReturnCurrentWaypoint()
    {
        Collider2D[] hits;
        Waypoint startingWaypoint = null;

        // https://docs.unity3d.com/2017.3/Documentation/ScriptReference/Physics2D.OverlapPoint.html
        hits = Physics2D.OverlapPointAll(TransformToCheck.position);

        if(hits.Length == 0)
        {
            return null;
        }

        foreach(Collider2D hit in hits)
        {
            if(hit.TryGetComponent(out Waypoint waypoint))
            {
                startingWaypoint = waypoint;

                break;
            }        
        }

        if(startingWaypoint.IsBlocked)
        {
            startingWaypoint = startingWaypoint.AlternativeWaypoint;
        }

        if(startingWaypoint)
        {
            return startingWaypoint;
        }

        return null;
    }

    // Calculates the length of the path by adding the distance between all points in the list
    // Does not account for path smoothing later on
    private void CalculatePathLength(List<Vector2> path)
    {
        if(path.Count == 0)
        {
            return;
        }
        
        _pathLength = 0;

        for(int i = 0; i < path.Count; i++)
        {
            if(i >= path.Count - 1)
            {
                break;
            }

            _pathLength += Vector2.Distance(path[i], path[i + 1]);
        }

        _endingDistance = _pathLength - _startingDistance;
    }

    //Moves the player along the path
    public IEnumerator MovePlayer(List<Vector2> path, Vector2 offset, bool isRebuild)
    {
        if(!_hasOffset)
        {
            offset = new Vector2(0, 0);
        }

        for(int i = 1; i < path.Count; i++)
        {
            if(_checkDuringWalking && _obstacleChecker != null)
            {
                if(!CheckHits(_obstacleChecker.CheckForObstacles(path[i], path[path.Count - 1])))
                {
                    yield return MoveToDestination(path[path.Count - 1], offset, true, isRebuild);

                    OnWalkingEnded?.Invoke();

                    _currentWalkingDistance = 0;

                    yield break;
                }              
            }

            yield return MoveToDestination(path[i], offset, false, isRebuild);
        }

        OnWalkingEnded?.Invoke();

        _currentWalkingDistance = 0;
    }

    // Moves the player from one point on the path to the next
    private IEnumerator MoveToDestination(Vector2 targetPosition, Vector2 offset, bool isSmoothed, bool isRebuild)
    {
        Vector2 currentPosition;

        Vector2 adjustedTargetPosition = targetPosition + offset;

        while(Vector2.Distance(TransformToMove.position, adjustedTargetPosition) > AgentProfile.StoppingDistance)
        {
            float distanceIncrement;

            if(isSmoothed)
            {
                distanceIncrement = ReturnDistanceIncrement(isRebuild,isSmoothed, Vector2.Distance(TransformToMove.position, adjustedTargetPosition));
            }
            else
            {
                distanceIncrement = ReturnDistanceIncrement(isRebuild);    
            }

            _currentWalkingDistance += distanceIncrement;

            currentPosition = Vector2.MoveTowards(TransformToMove.position, adjustedTargetPosition, distanceIncrement);
            transform.position = currentPosition;

            yield return null;
        }
    }

    // Calculates the distance the player should travel this frame
    private float ReturnDistanceIncrement(bool isRebuild = false, bool isSmoothed = false, float distanceToTarget = 0f)
    {
        if(!_varySpeed)
        {
            return AgentProfile.Speed * Time.deltaTime;
        }

        if(isSmoothed && distanceToTarget < _startingDistance)
        {        
            return (AgentProfile.Speed * (distanceToTarget / _startingDistance)) * Time.deltaTime;
        }

        float speed = AgentProfile.Speed;

        if(_currentWalkingDistance <= 0)
        {
            return speed/3 * Time.deltaTime;
        }

        if(_currentWalkingDistance < _startingDistance)
        {
            if(isRebuild)
            {
                return AgentProfile.Speed * Time.deltaTime;
            }

            speed = speed/3 + (AgentProfile.Speed * (_currentWalkingDistance/_startingDistance));

            if(speed > AgentProfile.Speed)
            {
                speed = AgentProfile.Speed;
            }
        }

        if(_currentWalkingDistance > _endingDistance)
        {
            speed = AgentProfile.Speed * ((_pathLength - _currentWalkingDistance)/ _startingDistance);
        }

        return speed * Time.deltaTime;
    }

    // Checks the list if an obstacle was hit
    private bool CheckHits(RaycastHit2D[] hits)
    {
        foreach(RaycastHit2D hit in hits)
        {
            if(Obstacles.Contains(hit.collider))
            {
                return true;
            }
        }

        return false;
    }

    // Returns the starting position
    // Returns the current position if the player is not currently moving
    public Vector3 GetStartingPosition()
    {
        if(_movementCoroutine != null)
        {
            return _startingWaypoint.transform.position;
        }

        return transform.position;
    }

    // Returns the current target position
    // Returns the current position if the player is not currently moving
    public Vector3 GetTargetPosition()
    {
        if(_movementCoroutine != null)
        {
            return _targetWaypoint.transform.position;
        }

        return transform.position;
    }

    // Returns if the player is currently moving
    public bool GetIsMoving()
    {
        if(_movementCoroutine != null)
        {
            return true;
        }

        return false;
    }

    // Resets the path (possibly after the grid has been rebuilt)
    public void ResetPath()
    {
        if(_movementCoroutine == null)
        {
            return;
        }

        StopCoroutine(_movementCoroutine);

        _movementCoroutine = null;

        if(_targetWaypoint == null)
        {
            _targetWaypoint = WaypointCreator.GetWaypointStorage().ReturnWaypoint(_targetWaypointID);
        }

        Waypoint startingWaypoint = ReturnCurrentWaypoint();

        if(_targetWaypoint == startingWaypoint)
        {
            return;
        }

        if(_targetWaypoint.IsBlocked && _targetWaypoint.AlternativeWaypoint)
        {
            _targetWaypoint = _targetWaypoint.AlternativeWaypoint;
        }

        SetMovement(startingWaypoint, _targetWaypoint, true);
    }
}
