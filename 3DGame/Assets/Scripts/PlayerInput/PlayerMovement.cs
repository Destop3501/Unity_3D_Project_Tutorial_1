using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;

    private float sides;
    private float forword;

    private Vector3 move;
    private float speed = 12f;

    private float gravity = -9.81f * 2f;
    private float jumpHeight = 3f;

    [SerializeField] private Transform groundCheck;
    private float groundDistance = 0.4f;
    [SerializeField] private LayerMask groundMask;

    private Vector3 velocity;

    private bool isGrounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Fixed  Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask); 

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        sides = 0f;
        forword = 0f;
        bool jumpPressed = false;

        if (InputController.Instance.IsForwardPressed())
        {
            forword += 1f;
        }
        if (InputController.Instance.IsBackwardPressed())
        {
            forword -= 1f;
        }
        if (InputController.Instance.IsLeftPressed())
        {
            sides -= 1f;
        }
        if (InputController.Instance.IsRightPressed())
        {
            sides += 1f;
        }

        move = transform.right * sides + transform.forward * forword;

        controller.Move(move * speed * Time.deltaTime);

        if (InputController.Instance.IsJumpPressed() && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
