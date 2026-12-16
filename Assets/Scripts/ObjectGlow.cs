using UnityEngine;

public class ObjectGlow : MonoBehaviour
{
    public Camera playerCamera;
    public float rayDistance = 5f;
    public Material glowMaterial;

    private Renderer currentObject;
    private Material originalMaterial;

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position,
                          playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            if (hit.collider.CompareTag("PickupItem"))
            {
                Renderer rend = hit.collider.GetComponent<Renderer>();

                if (rend != null)
                {
                    if (currentObject != rend)
                    {
                        ResetGlow();

                        currentObject = rend;
                        originalMaterial = rend.sharedMaterial;
                        rend.sharedMaterial = glowMaterial;
                    }

                    return;
                }
            }
        }

        ResetGlow();
    }

    void ResetGlow()
    {
        if (currentObject != null)
        {
            currentObject.sharedMaterial = originalMaterial;
            currentObject = null;
        }
    }
}