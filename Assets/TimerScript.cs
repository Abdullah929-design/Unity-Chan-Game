using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class TimerScript : MonoBehaviour
{
    public float timeRemaining = 50f;   
    public Text timerText;              
    public bool timerRunning = true;
    public Text game;
    public static TimerScript instance;
    public TextMeshProUGUI timer;

    private void Awake() 
    {
        instance = this;
    }

    private void Start()
    {
        game.gameObject.SetActive(false);
        
    }
    void Update()
    {
        if (timerRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                DisplayTime(timeRemaining);
            }
            else
            {
                timeRemaining = 0;
                timerRunning = false;
                timerText.text = "Time Up!";
                game.gameObject.SetActive(true);
                StartCoroutine(ReturnToMenu());

            }
        }
    }

    void DisplayTime(float timeToDisplay)
    {
        int seconds = Mathf.FloorToInt(timeToDisplay);
        timerText.text = "Time: " + seconds.ToString();
    }

    IEnumerator ReturnToMenu()
    {
        Time.timeScale = 1f;

        for (int i = 5; i > 0; i--)
        {
            timer.text = "Returning to Main Menu in " + i + "...";
            yield return new WaitForSeconds(1f);
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene("StartMenu");
    }
}