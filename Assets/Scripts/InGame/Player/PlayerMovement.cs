using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float baseMoveSpeed;
    [SerializeField] private PlayerDirectionController playerDirection;
    [SerializeField] private Animator animator;

    private Rigidbody rb;

    private bool isDashing;
    private bool isMoving;
    private bool isActive;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        isActive = false;
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Playing, () => isActive = true);
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Finish, () => isActive = false);
    }

    private void Update()
    {
        if (!isActive)
        {
            rb.velocity = new Vector3(0,rb.velocity.y,0);
            return;
        }

        if (isMoving)
        {
            if (playerDirection.MoveDirection == MoveDirection.NONE)
            {
                Stop();
            }
            else
            {
                Move();
            }
        }
        else
        {
            if (playerDirection.MoveDirection != MoveDirection.NONE)
            {
                Move();
            }
        }
    }

    private void Move()
    {
        if (!isMoving)
        {
            isMoving = true;
            animator.SetTrigger("WalkTrigger");
        }
        rb.velocity = new Vector3(
                playerDirection.MoveDirection.vector3.x * baseMoveSpeed,
                rb.velocity.y,
                playerDirection.MoveDirection.vector3.z * baseMoveSpeed
            )
        ;
    }

    private void Stop()
    {
        if (isMoving)
        {
            isMoving = false;
            animator.SetTrigger("StayTrigger");
        }
        rb.velocity = new Vector3(0, rb.velocity.y, 0);
    }
}
