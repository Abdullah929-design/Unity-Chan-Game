using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiamondScript : MonoBehaviour
{
    private AudioSource play;

    void Start()
    {
        play = GetComponent<AudioSource>();
    }

    void Update()
    {
        transform.Rotate(0, 0.9f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        
        if (other.CompareTag("Player"))
        {
            ScoreManager.instance.AddScore(1);
            StartCoroutine(CollectItem());
        }
    }

    private IEnumerator CollectItem()
    {
        
        GetComponent<Collider>().enabled = false;

        
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer renderer in renderers)
        {
            renderer.enabled = false;
        }

        
        play.Play();

        
        yield return new WaitForSeconds(play.clip.length);

        
        Destroy(gameObject);
    }
}