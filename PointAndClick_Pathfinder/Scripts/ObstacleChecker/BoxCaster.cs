using UnityEngine;

// This script checks for obstacles in the player's way using boxcast
public class BoxCaster : IObstacleChecker
{
    float distance;
    Vector2 direction;
    Vector2 size;
    float angle;

    public RaycastHit2D[] CheckForObstacles(Vector2 playerPosition, Vector2 targetPosition)
    {
        // https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Physics2D.BoxCast.html
        distance = Vector2.Distance(playerPosition, targetPosition);
        direction = targetPosition - playerPosition;
        size = new Vector2(0.5f, distance);
        angle = Vector2.Angle(playerPosition, targetPosition);

        return Physics2D.BoxCastAll(playerPosition, size, angle, direction, distance);
    }
}
