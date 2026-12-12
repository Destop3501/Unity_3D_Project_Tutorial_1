using UnityEngine;
using TMPro;

public class SelectionManeger : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI PointerInformationText;

    private void Update()
    {
        if (Camera.main == null || PointerInformationText == null)
        {
            return;
        }

        // Cursor is locked in the center, so raycast from the screen center
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit) &&
            hit.transform.TryGetComponent(out InteractableObject interactable))
        {
            PointerInformationText.text = interactable.GetItemName();
            PointerInformationText.gameObject.SetActive(true);
        }
        else
        {
            PointerInformationText.gameObject.SetActive(false);
        }
    }
}
