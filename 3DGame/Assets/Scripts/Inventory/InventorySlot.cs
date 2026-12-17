using System.Collections.Generic;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    public static InventorySlot Instance { get; private set; }

    [SerializeField] private GameObject inventoryScreenUI;

    private bool isOpen;
    private bool isFull;

    public List<GameObject> inventorySlots = new List<GameObject>();
    public List<string> ItemList = new List<string>();

    private GameObject ItemToAdd;
    private GameObject whatSlotToEquep;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        isOpen = false;
    }

    private void Update()
    {
        if (InputController.Instance != null && InputController.Instance.IsTabPressed())
        {
            isOpen = !isOpen;
            inventoryScreenUI.SetActive(isOpen);

            Cursor.lockState = isOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = isOpen;
        }
    }

    public bool IsInventorySlotUIOpen()
    {
        return isOpen;
    }
}
