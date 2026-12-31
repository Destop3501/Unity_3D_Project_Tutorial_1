using System;
using System.Collections.Generic;
using UnityEngine;

public class InventorySlot : MonoBehaviour
{
    public static InventorySlot Instance { get; private set; }

    [SerializeField] private GameObject inventoryScreenUI;
    [SerializeField] private GameObject craftingUI;
    private List<GameObject> inventorySlots = new List<GameObject>();
    private List<string> ItemList = new List<string>();

    private bool isOpen;
    private bool isFull;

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
        inventoryScreenUI.gameObject.SetActive(false);

        isOpen = false;
        SlotAssigner();
        UpdateItemList();
    }

    private void Update()
    {
        if (InputController.Instance != null && InputController.Instance.IsTabPressed())
        {
            isOpen = !isOpen;
            inventoryScreenUI.SetActive(isOpen);
            if (craftingUI != null)
            {
                craftingUI.SetActive(isOpen);
            }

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
        inventorySlots.Clear();

        if (inventoryScreenUI == null)
        {
            return;
        }

        // Find all slot GameObjects via their ItemSlot component (works even while inventoryScreenUI is inactive
        // and does not require a "Slot" tag to exist in TagManager)
        ItemSlot[] slots = inventoryScreenUI.GetComponentsInChildren<ItemSlot>(true);
        if (slots.Length > 0)
        {
            foreach (ItemSlot slot in slots)
            {
                inventorySlots.Add(slot.gameObject);
            }
            return;
        }

        foreach (Transform child in inventoryScreenUI.transform)
        {
            inventorySlots.Add(child.gameObject);
        }
    }

    public void UpdateItemList()
    {
        if (inventorySlots.Count == 0)
        {
            SlotAssigner();
        }

        ItemList.Clear();

        foreach (GameObject slot in inventorySlots)
        {
            if (slot != null && slot.transform.childCount > 0)
            {
                string itemName = slot.transform.GetChild(0).name.Replace("(Clone)", "").Trim();
                ItemList.Add(itemName);
            }
        }
    }

    public void AddItemToInventory(string item)
    {
        if (inventorySlots.Count == 0)
        {
            SlotAssigner();
        }

        if (string.IsNullOrWhiteSpace(item) || CheckItFull())
        {
            return;
        }

        string cleanItemName = item.Trim();
        GameObject itemPrefab = Resources.Load<GameObject>(cleanItemName);
        if (itemPrefab == null)
        {
            Debug.LogWarning($"Could not find '{cleanItemName}' prefab inside Assets/Resources/");
            return;
        }

        whatSlotToEquep = FindTheSlotCanBEEquipped();
        if (whatSlotToEquep == null)
        {
            return;
        }

        ItemToAdd = Instantiate(itemPrefab, whatSlotToEquep.transform, false);
        RectTransform itemRect = ItemToAdd.GetComponent<RectTransform>();
        if (itemRect != null)
        {
            itemRect.anchoredPosition = Vector2.zero;
            itemRect.localRotation = Quaternion.identity;
            itemRect.localScale = Vector3.one;
        }

        UpdateItemList();
        CraftingSystem.Instance.RefreshNeedItems();
    }

    private GameObject FindTheSlotCanBEEquipped()
    {
        foreach (GameObject slot in inventorySlots)
        {
            if (slot != null && slot.transform.childCount == 0)
            {
                return slot;
            }
        }
        return null;
    }

    public bool CheckItFull()
    {
        if (inventorySlots.Count == 0)
        {
            SlotAssigner();
        }

        foreach (GameObject slot in inventorySlots)
        {
            if (slot != null && slot.transform.childCount == 0)
            {
                isFull = false;
                return false;
            }
        }

        isFull = true;
        return true;
    }

    public void RemoveItemFromInventory(string item, int amount)
    {
        if (string.IsNullOrWhiteSpace(item) || amount <= 0)
        {
            return;
        }

        if (inventorySlots.Count == 0)
        {
            SlotAssigner();
        }

        string targetName = item.Trim();

        for (int i = inventorySlots.Count - 1; i >= 0 && amount > 0; i--)
        {
            if (inventorySlots[i] != null && inventorySlots[i].transform.childCount > 0)
            {
                Transform child = inventorySlots[i].transform.GetChild(0);
                string childItemName = child.name.Replace("(Clone)", "").Trim();

                if (string.Equals(childItemName, targetName, StringComparison.OrdinalIgnoreCase))
                {
                    // Detach before Destroy so childCount updates immediately on this frame
                    child.SetParent(null);
                    Destroy(child.gameObject);
                    amount--;
                }
            }
        }

        UpdateItemList();
        CraftingSystem.Instance.RefreshNeedItems();
    }

    public bool GetIsOpen()
    {
        return isOpen;
    }

    public List<string> GetInventoryList()
    {
        return ItemList;
    }
}
