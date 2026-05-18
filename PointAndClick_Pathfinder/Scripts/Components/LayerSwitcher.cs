using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class LayerSwitcher : MonoBehaviour
{
    [Tooltip("Insert the Game Profile scriptable object here.")]
    public GameProfile GameProfile;
    [Tooltip("Renderers that should be affected by the layer switcher.")]
    private List<SpriteRenderer> _renderers = new List<SpriteRenderer>();
    [Tooltip("Sorting Groups that should be affected by the layer switcher.")]
    private List<SortingGroup> _sortingGroups = new List<SortingGroup>();
    private List<string> _renderersLayerNames = new List<string>();
    private List<int> _renderersOrders = new List<int>();
    private List<string> _groupsLayerNames = new List<string>();
    private List<int> _groupsOrders = new List<int>();

    void Start()
    {
        GetVariables();
        SetVariabeles();
    }

    // Get all sprite renderers and sorting groups on this object and its child objects
    private void GetVariables()
    {
        foreach(SpriteRenderer renderer in GetComponentsInParent<SpriteRenderer>())
        {
            _renderers.Add(renderer);
        }

        foreach(SpriteRenderer renderer in GetComponentsInChildren<SpriteRenderer>())
        {
            _renderers.Add(renderer);
        }

        foreach(SortingGroup group in GetComponentsInParent<SortingGroup>())
        {
            _sortingGroups.Add(group);
        }

        foreach(SortingGroup group in GetComponentsInChildren<SortingGroup>())
        {
            _sortingGroups.Add(group);
        }
    }
    
    // Save the names and sorting orders of the inserted renders and/or sorting groups
    private void SetVariabeles()
    {
        if(_renderers.Count > 0)
        {
            for(int i = 0; i < _renderers.Count; i++)
            {
                _renderersLayerNames.Add(_renderers[i].sortingLayerName);
                _renderersOrders.Add(_renderers[i].sortingOrder);
            }    
        }

        if(_sortingGroups.Count > 0)
        {
            for(int i = 0; i < _sortingGroups.Count; i++)
            {
                _groupsLayerNames.Add(_sortingGroups[i].sortingLayerName);
                _groupsOrders.Add(_sortingGroups[i].sortingOrder);
            }            
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMover>())
        {
            SetRenderers(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerMover>())
        {
            SetRenderers(false);
        }
    }

    // Sets renderers and sorting groups to the alternative obstacle layer or to their original layers depending on isEnter
    private void SetRenderers(bool isEnter)
    {
        if(_renderers.Count > 0)
        {
            for(int i = 0; i < _renderers.Count; i++)
            {
                if(isEnter)
                {
                    //_renderers[i].sortingLayerName =  _layerVariables.AlternativeObstacleLayer;
                    _renderers[i].sortingLayerName =  GameProfile.AlternativeObstacleLayer;
                    _renderers[i].sortingOrder = _renderersOrders[i];
                }
                else
                {
                    _renderers[i].sortingLayerName =  _renderersLayerNames[i];
                    _renderers[i].sortingOrder = _renderersOrders[i];            
                }
            }       
        }

        if(_sortingGroups.Count > 0)
        {
            for(int i = 0; i < _sortingGroups.Count; i++)
            {
                if(isEnter)
                {
                    _sortingGroups[i].sortingLayerName =  GameProfile.AlternativeObstacleLayer;
                    _sortingGroups[i].sortingOrder = _groupsOrders[i];
                }
                else
                {
                    _sortingGroups[i].sortingLayerName =  _groupsLayerNames[i];
                    _sortingGroups[i].sortingOrder = _groupsOrders[i];            
                }
            }       
        }
    }
}
