using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    public int score = 0;
    public Text scoreText;
    public Text gameWin;
    public TextMeshProUGUI timer;
    public GameObject retrybutton;
    public GameObject menubutton;


    void Awake()
    {
        instance = this;
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;

        if (score == 12) 
        {
            TimerScript.instance.timerRunning = false;
            gameWin.gameObject.SetActive(true);
            retrybutton.gameObject.SetActive(true);
            menubutton.gameObject.SetActive(true);
            StartCoroutine(ReturnToMenu());

        }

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