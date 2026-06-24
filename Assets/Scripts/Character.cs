using UnityEngine;

public class Character : MonoBehaviour 
{
    [SerializeField] private SpriteRenderer sr;
    public CharacterMover mover;

    public enum State
    {
        Idle,
        Queuing,
        Riding,
        Leaving,
    }

    public State state;

    public void FaceLeft(bool shouldFaceLeft)
    {
        sr.flipX = !shouldFaceLeft;
    }

    public void OnSpawn()
    {
        if(transform.position.x < 0)
        {
            //Left Spawn
            MoveTowards(new Vector2(15, 0));
        }
        else 
        {
            //Right spawn
            MoveTowards(new Vector2(-15, 0));
        }
    }
    
    public void MoveToTransform(Transform target)
    {
        mover.MoveTowards(target, sr);
    }

    public void MoveTowards(Vector2 dir)
    {
        mover.MoveTowards(dir, sr);
    }

    public void MoveToSpot(Vector2 position)
    {
        mover.MoveToSpot(position, sr);
    }

}
