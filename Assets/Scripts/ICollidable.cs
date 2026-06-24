using UnityEngine;

public interface ICollidable 
{
    public float X_Size { get; set; }
    public float Y_Size { get; set; }

    public Vector2 GetBounds();
    public Vector3 GetWorldPosition();
}
