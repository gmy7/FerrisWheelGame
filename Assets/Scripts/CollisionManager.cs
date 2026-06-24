using UnityEngine;

public class CollisionManager : MonoBehaviour
{
    public static bool AABB(Vector3 point, ICollidable collidable)
    {


        Vector2 collidableWorldPos = collidable.GetWorldPosition();
        float leftBound = collidableWorldPos.x - collidable.X_Size / 2;
        float rightBound = collidableWorldPos.x + collidable.X_Size / 2;
        float topBound = collidableWorldPos.y + collidable.Y_Size / 2;
        float botBound = collidableWorldPos.y - collidable.Y_Size / 2;

        if (point.x >= leftBound && point.x <= rightBound) //In X boundary
        {
            if (point.y <= topBound && point.y >= botBound)
            {
                return true;
            }
        }

        return false;
    }
}
