using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class CanvasInteractionManager : MonoBehaviour
{
    [Header("Spawnable Collider Prefab")]
    public GameObject colliderPrefab;

    [Header("The button to move when threshold is reached")]
    public RectTransform targetButton;

    [Header("How far in front of canvas to spawn (metres)")]
    public float spawnOffset = 0.05f;

    [Header("Click threshold")]
    public int clickThreshold = 5;

    private GameObject spawnedCollider;
    private Canvas targetCanvas;

    private void Awake()
    {
        targetCanvas = FindObjectsByType<Canvas>(FindObjectsSortMode.None)[0];
    }

    // Called by CanvasClickListener when background is clicked
    public void OnBackgroundClicked(Vector3 worldHitPosition)
    {
        // Destroy existing collider if there is one
        if (spawnedCollider != null)
        {
            Debug.Log("Old collider destroyed — spawning new one");
            Destroy(spawnedCollider);
            spawnedCollider = null;
        }

        SpawnCollider(worldHitPosition);
    }

    // Called by ColliderClickHandler each time collider is clicked
    public void OnColliderClicked(int currentCount)
    {
        Debug.Log($"Collider click registered — {currentCount}/{clickThreshold}");

        if (currentCount >= clickThreshold)
        {
            Debug.Log("Threshold reached — moving button!");
            MoveButtonToCollider();
            DestroyCollider();
        }
    }

    private void SpawnCollider(Vector3 worldHitPosition)
    {
        // Push further in front of the canvas toward the player
        // Negative forward = toward the player since canvas forward points away
        Vector3 spawnPosition = worldHitPosition - targetCanvas.transform.forward * spawnOffset;

        spawnedCollider = Instantiate(colliderPrefab, spawnPosition, Quaternion.Euler(0f, -35.073f, 0f));
        spawnedCollider.layer = LayerMask.NameToLayer("SpawnedCollider");

        XRSimpleInteractable interactable = spawnedCollider.GetComponent<XRSimpleInteractable>();
        if (interactable != null)
            interactable.interactionLayers = InteractionLayerMask.GetMask("Default");

        ColliderClickHandler handler = spawnedCollider.GetComponent<ColliderClickHandler>();
        if (handler != null)
            handler.manager = this;

        Debug.Log($"Spawned collider at: {spawnedCollider.transform.position}");
    }

    private void DestroyCollider()
    {
        if (spawnedCollider != null)
        {
            Destroy(spawnedCollider);
            spawnedCollider = null;
        }
    }

    private void MoveButtonToCollider()
    {
        if (spawnedCollider == null || targetButton == null) return;

        // Convert collider world position to canvas local position
        Vector3 worldPos = spawnedCollider.transform.position;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            targetButton.parent as RectTransform,
            Camera.main.WorldToScreenPoint(worldPos),
            Camera.main,
            out localPoint
        );

        targetButton.anchoredPosition = localPoint;
        Debug.Log($"Button moved to: {localPoint}");
    }
}