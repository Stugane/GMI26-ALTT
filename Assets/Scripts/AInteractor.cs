using UnityEngine;
using static UnityEngine.UI.Image;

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

    //could work?
    //void DetectInteractable()
    //{
    //    Camera cam = Camera.main;

    //    Ray ray = cam.ScreenPointToRay(Input.mousePosition);

    //    if (Physics.Raycast(ray, out RaycastHit hit, 100f))
    //    {
    //        IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();

    //        if (interactable != null)
    //        {
    //            float distance = Vector3.Distance(
    //                transform.position,
    //                hit.collider.transform.position
    //            );

    //            if (distance <= interactRange)
    //            {
    //                currentInteractable = interactable;
    //                interactUI.SetActive(true);
    //                return;
    //            }
    //        }
    //    }

    //    currentInteractable = null;
    //    interactUI.SetActive(false);
    //}

    void DetectInteractable()
    {
        //TODO
        //Change it so that it works with top down view
        Vector3 origin = transform.position + Vector3.up * 1f;
        Ray ray = new Ray(origin, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null)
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
