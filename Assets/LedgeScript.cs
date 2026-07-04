using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LedgeScript : MonoBehaviour
{
    
    public GameObject player;
    public GameObject ledge;
    public GameObject cam;

    private void OnTriggerEnter(Collider other)
    {
        player.transform.parent = ledge.transform;
        cam.transform.parent = ledge.transform;

    }

    private void OnTriggerExit(Collider other)
    {
        player.transform.parent = null;
        cam.transform.parent = null;         
    }

}
