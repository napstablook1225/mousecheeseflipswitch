using TMPro;
using System;
using UnityEngine;
using UnityEngine.UIElements;

public class timeManager : MonoBehaviour
{
    public TextMeshProUGUI time;
    private float finalTime = 0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        finalTime = (float)Math.Round(puzzleLogicScript.timervalue, 2); 

        time.text = finalTime.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
