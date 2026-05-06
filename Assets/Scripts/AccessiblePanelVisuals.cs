using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AccessiblePanelVisuals : MonoBehaviour
{
    public TMP_Text[] texts;
    public Image[] backgrounds;

    void Update()
    {
        var m = AccessibilityManager.Instance;

        // ---------- TEXT ----------
        foreach (var txt in texts)
        {
            if (txt == null) continue;

            txt.font = m.fonts[m.fontIndex];
            txt.fontSize = m.fontSize;

            Color baseText = m.negativeContrast ? Color.white : Color.black;

            // luminance affects text strongly
            Color finalText = baseText * m.brightness;
            finalText.a = 1f;

            txt.color = finalText;
        }

        // ---------- BACKGROUND ----------
        foreach (var bg in backgrounds)
        {
            if (bg == null) continue;

            // your contrast palette
            Color baseBG = m.negativeContrast
                ? new Color(0.208f, 0.208f, 0.208f)   // #353535
                : new Color(0.851f, 0.851f, 0.851f);  // #D9D9D9

            // VERY subtle luminance (safe for VR)
            float subtleFactor = Mathf.Lerp(0.95f, 1.05f, m.brightness);

            Color finalBG = baseBG * subtleFactor;
            finalBG.a = 1f;

            bg.color = finalBG;
        }
        /*foreach (var bg in backgrounds)
        {
            if (bg == null) continue;

            Color baseBG = m.negativeContrast
                ? new Color(0.208f, 0.208f, 0.208f)   // #353535
                : new Color(0.851f, 0.851f, 0.851f);  // #D9D9D9

            bg.color = baseBG; // ← NO luminance for test
        }*/
    }
}