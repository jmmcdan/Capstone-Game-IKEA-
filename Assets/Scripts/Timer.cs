using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class Timer : MonoBehaviour
{
    private float timeLeft; // set ur desired game time
    private bool timerOn;
    [SerializeField] private int minutes;
    [SerializeField] private TMP_Text text;

    void Start()
    {
        timeLeft = minutes * 60;
    }

    public void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftShift))
        {
            timerOn = true;
        }
        if (timerOn)
        {
            timeLeft = timeLeft - Time.deltaTime;
            if (timeLeft <= 0)
            {
                GameOver();
            }
        }
        TimeSpan time = TimeSpan.FromSeconds(timeLeft);
        text.text = time.Minutes.ToString() + " : " + time.Seconds.ToString();
    }

    public void GameOver()
    {
        SceneManager.LoadScene(0);
    }
}
