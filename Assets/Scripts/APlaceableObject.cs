using UnityEngine;

public class APlaceableObject : MonoBehaviour
{   
    //Placement setting
    public GameObject placedPrefab;
    public float maxPlaceDistance = 5f;
    public LayerMask groundMask;

    //Ghost material
    public Material validGhostMat;
    public Material invalidGhostMat;

    private GameObject ghostObject;
    private Renderer[] ghostRenderers;
    private bool canPlace = false;

    void Start()
    {
        CreateGhostObject();
    }

    void Update()
    {
        UpdateGhostPositionAndValidity();

        if (Input.GetMouseButtonDown(0))
        {
            TryPlaceObject();
        }
    }

    private void CreateGhostObject()
    {
        ghostObject = Instantiate(gameObject);
        ghostObject.name = "Ghost_" + gameObject.name;

        DestroyImmediate(ghostObject.GetComponent<APlaceableObject>());

        ghostRenderers = ghostObject.GetComponentsInChildren<Renderer>();

        foreach (Renderer r in ghostRenderers)
            r.material = invalidGhostMat;
    }

    //this could work?
    private void UpdateGhostPositionAndValidity()
    {
        Camera cam = Camera.main;

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundMask))
        {
            ghostObject.transform.position = new Vector3(hit.point.x, hit.point.y + (ghostObject.GetComponent<Renderer>().bounds.size.y / 2), hit.point.z);
            ghostObject.transform.rotation = Quaternion.identity;

            canPlace = ValidatePlacement(hit);

            UpdateGhostMaterial(canPlace);
            return;
        }

        canPlace = false;
        UpdateGhostMaterial(canPlace);
    }


    private bool ValidatePlacement(RaycastHit groundHit)
    {
        if (Vector3.Distance(transform.position, groundHit.point) > maxPlaceDistance)
            return false;

        if (Vector3.Angle(groundHit.normal, Vector3.up) > 40f)
            return false;

        return true;
    }


    //private void UpdateGhostPositionAndValidity()
    //{
    //    //TODO
    //    //Change it so that it works with topdown view

    //    Camera cam = Camera.main;

    //    Ray forwardRay = new Ray(cam.transform.position, cam.transform.forward);

    //    if (Physics.Raycast(forwardRay, out RaycastHit forwardHit, maxPlaceDistance))
    //    {
    //        Vector3 downRayStart = forwardHit.point + Vector3.up * 3f;

    //        if (Physics.Raycast(downRayStart, Vector3.down, out RaycastHit downHit, 10f, groundMask))
    //        {
    //            ghostObject.transform.position = downHit.point;
    //            ghostObject.transform.rotation = Quaternion.identity;

    //            canPlace = ValidatePlacement(downHit);

    //            UpdateGhostMaterial(canPlace);
    //            return;
    //        }
    //    }

    //    canPlace = false;
    //    UpdateGhostMaterial(canPlace);
    //    ghostObject.transform.position = cam.transform.position + cam.transform.forward * (maxPlaceDistance * 0.5f);
    //}

    //private bool ValidatePlacement(RaycastHit groundHit)
    //{
    //    if (groundHit.distance > 5f)
    //        return false;

    //    if (Vector3.Angle(groundHit.normal, Vector3.up) > 40f)
    //        return false;

    //    return true;
    //}

    private void UpdateGhostMaterial(bool canPlace)
    {
        foreach (Renderer r in ghostRenderers)
        {
            r.material = canPlace ? validGhostMat : invalidGhostMat;
        }
    }

    private void TryPlaceObject()
    {
        if (!canPlace) return;

        Instantiate(placedPrefab, ghostObject.transform.position, ghostObject.transform.rotation);

        AInventory.instance.ConsumeEquippedItem(1);

        Destroy(ghostObject);
        Destroy(gameObject);
    }

    private void OnDisable()
    {
        Destroy(ghostObject);
    }
}
   
