using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject Pipe;
    public float spawnRate = 2;
    public float timer = 0;
    public float heightOffset = 10;
    public BirdScript bird;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe(0);
    }

    // Update is called once per frame
    void Update()
    {
        if (bird.isGameStart && bird.birdIsAlive)
        {
            if (timer < spawnRate)
            {
                timer += Time.deltaTime;
            }
            else
            {
                    spawnPipe(0);
                    timer = 0;
            }
        }
    }
    void spawnPipe(int xpos)
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;
        Instantiate(Pipe, new Vector3(transform.position.x-xpos,Random.Range(lowestPoint,highestPoint),0), transform.rotation);
    }
}
