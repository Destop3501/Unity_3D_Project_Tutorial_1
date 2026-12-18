using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [SerializeField] private string ItemName;
    [SerializeField] private bool isCollectable = false;

    public bool IsCollectable => isCollectable;

    public string GetItemName()
    {
        return ItemName;
    }

    public void Collect()
    {
        if (!isCollectable)
        {
            return;
        }
        else
        {
            if (!InventorySlot.Instance.CheckItFull())
            {
                InventorySlot.Instance.AddItemToInventory(ItemName);
                Destroy(gameObject);
            }
        }
    }
}
