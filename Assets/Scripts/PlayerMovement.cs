using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera playerCamera;

    public float walkSpeed = 6f;
    public float runSpeed = 12f;

    public float jumpPower = 7f;
    public float gravity = 10f;

    public float lookSpeed = 2f;
    public float lookXLimit = 45f;

    private Vector3 moveDirection = Vector3.zero;

    private float rotationX = 0;

    private CharacterController characterController;

    private bool canMove = true;

    private bool menuOpen = false;

    void Start()
    {
        characterController =
            GetComponent<CharacterController>();

        LockCursor();
    }

    void Update()
    {

        Shader.SetGlobalVector("_PlayerP", transform.position + Vector3.down * characterController.height / 2);
        
        // Toggle Menu
        if (Input.GetKeyDown(KeyCode.M))
        {
            menuOpen = !menuOpen;

            canMove = !menuOpen;

            if (menuOpen)
                UnlockCursor();
            else
                LockCursor();
        }

        Vector3 forward =
            transform.TransformDirection(Vector3.forward);

        Vector3 right =
            transform.TransformDirection(Vector3.right);

        bool isRunning =
            Input.GetKey(KeyCode.LeftShift);

        float curSpeedX =
            canMove
            ? (isRunning ? runSpeed : walkSpeed)
                * Input.GetAxis("Vertical")
            : 0;

        float curSpeedY =
            canMove
            ? (isRunning ? runSpeed : walkSpeed)
                * Input.GetAxis("Horizontal")
            : 0;

        float movementDirectionY =
            moveDirection.y;

        moveDirection =
            (forward * curSpeedX) +
            (right * curSpeedY);

        // Jump
        if (Input.GetButton("Jump")
            && canMove
            && characterController.isGrounded)
        {
            moveDirection.y = jumpPower;
        }
        else
        {
            moveDirection.y =
                movementDirectionY;
        }

        // Gravity
        if (!characterController.isGrounded)
        {
            moveDirection.y -=
                gravity * Time.deltaTime;
        }

        // Move Player
        characterController.Move(
            moveDirection * Time.deltaTime
        );

        // Mouse Look
        if (canMove)
        {
            rotationX +=
                -Input.GetAxis("Mouse Y")
                * lookSpeed;

            rotationX = Mathf.Clamp(
                rotationX,
                -lookXLimit,
                lookXLimit
            );

            playerCamera.transform.localRotation =
                Quaternion.Euler(rotationX, 0, 0);

            transform.rotation *=
                Quaternion.Euler(
                    0,
                    Input.GetAxis("Mouse X")
                    * lookSpeed,
                    0
                );
        }
    }

    void LockCursor()
    {
        Cursor.lockState =
            CursorLockMode.Locked;

        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState =
            CursorLockMode.None;

        Cursor.visible = true;
    }
}