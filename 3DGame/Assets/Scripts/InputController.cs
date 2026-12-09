using UnityEngine;

public class InputController : MonoBehaviour
{
    public static InputController Instance { get; private set; }

    private NewInputAction inputSystem;
    
    private void Awake()
    {
        Instance = this;
        inputSystem = new NewInputAction();
        inputSystem.Enable();   
    }

    //For the Jump
    public bool IsJumpPressed()
    {
        return inputSystem.Player.Jump.triggered;
    }

    //For the Look
    public Vector2 GetInputLook()
    {
        return inputSystem.Player.MauseWatch.ReadValue<Vector2>();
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
}
