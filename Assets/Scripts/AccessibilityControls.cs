using UnityEngine;
using TMPro;
public class AccessibilityControls : MonoBehaviour
{
    public Transform[] contentRoot; // assign panel transform for distance
    public TMP_Text distanceTxtField;
    public TMP_Text fontSizeTxtField;
    public TMP_Text fontStyleTxtField;
    public TMP_Text brightnessTextField;
    
    private int panelDistance = 3;
    private int fontSize = 3;
    private int fontStyle = 3;
    AccessibilityManager m => AccessibilityManager.Instance;
    public Light directionalLight;

    // ---------- DISTANCE ----------
    public void Start()
    {
        //UpdateDistance();
    }
    public void DistancePlus()
    {
        //m.uiDistance = Mathf.Clamp(m.uiDistance + 333f, -333f, 3330f);
        if (panelDistance < 12)
        {
            m.uiDistance = m.uiDistance + 333f;
            panelDistance += 1;
        }

        distanceTxtField.text = panelDistance.ToString();
        UpdateDistance();
    }

    public void DistanceMinus()
    {
        //m.uiDistance = Mathf.Clamp(m.uiDistance - 333f, -333f, 3330f);
        if (panelDistance > 1)
        {
            m.uiDistance = m.uiDistance - 333f;
            panelDistance -= 1;
        }
        distanceTxtField.text = panelDistance.ToString();
        UpdateDistance();
    }

    void UpdateDistance()
    {
        /*if (panelRoot != null)
            panelRoot.localPosition = new Vector3(0, panelRoot.position.y, m.uiDistance);*/
        /*   foreach (Transform panel in ContentRoot)
           {
               if (panel != null)
               {
                   panel.localPosition = new Vector3(
                       panel.localPosition.x,
                       panel.localPosition.y,
                       m.uiDistance
                   );
               }
           }*/
        for (int i = 0; i < contentRoot.Length; i++)
        {
            if (contentRoot[i] == null) continue;

            Vector3 pos = contentRoot[i].localPosition;
            pos.z = m.uiDistance;
            contentRoot[i].localPosition = pos;
        }
    }

    // ---------- CONTRAST ----------
    public void PositiveContrast()
    {
        m.negativeContrast = false;
    }

    public void NegativeContrast()
    {
        m.negativeContrast = true;
    }

    // ---------- FONT SWITCH ----------
    public void NextFont()
    {
        m.fontIndex = (m.fontIndex + 1) % m.fonts.Length;
        fontStyleTxtField.text = m.fontIndex.ToString();
    }

    public void PrevFont()
    {
        m.fontIndex--;
        if (m.fontIndex < 0)
            m.fontIndex = m.fonts.Length - 1;
        fontStyleTxtField.text = m.fontIndex.ToString();

    }

    // ---------- FONT SIZE ----------
    public void FontSizePlus()
    {
        m.fontSize = Mathf.Clamp(m.fontSize + 2, 10, 80);
        fontSizeTxtField.text = m.fontSize.ToString();
    }

    public void FontSizeMinus()
    {
        m.fontSize = Mathf.Clamp(m.fontSize - 2, 10, 80);
        fontSizeTxtField.text = m.fontSize.ToString();
    }

    // ---------- BRIGHTNESS ----------
    public void BrightnessPlus()
    {
        m.brightness = Mathf.Clamp(m.brightness + 0.1f,0.1f,4f);
        brightnessTextField.text = m.brightness.ToString();
    }

    public void BrightnessMinus()
    {
        m.brightness = Mathf.Clamp(m.brightness - 0.1f,0.1f,4f);
        brightnessTextField.text = m.brightness.ToString();
    }

    // ---------- ENVIRONMENT ----------
    public void SetEnvironmentColor(Color c)
    {
        m.environmentColor = c;
        RenderSettings.ambientLight = c;
    }
    public void setWarmColor()
    {
        if (directionalLight == null) return;

        directionalLight.color = new Color(1f, 0.663f, 0f);
        directionalLight.intensity = 1.5f;
    }
    public void SetCoolColor()
    {
        if (directionalLight == null) return;

        directionalLight.color = new Color(0f, 0.694f, 1f);
        directionalLight.intensity = 0.9f;
    }

    public void SetDarkColor()
    {
        if (directionalLight == null) return;

        directionalLight.color = new Color(0f, 0f, 0f); // cool dim tone
        directionalLight.intensity = 0.25f; // darker environment
    }

    public void SetBrightColor()
    {
        if (directionalLight == null) return;

        directionalLight.color = new Color(1f,1f,1f);
        directionalLight.intensity = 2.5f; // bright environment
    }
}
