using UnityEngine;

public class MissMarker : MonoBehaviour
{
    public AdaptiveUIManager manager;

    public int tapCount = 0;
    public int requiredTaps = 3;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        tapCount++;

        if (tapCount >= requiredTaps)
        {
            manager.PromoteMarkerToButton(transform.position);

            Destroy(gameObject);
        }
    }
}