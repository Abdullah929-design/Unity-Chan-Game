using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    public GameObject sphereCollectable;
    public GameObject diamondCollectable;

    public int numberOfSpawn = 10;

    void Start()
    {
        for (int i = 0; i < numberOfSpawn; i++)
        {
            Vector3 spawnPosition = new Vector3(
                Random.Range(-8f, 8f),
                1f,
                Random.Range(-8f, 8f)
            );

            int randomChoice = Random.Range(0, 2);

            if (randomChoice == 0)
            {
                Instantiate(sphereCollectable, spawnPosition, Quaternion.identity);
            }
            else
            {
                Instantiate(diamondCollectable, spawnPosition, Quaternion.identity);
            }
        }
    }
}