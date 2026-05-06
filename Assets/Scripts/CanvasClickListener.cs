using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class CanvasClickListener : MonoBehaviour, IPointerClickHandler
{
    [Header("The button on THIS canvas that will be moved")]
    public Button targetButton;

    [Header("How many clicks to move the button")]
    public int clickThreshold = 5;

    [Header("Give reference to the original and highlighted button.")]
    public Sprite highLightedButton;
    public Sprite originalButton;

    public enum AttributeType
    {
        None,
        Grow,
        Move,
        Highlight
    }
    [Header("Select one of the options for Buttons' Attribute.")]
    public AttributeType Attribute;

    // Internal state
    private GameObject invisibleButton;
    private int clickCount = 0;
    private Canvas parentCanvas;
    private Camera uiCamera;

    private void Awake()
    {
        // Script is ON the canvas so use GetComponent directly
        parentCanvas = GetComponent<Canvas>();
        if (parentCanvas == null)
            parentCanvas = GetComponentInParent<Canvas>();

        uiCamera = parentCanvas.worldCamera;
        if (uiCamera == null)
            uiCamera = Camera.main;

        targetButton.onClick.AddListener(RevertBackButtonChanges);

        Debug.Log($"[Awake] Canvas found: {parentCanvas.name} | Camera: {uiCamera.name}");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        // Button clicked — ignore
        if (eventData.pointerPress != null)
        {
            if (eventData.pointerPress.GetComponent<Button>() != null)
            {
                Debug.Log("[Click] Button clicked — ignoring");
                return;
            }
        }

        // Background clicked
        Vector3 hitPosition = eventData.pointerCurrentRaycast.worldPosition;
        Debug.Log($"[Click] World hit: {hitPosition} | Canvas position: {parentCanvas.transform.position}");
        /*Debug.Log($"[Click] Background clicked at: {hitPosition}");*/

        // If invisible button exists destroy it and reset
        if (invisibleButton != null)
        {
            Destroy(invisibleButton);
            invisibleButton = null;
            clickCount = 0;
            Debug.Log("[Click] Old invisible button destroyed");
        }

        SpawnInvisibleButton(hitPosition);
    }

    private void SpawnInvisibleButton(Vector3 worldHitPosition)
    {
        if (targetButton == null)
        {
            Debug.LogError("[Spawn] No target button assigned!");
            return;
        }

        // Get the canvas RectTransform directly from the GameObject this script is on
        RectTransform canvasRect = GetComponent<RectTransform>();

        // Convert world position to local canvas position
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            uiCamera.WorldToScreenPoint(worldHitPosition),
            uiCamera,
            out localPoint
        );

        Debug.Log($"[Spawn] Canvas rect: {canvasRect.name} | localPoint: {localPoint}");

        // Create a new GameObject directly under this canvas
        invisibleButton = new GameObject("InvisibleButton");
        invisibleButton.transform.SetParent(canvasRect, false);

        // Move to bottom of hierarchy so it renders behind all other UI elements
        invisibleButton.transform.SetAsLastSibling();

        // Add RectTransform and match size to target button
        RectTransform rt = invisibleButton.AddComponent<RectTransform>();
        RectTransform targetRT = targetButton.GetComponent<RectTransform>();

        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(100f, 100f);
        rt.anchoredPosition = localPoint;
        rt.localScale = Vector3.one;

        // Add Image component (needed for raycasting) — fully transparent
        Image img = invisibleButton.AddComponent<Image>();
        img.color = new Color(1f, 0, 0, 0);
        img.raycastTarget = true;

        // Add Button component
        Button btn = invisibleButton.AddComponent<Button>();
        btn.onClick.AddListener(OnInvisibleButtonClicked);

        clickCount = 0;
        Debug.Log($"[Spawn] Invisible button created at local position: {localPoint}");
    }

    private void OnInvisibleButtonClicked()
    {
        clickCount++;
        Debug.Log($"[Count] Invisible button clicked: {clickCount}/{clickThreshold}");

        if (clickCount >= clickThreshold)
        {
            Debug.Log("[Count] Threshold reached — moving target button!");
            //DecideNextMove();
            //MoveTargetButton();
            switch (Attribute)
            {
                case AttributeType.Grow:
                    {
                        ChangeButtonSize();
                        break;
                    }
                case AttributeType.Move:
                    {
                        MoveTargetButton();
                        break;
                    }
                case AttributeType.Highlight:
                    {
                        HighlightBoundary();
                        break;
                    }

            }

            Destroy(invisibleButton);
            invisibleButton = null;
            clickCount = 0;
        }
    }

    private void DecideNextMove()
    {
        int randomNumber = UnityEngine.Random.Range(0, 3);
        switch (randomNumber)
        {
            case 0:
                {
                    MoveTargetButton();
                    break;
                }
            case 1:
                {
                    HighlightBoundary();
                    break;
                }
            case 2:
                {
                    ChangeButtonSize();
                    break;
                }
        }
    }
    private void MoveTargetButton()
    {
        if (invisibleButton == null || targetButton == null) return;

        RectTransform invisibleRT = invisibleButton.GetComponent<RectTransform>();
        RectTransform targetRT = targetButton.GetComponent<RectTransform>();

        targetRT.anchoredPosition = invisibleRT.anchoredPosition;
        Debug.Log($"[Move] Target button moved to: {invisibleRT.anchoredPosition}");
    }

    private void HighlightBoundary()
    {
        if (invisibleButton == null || targetButton == null) return;

        Image targetImg = targetButton.GetComponent<Image>();

        targetImg.sprite = highLightedButton;
        Debug.Log("Button highlighted!.");
        Invoke("RevertBackButtonChanges", 5f);
    }

    private void ChangeButtonSize()
    {
        if (invisibleButton == null || targetButton == null) return;
        RectTransform rectTransform = targetButton.GetComponent<RectTransform>();

        rectTransform.sizeDelta = new Vector2(210f, 60f);

        Debug.Log("Button's Size Changed.");
        //Invoke("RevertBackButtonChanges", 5f);
    }

    private void RevertBackButtonChanges()
    {
        Image targetImg = targetButton.GetComponent<Image>();
        RectTransform targetBtn = targetButton.GetComponent<RectTransform>();

        targetImg.sprite = originalButton;
        targetBtn.sizeDelta = new Vector2(140f, 40f);

    }

    private void SetAlpha(GameObject go, float alpha)
    {
        // Set alpha on all Image components
        foreach (Image img in go.GetComponentsInChildren<Image>())
        {
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }

        // Set alpha on all Text components
        foreach (Text txt in go.GetComponentsInChildren<Text>())
        {
            Color c = txt.color;
            c.a = alpha;
            txt.color = c;
        }

        // If using TextMeshPro
        foreach (TMPro.TMP_Text tmp in go.GetComponentsInChildren<TMPro.TMP_Text>())
        {
            Color c = tmp.color;
            c.a = alpha;
            tmp.color = c;
        }
    }
}