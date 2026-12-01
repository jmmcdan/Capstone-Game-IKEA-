using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonBehavior : MonoBehaviour
{
    public Button button;

    void Start()
    {
        button.onClick.AddListener(StartGame);
    }
     void StartGame()
    {
        Debug.Log("You have clicked the button!");
    }
}
