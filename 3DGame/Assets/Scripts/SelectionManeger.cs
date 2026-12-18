using UnityEngine;
using TMPro;

public class SelectionManeger : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI PointerInformationText;
    [SerializeField] private float tagShowRange = 15f;
    [SerializeField] private float interactRange = 10f;

    private void Update()
    {
        if (Camera.main == null || PointerInformationText == null)
        {
            return;
        }

        // Hide world pickup prompt while the Inventory UI is open
        if (InventorySlot.Instance != null && InventorySlot.Instance.IsInventorySlotUIOpen())
        {
            PointerInformationText.gameObject.SetActive(false);
            return;
        }

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Transform playerRoot = Camera.main.transform.root;

        RaycastHit[] hits = Physics.RaycastAll(ray, tagShowRange, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit hit = hits[i];

            // Ignore the player's own CharacterController / child colliders
            if (hit.transform == playerRoot || hit.transform.IsChildOf(playerRoot))
            {
                continue;
            }

            InteractableObject interactable = hit.transform.GetComponentInParent<InteractableObject>();
            if (interactable != null)
            {
                bool inPickupRange = hit.distance <= interactRange;

                PointerInformationText.text = (inPickupRange && interactable.IsCollectable)
                    ? $"{interactable.GetItemName()} [E]/[LeftClick]"
                    : interactable.GetItemName();
                PointerInformationText.gameObject.SetActive(true);

                if (inPickupRange &&
                    interactable.IsCollectable &&
                    InputController.Instance != null &&
                    InputController.Instance.IsEOrLeftMouseButtonClick())
                {
                    interactable.Collect();
                    PointerInformationText.gameObject.SetActive(false);
                }
            }
            else
            {
                PointerInformationText.gameObject.SetActive(false);
            }

            // Stop at the first non-player surface hit (so we don't raycast through terrain/walls)
            return;
        }

        PointerInformationText.gameObject.SetActive(false);
    }
}
