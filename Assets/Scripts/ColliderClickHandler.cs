using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ColliderClickHandler : MonoBehaviour
{
    [HideInInspector] public CanvasInteractionManager manager;

    public int ClickCount { get; private set; } = 0;

    private XRSimpleInteractable interactable;

    private void Awake()
    {
        // Add XRSimpleInteractable automatically
        interactable = gameObject.GetComponent<XRSimpleInteractable>();
        if (interactable == null)
            interactable = gameObject.AddComponent<XRSimpleInteractable>();

        interactable.selectEntered.AddListener(OnSelected);
    }

    private void OnDestroy()
    {
        if (interactable != null)
            interactable.selectEntered.RemoveListener(OnSelected);
    }

    private void OnSelected(SelectEnterEventArgs args)
    {
        ClickCount++;
        Debug.Log($"Collider clicked — count: {ClickCount}/5");

        if (manager != null)
            manager.OnColliderClicked(ClickCount);
    }
}