using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] private SelectionManager selectionManager;
    [SerializeField] private List<Building> buildings = new();

    private void Start()
    {
        foreach (Building building in buildings) 
        {
            if(building is ISelectable selectableBuilding)
            {
                selectionManager.AddSelectable(selectableBuilding);
            }
        }
    }
}
