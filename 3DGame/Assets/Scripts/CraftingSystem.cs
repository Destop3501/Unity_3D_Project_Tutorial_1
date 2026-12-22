using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance { get; private set; }

    [SerializeField] private GameObject craftingUI;
    [SerializeField] private GameObject toolUI;

    private List<string> inventoryList = new List<string>();

    [SerializeField] private Button toolButton;
    [SerializeField] private Button carftButton;
    [SerializeField] private TextMeshProUGUI requirementText;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Image toolImage;

    private bool isOpen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isOpen = false;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
