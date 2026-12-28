using UnityEngine;

public interface IInteractable
{
    void Interact();
}

public class AInteractor : MonoBehaviour
{
    private GameObject interactUI;

    private IInteractable currentInteractable;

    void Start()
    {
        // Automatically find the interaction UI
        GameObject ui = GameObject.Find("Interact");

        if (ui != null)
        {
            interactUI = ui;
            interactUI.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Interact UI not found!");
        }
    }

    void Update()
    {
        if (currentInteractable != null &&
            Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        IInteractable interactable =
            other.GetComponentInParent<IInteractable>();

        if (interactable != null)
        {
            currentInteractable = interactable;

            if (interactUI != null)
            {
                interactUI.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        IInteractable interactable =
            other.GetComponentInParent<IInteractable>();

        if (interactable != null &&
            interactable == currentInteractable)
        {
            if (interactable is AStorageChest chest)
            {
                chest.CloseChest();
            }

            currentInteractable = null;

            if (interactUI != null)
            {
                interactUI.SetActive(false);
            }
        }
    }
}