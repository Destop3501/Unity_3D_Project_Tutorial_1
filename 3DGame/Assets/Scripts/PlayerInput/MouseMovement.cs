using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class MouseMovement : MonoBehaviour
{
    private float mouseSensitive = 10f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    private float mouseX;
    private float mouseY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    private void Update()
    {
        if(!InventorySlot.Instance.IsInventorySlotUIOpen())
        {
            if (InputController.Instance.GetInputLook() != Vector2.zero)
            {
                mouseX = InputController.Instance.GetInputLook().x * mouseSensitive * Time.deltaTime;
                mouseY = InputController.Instance.GetInputLook().y * mouseSensitive * Time.deltaTime;
            }
            else
            {
                mouseX = 0f;
                mouseY = 0f;
            }

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);

            yRotation += mouseX;

            transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
        }
    }
}
