using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static CanvasClickListener;

public class ColorPickerScript : MonoBehaviour
{
    public UnityEvent<Color> ColorPickerEvent;
    [SerializeField] Texture2D colorChart;
    [SerializeField] GameObject chart;
    [SerializeField] RectTransform cursor;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Image background;
    [SerializeField] Image cursorColor;
    private bool isChartVisible = false;

    public enum ScriptType
    {
        Font,
        Background
    }
    [Header("Select one of the options for Color Changing Target")]
    public ScriptType Target;

    private RectTransform chartRect;

    void Start()
    {
        chartRect = chart.GetComponent<RectTransform>();
    }

    public void ChartVisibility()
    {
        if (chart.activeSelf)
        {
            chart.SetActive(false);
            isChartVisible = false;
        }
        else
        {
            chart.gameObject.SetActive(true);
            isChartVisible = true;
        }
    }

    public void PickColor(BaseEventData data)
    {
        PointerEventData pointer = data as PointerEventData;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            chartRect,
            pointer.position,
            pointer.pressEventCamera,
            out Vector2 localPoint
        );

        if (!chartRect.rect.Contains(localPoint))
            return;

        cursor.localPosition = localPoint;

        float u = (localPoint.x + chartRect.rect.width * 0.5f) / chartRect.rect.width;
        float v = (localPoint.y + chartRect.rect.height * 0.5f) / chartRect.rect.height;

        // Flip V — Unity's GetPixel Y=0 starts from the bottom, UI Y increases upward
        // v = 1f - v;

        int px = Mathf.Clamp((int)(u * colorChart.width), 0, colorChart.width - 1);
        int py = Mathf.Clamp((int)(v * colorChart.height), 0, colorChart.height - 1);

        Color pickedColor = colorChart.GetPixel(px, py);

        switch (Target)
        {
            case ScriptType.Font:
                text.color = pickedColor;
                break;
            case ScriptType.Background:
                background.sprite = null;
                background.color = pickedColor;
                break;
        }

        Debug.Log($"localPoint: {localPoint} | U: {u:F3} V: {v:F3} | Pixel: ({px},{py}) | Color: {pickedColor}");

        cursorColor.color = pickedColor;
        ColorPickerEvent.Invoke(pickedColor);
        isChartVisible = false;
    }
}
