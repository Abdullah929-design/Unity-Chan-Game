using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using TMPro;

public class EnemyScript : MonoBehaviour
{
    public NavMeshAgent agent;
    public GameObject player;
    public float killingdistance = 1.5f;
    public GameObject gameover;
    public TextMeshProUGUI timer;

    private bool isDead = false;

    void Update()
    {
        if (isDead) return;

        agent.destination = player.transform.position;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance <= killingdistance)
        {
            isDead = true;
            StartCoroutine(PlayerDied());
        }
    }

    IEnumerator PlayerDied()
    {
        player.SetActive(false);
        gameover.SetActive(true);

        for (int i = 5; i > 0; i--)
        {
            timer.text = "Returning to Main Menu in " + i + "...";
            yield return new WaitForSeconds(1f);
        }

        SceneManager.LoadScene("StartMenu");
    }
}