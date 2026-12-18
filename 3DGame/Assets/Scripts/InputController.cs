using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    public static InputController Instance { get; private set; }

    // Event fired once each time the Jump button is pressed
    public event Action OnJumpPressed;

    private NewInputAction inputSystem;

    private void Awake()
    {
        Instance = this;
        inputSystem = new NewInputAction();
    }

    private void OnEnable()
    {
        inputSystem.Player.Jump.performed += HandleJump;
        inputSystem.Enable();
    }

    private void OnDisable()
    {
        inputSystem.Player.Jump.performed -= HandleJump;
        inputSystem.Disable();
    }

    private void OnDestroy()
    {
        inputSystem.Dispose();
        if (Instance == this)
        {
            Instance = null;
        }
    }

    //For the Jump (event handler)
    private void HandleJump(InputAction.CallbackContext context)
    {
        OnJumpPressed?.Invoke();
    }

    //For the Look
    public Vector2 GetInputLook()
    {
        return inputSystem.Player.MauseWatch.ReadValue<Vector2>();
    }

    public bool IsEOrLeftMouseButtonClick()
    {
        return inputSystem.Player.CollectCut.WasPressedThisFrame();
    }

    //For the Movement
    public bool IsForwardPressed()
    {
        return inputSystem.Player.Forward.IsPressed();
    }

    public bool IsBackwardPressed()
    {
        return inputSystem.Player.Backward.IsPressed();
    }

    public bool IsLeftPressed()
    {
        return inputSystem.Player.Left.IsPressed();
    }

    public bool IsRightPressed()
    {
        return inputSystem.Player.Right.IsPressed();
    }

    public bool IsTabPressed()
    {
        return inputSystem.Player.InventoryLook.WasPressedThisFrame();
    }
}
