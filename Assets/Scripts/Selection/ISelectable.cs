using UnityEngine;

public interface ISelectable 
{
    public float X_Size { get; set; }
    public float Y_Size { get; set; }

    public void SetBoundrySize();

    public void Select();

    public Vector2 GetWorldPosition();
}
