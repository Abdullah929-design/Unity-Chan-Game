using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerFall : MonoBehaviour
{
    public GameObject gameovertext;
    public TMPro.TextMeshProUGUI countdownText; 

    private bool isGameOver = false;

    void Update()
    {
        if (transform.position.y < -5 && !isGameOver)
        {
            isGameOver = true;
            StartCoroutine(GameOver());
        }
    }

    IEnumerator GameOver()
    {
        gameovertext.SetActive(true);

        for (int i = 5; i > 0; i--)
        {
            countdownText.text = "Returning to Main Menu in " + i + "...";
            yield return new WaitForSeconds(1f);
        }

        SceneManager.LoadScene("StartMenu");
    }
}