using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DisplaySellRpice : MonoBehaviour
{
    public static List<TextMeshPro> Texts = new List<TextMeshPro>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Texts.Add(GetComponent<TextMeshPro>());
    }
}
