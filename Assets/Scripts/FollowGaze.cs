using UnityEngine;

/// <summary>
/// Cross-platform HUD that follows the user's gaze/camera direction.
/// Works with any XR runtime (OpenXR, Meta, Pico, SteamVR, etc.)
/// as well as flat-screen (desktop/mobile).
/// </summary>
public class FollowGaze : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform m_uiElement;
    [SerializeField] private Camera m_overrideCamera; // optional; falls back to Camera.main

    [Header("Placement")]
    [SerializeField] private float m_distance = 1.5f;
    [SerializeField] private float m_heightOffset = -0.1f;

    [Header("Behaviour")]
    [SerializeField] private bool m_lockToView;
    [SerializeField] private float m_followSpeed = 3f;

    [Tooltip("Angle (degrees) the camera must turn before the HUD starts catching up.")]
    [SerializeField] private float m_deadZoneAngle = 15f;

    [Tooltip("Always face the camera (billboard).")]
    [SerializeField] private bool m_billboard = true;

    private Transform m_cam;
    private Vector3 m_anchoredDirection;

    // ------------------------------------------------------------------ //
    //  Lifecycle
    // ------------------------------------------------------------------ //

    private void Awake()
    {
        if (m_uiElement == null)
            m_uiElement = transform;
    }

    private void OnEnable()
    {
        ResolveCamera();
        if (m_cam == null) return;

        // Snap immediately to the target position on enable
        m_anchoredDirection = HorizontalForward(m_cam);
        m_uiElement.position = ComputeTargetPosition(m_anchoredDirection);
        UpdateRotation();
    }

    private void LateUpdate()
    {
        if (m_cam == null)
        {
            ResolveCamera();
            if (m_cam == null) return;
        }

        UpdatePosition();

        if (m_billboard)
            UpdateRotation();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (m_uiElement == null)
            m_uiElement = transform;
    }
#endif

    // ------------------------------------------------------------------ //
    //  Core logic
    // ------------------------------------------------------------------ //

    private void UpdatePosition()
    {
        Vector3 gazeDir = HorizontalForward(m_cam);

        if (m_lockToView)
        {
            // Rigidly attached in front of the camera
            m_anchoredDirection = gazeDir;
        }
        else
        {
            // Only start following once the user looks far enough away
            float angle = Vector3.Angle(m_anchoredDirection, gazeDir);
            if (angle > m_deadZoneAngle)
            {
                m_anchoredDirection = Vector3.Slerp(
                    m_anchoredDirection,
                    gazeDir,
                    m_followSpeed * Time.deltaTime
                ).normalized;
            }
        }

        Vector3 target = ComputeTargetPosition(m_anchoredDirection);
        m_uiElement.position = m_lockToView
            ? target
            : Vector3.Lerp(m_uiElement.position, target, m_followSpeed * Time.deltaTime);
    }

    private void UpdateRotation()
    {
        Vector3 toCamera = m_cam.position - m_uiElement.position;
        if (toCamera.sqrMagnitude > 0.0001f)
            m_uiElement.rotation = Quaternion.LookRotation(-toCamera);
    }

    private Vector3 ComputeTargetPosition(Vector3 horizontalDir)
    {
        Vector3 origin = m_cam.position;
        Vector3 pos = origin + horizontalDir * m_distance;
        pos.y = origin.y + m_heightOffset;
        return pos;
    }

    // ------------------------------------------------------------------ //
    //  Helpers
    // ------------------------------------------------------------------ //

    private void ResolveCamera()
    {
        m_cam = m_overrideCamera != null
            ? m_overrideCamera.transform
            : Camera.main != null ? Camera.main.transform : null;
    }

    /// <summary>Returns the camera's forward projected onto the XZ plane.</summary>
    private static Vector3 HorizontalForward(Transform cam)
    {
        Vector3 fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
        return fwd.sqrMagnitude > 0.0001f ? fwd.normalized : cam.forward.normalized;
    }
}