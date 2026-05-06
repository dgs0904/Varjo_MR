using UnityEngine;
using System.Collections.Generic;
using static BgAppear;

public class CanvasShifter : MonoBehaviour
{
    public List<GameObject> Cards;
    private BgAppear bgAp;
    [HideInInspector]public int currentCanvasPanelIndex = 0;


    public void NextCard()
    {
        if (currentCanvasPanelIndex == (Cards.Count - 1))
            return; 
        Cards[currentCanvasPanelIndex].SetActive(false);
        currentCanvasPanelIndex++;
        Cards[currentCanvasPanelIndex].SetActive(true);
    }
    public void PreviousCard()
    {
        if (currentCanvasPanelIndex == 0) return;
        Cards[currentCanvasPanelIndex].SetActive(false);
        currentCanvasPanelIndex--;
        Cards[currentCanvasPanelIndex].SetActive(true);
    }
}
