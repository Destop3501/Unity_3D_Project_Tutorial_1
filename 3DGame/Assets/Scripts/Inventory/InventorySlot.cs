using System.Collections.Generic;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    public static InventorySlot Instance { get; private set; }

    [SerializeField] private GameObject inventoryScreenUI;

    private bool isOpen;
    private bool isFull;

    private List<GameObject> inventorySlots = new List<GameObject>();
    private List<string> ItemList = new List<string>();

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

        SlotAssigner();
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

    private void SlotAssigner()
    {
        foreach (Transform child in inventoryScreenUI.transform)
        {
            if (child.CompareTag("Slot"))
            {
                inventorySlots.Add(child.gameObject);
            }
        }
    }

    public void AddItemToInventory(string item)
    {
        whatSlotToEquep = FindTheSlotCanBEEquipped();
        ItemToAdd = (GameObject)Instantiate(Resources.Load<GameObject>(item), whatSlotToEquep.transform.position, whatSlotToEquep.transform.rotation);
        ItemToAdd.transform.SetParent(whatSlotToEquep.transform);

        ItemList.Add(item);
    }

    private GameObject FindTheSlotCanBEEquipped()
    {
        foreach (GameObject slot in inventorySlots)
        {
            if (slot.transform.childCount == 0)
            {
                return slot;
            }
        }
        return null;
    }

    public bool CheckItFull()
    {
        foreach (GameObject slot in inventorySlots)
        {
            if (slot.transform.childCount == 0)
            {
                isFull = false;
                return isFull;
            }
        }
        isFull = true;
        return isFull;
    }
}
