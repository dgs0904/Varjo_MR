using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextGrow : MonoBehaviour
{
    [HideInInspector] public CanvasShifter csObject;
    [SerializeField] GameObject bgGameObject;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] int delay = 5;


    public void RunCoroutine()
    {
        Debug.Log("Atleast method was called.");
        if (bgGameObject.activeSelf)
        {
            StartCoroutine(MakeTxtVisible(delay));
            Debug.Log("Called The Coroutine.");
        }
    }
    private IEnumerator MakeTxtVisible(int delay)
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("Wait Over");
        text.fontSize = 36;
    }
}
