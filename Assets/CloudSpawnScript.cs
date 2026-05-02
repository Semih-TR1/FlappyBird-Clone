using UnityEngine;

public class CloudSpawnScript : MonoBehaviour
{
    public GameObject Cloud;
    public float spawnRate = 5;
    public float timer = 0;
    public BirdScript bird;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnCloud(0);
        spawnCloud(35);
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
                spawnCloud(35);
                timer = 0;
            }
        }
    }
    void spawnCloud(int xpos)
    {
        Instantiate(Cloud, new Vector3(transform.position.x+xpos,transform.position.y,1), Cloud.transform.rotation);
    }
}
