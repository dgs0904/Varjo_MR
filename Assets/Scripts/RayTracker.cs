using UnityEngine;

using UnityEngine.XR.Interaction.Toolkit.UI;

public class RayTracker : MonoBehaviour
{
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor rayInteractor;

    void Update()
    {
        // Check UI hit
        if (rayInteractor.TryGetCurrentUIRaycastResult(out var uiResult))
        {
            Debug.Log("UI Hit: " + uiResult.gameObject.name);
            Debug.Log("Hit Position: " + uiResult.worldPosition);
        }

        // Check 3D object hit
        if (rayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
        {
            Debug.Log("3D Hit: " + hit.collider.name);
            Debug.Log("Hit Point: " + hit.point);
        }
    }
}