using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SelectionManeger : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI PointerInformationText;
    private float tagShowRange = 15f;
    private float interactRange = 10f;

    private void Update()
    {
        if (Camera.main == null || PointerInformationText == null)
        {
            return;
        }

        // Raycast up to tagShowRange so the name shows from further away,
        // while pickup only works within interactRange.
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, tagShowRange) &&
            hit.transform.TryGetComponent(out InteractableObject interactable))
        {
            bool inPickupRange = hit.distance <= interactRange;

            PointerInformationText.text = (inPickupRange && interactable.IsCollectable)
                ? $"{interactable.GetItemName()} [E]/[LeftClick]"
                : interactable.GetItemName();
            PointerInformationText.gameObject.SetActive(true);

            if (inPickupRange &&
                interactable.IsCollectable &&
                Keyboard.current != null &&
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
    }
}
