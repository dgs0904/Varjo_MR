using UnityEngine;
using TMPro;

public class AccessibilityManager : MonoBehaviour
{
    public static AccessibilityManager Instance;

    [Header("Distance")]
    public float uiDistance = 2f;

    [Header("Contrast")]
    public bool negativeContrast = false;

    [Header("Typography")]
    public TMP_FontAsset[] fonts;
    public int fontIndex = 0;
    public float fontSize = 36;

    [Header("Brightness")]
    [Range(0.3f, 2f)]
    public float brightness = 1f;

    [Header("Environment")]
    public Color environmentColor = Color.white;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
}
