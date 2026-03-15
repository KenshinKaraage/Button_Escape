using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerDirectionController : MonoBehaviour
{
    private MoveDirection moveDirection;
    public MoveDirection MoveDirection => moveDirection;
    private Vector2 prefInputVector;

    private PlayerInput playerInput;
    private bool isActive;

    private void Start()
    {
        moveDirection = MoveDirection.NONE;
        playerInput = GetComponent<PlayerInput>();

        isActive = false;
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Playing, () => isActive = true);
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Finish, () => isActive = false);
    }

    private void Update()
    {
        if (!isActive) return;

        Vector2 inputVector = playerInput.currentActionMap["Move"].ReadValue<Vector2>();
        if (inputVector == prefInputVector) return;

        if (inputVector.x == 0 && inputVector.y == 0)
        {
            moveDirection = MoveDirection.NONE;
        }
        else
        {
            MoveDirection inputDirection = GetDirection(inputVector);
            moveDirection = inputDirection;
            transform.eulerAngles = new Vector3(0, moveDirection.eulerY, 0);
        }

        prefInputVector = inputVector;
    }

    private MoveDirection GetDirection(Vector2 vector)
    {
        MoveDirection result = MoveDirection.NONE;

        if (vector.x > 0 && vector.x > prefInputVector.x)
        {
            result = MoveDirection.RIGHT;
        }
        if (vector.x < 0 && vector.x < prefInputVector.x)
        {
            result = MoveDirection.LEFT;
        }
        if (vector.y > 0 && vector.y > prefInputVector.y)
        {
            result = MoveDirection.UP;
        }
        if (vector.y < 0 && vector.y < prefInputVector.y)
        {
            result = MoveDirection.DOWN;
        }
        return result;
    }
}

public class MoveDirection
{
    public readonly Vector3 vector3;
    public readonly float eulerY;
    public static readonly MoveDirection NONE = new MoveDirection(Vector3.zero, 0);
    public static readonly MoveDirection UP = new MoveDirection(Vector3.forward, 0);
    public static readonly MoveDirection RIGHT = new MoveDirection(Vector3.right, 90);
    public static readonly MoveDirection DOWN = new MoveDirection(Vector3.back, 180);
    public static readonly MoveDirection LEFT = new MoveDirection(Vector3.left, 270);

    public MoveDirection(Vector3 vector3, float eulerY)
    {
        this.vector3 = vector3;
        this.eulerY = eulerY;
    }
}
