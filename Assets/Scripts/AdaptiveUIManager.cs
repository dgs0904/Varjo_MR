using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;


public class AdaptiveUIManager : MonoBehaviour
{
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRRayInteractor rayInteractor;
    public InputActionProperty triggerAction;

    public GameObject missMarkerPrefab;

    private int missCounter = 0;
    private GameObject currentMarker;

    void Update()
    {
        if (triggerAction.action.WasPressedThisFrame())
        {
            CheckUIHit();
        }
    }

    void CheckUIHit()
    {
        if (rayInteractor.TryGetCurrentUIRaycastResult(out var result))
        {
            GameObject hitObject = result.gameObject;

            if (hitObject.GetComponent<Button>())
            {
                ResetMissCounter();
                return;
            }

            RegisterMiss(result.worldPosition);
        }
    }

    void RegisterMiss(Vector3 hitPoint)
    {
        missCounter++;

        if (currentMarker == null)
        {
            currentMarker = Instantiate(missMarkerPrefab, hitPoint, Quaternion.identity);
            currentMarker.GetComponent<MissMarker>().manager = this;
        }

        currentMarker.transform.position = hitPoint;
    }

    public void ResetMissCounter()
    {
        missCounter = 0;

        if (currentMarker != null)
            Destroy(currentMarker);
    }

    public void PromoteMarkerToButton(Vector3 position)
    {
        Button[] buttons = FindObjectsOfType<Button>();

        Button closest = null;
        float minDist = float.MaxValue;

        foreach (Button b in buttons)
        {
            float d = Vector3.Distance(b.transform.position, position);

            if (d < minDist)
            {
                minDist = d;
                closest = b;
            }
        }

        if (closest != null)
            closest.transform.position = position;

        ResetMissCounter();
    }
}