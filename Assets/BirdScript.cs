using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool birdIsAlive = true;
    public bool isGameStart = false;
    public Animator Ground;
    public Animator birdAnimation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRigidbody.simulated = false;
        Ground.enabled = false;
        
        birdAnimation = GetComponent<Animator>();



        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();



    }

    // Update is called once per frame
    void Update()
    {

        if (!isGameStart && Input.GetKeyDown(KeyCode.Space))
        {
            logic.gameStart();
            myRigidbody.simulated = true;
            isGameStart = true;
            Ground.enabled = true; 
            
            
                // Animator Controller'ýnda bir "Flap" Trigger'ý oluþturmalýsýn
            

        }
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
            
            
                birdAnimation.SetTrigger("Flap"); // Animator Controller'ýnda bir "Flap" Trigger'ý oluþturmalýsýn
            
        }
        if (!birdIsAlive)
        {
            myRigidbody.simulated = false;
        }
       
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive = false;
        Ground.enabled = false;
    }
}
