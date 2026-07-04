using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class collectionsScript : MonoBehaviour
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
        ScoreManager.instance.AddScore(1);
        StartCoroutine(CollectItem());
    }

    private IEnumerator CollectItem()
    {
        
        GetComponent<Collider>().enabled = false;
        GetComponent<MeshRenderer>().enabled = false;
        
      
        play.Play();
        
        
        yield return new WaitForSeconds(play.clip.length);
        
        
        Destroy(gameObject);
        
    }
}