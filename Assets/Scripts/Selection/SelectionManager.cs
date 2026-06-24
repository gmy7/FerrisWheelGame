using System.Collections.Generic;
using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    private readonly List<ISelectable> _selectables = new ();
    public IReadOnlyList<ISelectable> Selectables => _selectables;

    public ISelectable TryToSelect(Vector3 worldPos)
    {
        foreach(ISelectable selectable in Selectables)
        {
            if(AABB(worldPos, selectable))
            {
                return selectable;
            }
        }

        return null;
    }

    private bool AABB(Vector3 worldPos, ISelectable selectable) 
    {
        Vector2 selectableWorldPos = selectable.GetWorldPosition();
        float leftBound = selectableWorldPos.x - selectable.X_Size / 2;
        float rightBound = selectableWorldPos.x + selectable.X_Size / 2;
        float topBound = selectableWorldPos.y + selectable.Y_Size / 2;
        float botBound = selectableWorldPos.y - selectable.Y_Size / 2;

        if (worldPos.x >= leftBound && worldPos.x <= rightBound) //In X boundary
        {
            if(worldPos.y <= topBound && worldPos.y >= botBound)
            {
                return true;
            }
        }

        return false;
    }

    public void AddSelectable(ISelectable selectable)
    {
        _selectables.Add(selectable);
    }

    public void RemoveSelectable(ISelectable selectable) 
    {
        _selectables.Remove(selectable);
    }
}
