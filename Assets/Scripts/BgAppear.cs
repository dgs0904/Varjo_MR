using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BgAppear : MonoBehaviour
{
    [HideInInspector] public CanvasShifter csObject;
    [SerializeField] Image bgImage;
    [SerializeField] GameObject bgGameObject;
    [SerializeField] int delay = 5;

    public void RunCoroutine()
    {
        Debug.Log("Atleast method was called.");
        if (bgGameObject.activeSelf)
        {
            StartCoroutine(MakeBgVisible(delay));
            Debug.Log("Called The Coroutine.");
        }
    }
    private IEnumerator MakeBgVisible(int delay)
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("Wait Over");
        float duration = 5f;
        float time = 0;
        while (time < duration)
        {
            time += Time.deltaTime;
            float alphaOfImage = Mathf.Lerp(0, 1, time / duration);
            bgImage.color = new Color(1, 1, 1, alphaOfImage);
            yield return null;
        }
    }
}
