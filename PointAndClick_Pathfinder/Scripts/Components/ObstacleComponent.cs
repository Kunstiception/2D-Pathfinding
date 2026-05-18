using System.Collections.Generic;
using UnityEngine;

public class ObstacleComponent : MonoBehaviour
{
    // Return all colliders (that are not set as triggers) on this object and its child objects
    public List<Collider2D> ReturnColliders()
    {
        Collider2D[] foundColliders = GetComponentsInChildren<Collider2D>();
        List<Collider2D> correctColliders = new List<Collider2D>();

        foreach(Collider2D collider in foundColliders)
        {
            if(!collider.isTrigger)
            {
                correctColliders.Add(collider);
            }
        }

        return correctColliders;
    }
}
