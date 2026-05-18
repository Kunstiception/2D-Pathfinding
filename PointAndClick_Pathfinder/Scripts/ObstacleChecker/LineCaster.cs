using UnityEngine;

// This script checks for obstacles in the player's way using linecast
public class LineCaster: IObstacleChecker
{
    public RaycastHit2D[] CheckForObstacles(Vector2 playerPosition, Vector2 targetPosition)
    {
        // https://docs.unity3d.com/ScriptReference/Physics.Linecast.html
        return Physics2D.LinecastAll(playerPosition, targetPosition);
    }
}
