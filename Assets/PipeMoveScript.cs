using UnityEngine;
using UnityEngine.InputSystem.Controls;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5;
    public float deadZone ;
    public BirdScript bird;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bird = GameObject.FindGameObjectWithTag("Player").GetComponent<BirdScript>();
    }

    // Update is called once per frame
    void Update()

    {
        if (bird.birdIsAlive && bird.isGameStart)
        {
            transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
        }
        if(transform.position.x < deadZone)
        {
            Debug.Log("Pipe deleted!");
            Destroy(gameObject);
        }
    }
}
