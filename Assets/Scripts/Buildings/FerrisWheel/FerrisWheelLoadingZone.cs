using UnityEngine;

public class FerrisWheelLoadingZone : MonoBehaviour, ICollidable
{
    public float X_Size { get; set; }
    public float Y_Size { get; set; }
    [SerializeField] private Vector2 bounds;

    private void Start()
    {
        X_Size = bounds.x;
        Y_Size = bounds.y;
    }

    public Vector2 GetBounds()
    {
        return new Vector2(X_Size, Y_Size);
    }

    public Vector3 GetWorldPosition()
    {
        return transform.position;
    }
}
