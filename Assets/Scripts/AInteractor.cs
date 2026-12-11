using UnityEngine;

public interface IInteractable
{
    void Interact();
}

public class AInteractor : MonoBehaviour
{
    public float interactRange = 3f;

    public GameObject interactUI;

    private IInteractable currentInteractable;

    void Start()
    {
        interactUI.SetActive(false);
    }

    void Update()
    {
        DetectInteractable();

        if(currentInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();
        }
    }

    void DetectInteractable()
    {
        //TODO
        //Change it so that it works with top down view

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if(interactable != null)
            {
                currentInteractable = interactable;
                interactUI.SetActive(true);
                return;
            }
        }

        currentInteractable = null;
        interactUI.SetActive(false);
    }
}
