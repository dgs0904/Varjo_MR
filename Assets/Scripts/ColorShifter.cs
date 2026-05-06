using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;


public class ColorShifter : MonoBehaviour
{
    public TextMeshProUGUI chooseBTN;
    public void setColor(Color newColor)
    {
        /*GetComponent<MeshRenderer>().material.color = newColor;*/
        chooseBTN.color = newColor;
        Debug.Log(newColor);
    }
}
