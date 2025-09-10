using UnityEngine;

public class PipeSpawner : MonoBehaviour
{

    public GameObject pipePrefab;
    public float spawnRate = 3f;
    public float heightOffset = 1f;
    public UIManger uiManger;

    void Start()
    {
        InvokeRepeating("SpawnPipe", 0f, spawnRate);
    }

    void SpawnPipe()
    {
        if (!uiManger.gameStarted) return;
        float yPos = Random.Range(-heightOffset, heightOffset);
        Instantiate(pipePrefab, new Vector3(transform.position.x, yPos, 0), Quaternion.identity);
    }
}
