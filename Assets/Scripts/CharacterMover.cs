using System;
using UnityEngine;

public class CharacterMover : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private Animator animator;

    public Character character;
    public Transform target;
    public Vector2 targetSpot;

    private bool isMovingToSpot;
    private bool isMovingByDirection;
    private Vector3 direction;

    public event Action<Character> DestinationReached;

    private void Update()
    {
        float moveStep = Time.deltaTime * speed;
        if (target != null)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, moveStep);
            if(Vector3.Distance(transform.position, target.position) < Mathf.Epsilon)
            {
                StopMoving();
            }
        }
        else if (isMovingByDirection)
        {
            transform.position += moveStep * direction;
        }
        else if (isMovingToSpot)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetSpot, moveStep);
            if (Vector3.Distance(transform.position, targetSpot) < Mathf.Epsilon)
            {
                StopMoving();
            }
        }
    }

    public void StopMoving()
    {
        target = null;
        isMovingByDirection = false;
        isMovingToSpot = false;

        animator.SetBool("isMoving", false);

        DestinationReached?.Invoke(character);
        DestinationReached = null;
    }

    public void MoveTowards(Transform newTarget, SpriteRenderer sr)
    {
        target = newTarget;
        animator.SetBool("isMoving", true);
        if (target.position.x - transform.position.x > 0)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }

        isMovingByDirection = false;
        isMovingToSpot = false;
    }

    public void MoveTowards(Vector2 direction, SpriteRenderer sr)
    {
        animator.SetBool("isMoving", true);
        direction.Normalize();
        if (direction.x - transform.position.x > 0)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }
        this.direction = direction;
        target = null;
        isMovingByDirection = true;
        isMovingToSpot = false;
    }

    public void MoveToSpot(Vector2 spot, SpriteRenderer sr)
    {
        animator.SetBool("isMoving", true);

        if (spot.x - transform.position.x > 0)
        {
            sr.flipX = true;
        }
        else
        {
            sr.flipX = false;
        }

        targetSpot = spot;
        target = null;
        isMovingByDirection = false;
        isMovingToSpot = true;
    }
}
