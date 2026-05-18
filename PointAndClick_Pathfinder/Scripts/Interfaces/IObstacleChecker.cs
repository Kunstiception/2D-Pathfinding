using UnityEngine;

// This interface connects both ways of checking for obstacles in the scene (BoxCaster and LineCaster)
public interface IObstacleChecker
{
    public RaycastHit2D[] CheckForObstacles(Vector2 playerPosition, Vector2 targetPosition);
}
