using UnityEngine;

// https://docs.unity3d.com/6000.2/Documentation/ScriptReference/ExecuteInEditMode.html
// This script can automatically set variables in the player mover
[ExecuteInEditMode]
public class PlayerMoverSetter : MonoBehaviour
{
    void Awake()
    {
        PlayerMover playerMover = GetComponentInChildren<PlayerMover>();

        if(TryGetComponent(out LineRenderer renderer))
        {
            playerMover.LineRenderer = renderer;
        }
    }
}
