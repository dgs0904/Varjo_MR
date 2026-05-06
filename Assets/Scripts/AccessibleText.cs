using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class AccessibleText : MonoBehaviour
{
    TMP_Text txt;

    void Awake()
    {
        txt = GetComponent<TMP_Text>();
    }

    void Update()
    {
        var m = AccessibilityManager.Instance;

        // Font
        txt.font = m.fonts[m.fontIndex];
        txt.fontSize = m.fontSize;

        // Contrast
        Color color = m.negativeContrast ? Color.white : Color.black;

        //applying brightness
        float intensity = m.brightness;
        Color finalcolor = color * intensity;

        finalcolor.a = 1f;

        txt.color = finalcolor;
        // Brightness
        /*Color c = txt.color;
        c.a = m.brightness;
        txt.color = c;*/
    }
}
