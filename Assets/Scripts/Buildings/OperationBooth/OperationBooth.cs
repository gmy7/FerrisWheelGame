using UnityEngine;

public class OperationBooth : Building, ISelectable
{
    [SerializeField] private GameObject panelUI;
    [SerializeField] private Vector2 selectionArea;

    public float X_Size { get; set; }
    public float Y_Size { get; set; }

    private void Awake()
    {
        SetBoundrySize();
    }

    public Vector2 GetWorldPosition()
    {
        return transform.position;
    }

    public void Select()
    {
        panelUI.SetActive(!panelUI.activeSelf);
    }

    public void SetBoundrySize()
    {
        X_Size = selectionArea.x;
        Y_Size = selectionArea.y;
    }


}
