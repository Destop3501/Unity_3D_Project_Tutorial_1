using System;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance { get; private set; }

    [FormerlySerializedAs("carftingUI")]
    [SerializeField] private GameObject craftingUI;
    [SerializeField] private GameObject toolUI;

    private List<string> inventoryList = new List<string>();
    private Dictionary<string, int> InventoryDictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, Buleprint> blueprints = new Dictionary<string, Buleprint>(StringComparer.OrdinalIgnoreCase);

    [FormerlySerializedAs("carftButton")]
    [SerializeField] private Button craftButton;
    [SerializeField] private Button toolButton;
    [SerializeField] private TextMeshProUGUI requirementText;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Image toolImage;

    // Blueprints (supports 1, 2, or 3 requirements — any new Buleprint field added here is auto-registered!)
    public Buleprint AxeBLP = new Buleprint("Axe", "Stick", 3, "Stone", 3);

    private bool isToolOpen;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        RegisterBlueprints();
    }

    private void RegisterBlueprints()
    {
        blueprints.Clear();

        FieldInfo[] fields = GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        foreach (FieldInfo field in fields)
        {
            if (field.FieldType == typeof(Buleprint) && field.GetValue(this) is Buleprint bp)
            {
                blueprints[field.Name] = bp; // e.g. "AxeBLP"
                if (!string.IsNullOrWhiteSpace(bp.itemName))
                {
                    blueprints[bp.itemName.Trim()] = bp; // e.g. "Axe"
                }
            }
        }
    }

    public Buleprint GetBlueprint(string nameOrKey)
    {
        if (string.IsNullOrWhiteSpace(nameOrKey))
        {
            return null;
        }

        if (blueprints.Count == 0)
        {
            RegisterBlueprints();
        }

        string key = nameOrKey.Trim();
        if (blueprints.TryGetValue(key, out Buleprint bp))
        {
            return bp;
        }

        return null;
    }

    private void Start()
    {
        isToolOpen = false;

        if (craftingUI != null)
        {
            craftingUI.SetActive(false);
        }
        if (toolUI != null)
        {
            toolUI.SetActive(false);
        }

        if (toolButton != null)
        {
            toolButton.onClick.AddListener(OnToolButtonClicked);
        }
        if (craftButton != null)
        {
            craftButton.onClick.AddListener(() => CraftAnyItem(titleText != null ? titleText.text + "BLP" : "AxeBLP"));
        }
    }

    // String overload: converts "Axe" or "AxeBLP" string into its Buleprint object
    public void CraftAnyItem(string blueprintName)
    {
        Buleprint bp = GetBlueprint(blueprintName);
        if (bp == null)
        {
            Debug.LogWarning($"Blueprint '{blueprintName}' was not found in CraftingSystem.");
            return;
        }

        CraftAnyItem(bp);
    }

    public void CraftAnyItem(Buleprint blueprintToCraft)
    {
        if (InventorySlot.Instance == null || blueprintToCraft == null || !CanCraft(blueprintToCraft))
        {
            return;
        }

        if (blueprintToCraft.numOfRequirements >= 1)
        {
            InventorySlot.Instance.RemoveItemFromInventory(blueprintToCraft.req1, blueprintToCraft.req1amount);
        }
        if (blueprintToCraft.numOfRequirements >= 2)
        {
            InventorySlot.Instance.RemoveItemFromInventory(blueprintToCraft.req2, blueprintToCraft.req2amount);
        }
        if (blueprintToCraft.numOfRequirements >= 3)
        {
            InventorySlot.Instance.RemoveItemFromInventory(blueprintToCraft.req3, blueprintToCraft.req3amount);
        }

        InventorySlot.Instance.AddItemToInventory(blueprintToCraft.itemName);
        RefreshNeedItems();
    }

    private void OnToolButtonClicked()
    {
        if (!isToolOpen)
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

    private void Update()
    {
        if (InventorySlot.Instance == null)
        {
            return;
        }

        RefreshNeedItems();

        if (!InventorySlot.Instance.GetIsOpen())
        {
            craftingUI.SetActive(false);
            toolUI.SetActive(false);
            isToolOpen = false;
        }
    }

    private void RefreshNeedItems()
    {
        InventoryDictionary.Clear();
        inventoryList = InventorySlot.Instance.GetInventoryList();

        foreach (string item in inventoryList)
        {
            string cleanName = item.Trim();
            if (string.IsNullOrEmpty(cleanName))
            {
                continue;
            }

            if (InventoryDictionary.ContainsKey(cleanName))
            {
                InventoryDictionary[cleanName]++;
            }
            else
            {
                InventoryDictionary[cleanName] = 1;
            }
        }

        // Look up the active Blueprint from titleText (falls back to AxeBLP)
        Buleprint activeBP = (titleText != null ? GetBlueprint(titleText.text) : null) ?? AxeBLP;

        if (requirementText != null && activeBP != null)
        {
            requirementText.text = BuildRequirementText(activeBP);
        }
        if (craftButton != null && activeBP != null)
        {
            craftButton.gameObject.SetActive(CanCraft(activeBP));
        }
    }

    private int GetItemCount(string itemName)
    {
        if (string.IsNullOrWhiteSpace(itemName))
        {
            return 0;
        }

        return InventoryDictionary.TryGetValue(itemName.Trim(), out int count) ? count : 0;
    }

    private bool CanCraft(Buleprint bp)
    {
        if (bp.numOfRequirements >= 1 && GetItemCount(bp.req1) < bp.req1amount)
        {
            return false;
        }
        if (bp.numOfRequirements >= 2 && GetItemCount(bp.req2) < bp.req2amount)
        {
            return false;
        }
        if (bp.numOfRequirements >= 3 && GetItemCount(bp.req3) < bp.req3amount)
        {
            return false;
        }

        return true;
    }

    private string BuildRequirementText(Buleprint bp)
    {
        string text = $"{bp.req1amount} {bp.req1} [{GetItemCount(bp.req1)}]";

        if (bp.numOfRequirements >= 2)
        {
            text += $"\n{bp.req2amount} {bp.req2} [{GetItemCount(bp.req2)}]";
        }
        if (bp.numOfRequirements >= 3)
        {
            text += $"\n{bp.req3amount} {bp.req3} [{GetItemCount(bp.req3)}]";
        }

        return text;
    }
}
