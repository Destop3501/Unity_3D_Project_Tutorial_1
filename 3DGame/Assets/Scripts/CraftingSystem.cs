using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class Axe
{
    private int Stick = 3;
    private int Stone = 3;

    public int getStick()
    {
        return Stick;
    }

    public int getStone()
    {
        return Stone;
    }
}

public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance { get; private set; }

    [SerializeField] private GameObject craftingUI;
    [SerializeField] private GameObject toolUI;

    private List<string> inventoryList = new List<string>();
    private Dictionary<string, int> InventoryDictionary = new Dictionary<string, int>();

    [SerializeField] private Button craftButton;
    [SerializeField] private Button toolButton;
    [SerializeField] private TextMeshProUGUI requirementText;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Image toolImage;

    private bool isToolOpen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        isToolOpen = false;
        toolButton.onClick.AddListener(() => OnToolButtonClicked());
        craftButton.onClick.AddListener(() => OnCraftButtonClicked(titleText.text));
    }

    private void OnCraftButtonClicked(string item)
    {
        string itemName = item.Trim().ToLower();

        if (itemName == "axe")
        {
            Axe axe = new Axe();
        }

        InventorySlot.Instance.AddItemToInventory(item.Trim());
    }

    private void OnToolButtonClicked()
    {
        if (isToolOpen == false)
        {
            craftingUI.SetActive(false);
            toolUI.SetActive(true);
            isToolOpen = true;
        }
        else
        {
            craftingUI.SetActive(true);
            toolUI.SetActive(false);
            isToolOpen = false;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        RefreshNeedItems()
        inventoryList = InventorySlot.Instance.GetInventoryList();

        if (!InventorySlot.Instance.GetIsOpen())
        {
            craftingUI.SetActive(false);
            toolUI.SetActive(false);
            isToolOpen = false;
        }

        foreach (string item in inventoryList)
        {

        }
    }

    private void RefreshNeedItems()
    {


    }
}
