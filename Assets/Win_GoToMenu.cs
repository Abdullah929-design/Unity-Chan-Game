using UnityEngine;
using UnityEngine.SceneManagement;

public class Win_GoToMenu : MonoBehaviour
{
    public void OnWinButtonClick()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartMenu");
    }
}