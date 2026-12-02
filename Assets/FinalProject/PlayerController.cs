using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public GameObject PlayerModel; 
    public float moveSpeed = 4f;
    public float gravity = -9.8f;
    public int inputNumber = 1;
    public int playerScore = 0;
    public int playerLives = 3;
    private bool isGrounded = true;

    public AudioSource source;

    public AudioClip clip_jump;

    public AudioClip clip_hit;

    
    public float jumpforce = 1000;

    public float BarrelViewDistance = 25f; 

    InputData data;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb  = GetComponent<Rigidbody>();
        source = gameObject.AddComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        data = InputPoller.reference.GetInput(inputNumber);

        MovePlayer(data.leftStick.x);
        JumpPlayer(data.leftStick.y);

        CheckForBarrelBelowUs();

       
    }

    public void MovePlayer(float value)
    {
        Vector3 movement = rb.linearVelocity;

        movement.x = value * moveSpeed;

        rb.linearVelocity = movement;


        // No Movement 
        if (value == 0) { return;  }
        
        // Facing up X X+  
        if (value > 0) { PlayerModel.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0)); }
        // Facing down X X-
        else { PlayerModel.transform.rotation = Quaternion.Euler(new Vector3(0, 180, 0));  }

        

    }
    public void JumpPlayer(float value)
    {
        if (value <= .75f) { return;  }
        if (!IsGrounded()) { return; }


        rb.AddForce(Vector3.up * jumpforce);
//        source.PlayOneShot(clip_jump);
    }

    public bool IsGrounded()
    {
        // stub code. 
        return true; 
    }

    public void CheckForBarrelBelowUs()
    {
        RaycastHit hit;

        // finish ray cast 
        // direction: Vector3.down 
        // postion : gameObject.transform.position
        // distance : BarrelViewDistance
        bool hashit = Physics.Raycast(gameObject.transform.position, Vector3.down, out hit, BarrelViewDistance); 

        if (hashit)
        {
            Debug.Log("hit: " + hit.collider.gameObject.name); 
            BarrrelPrefab bp = hit.collider.gameObject.GetComponentInParent<BarrrelPrefab>(); 
            if (bp)
            {
                Debug.Log("Found Barrel");
                bp.OnPlayerOver(); 
            }
            // check if it's a barrel 
        //    source.PlayOneShot(clip_hit);

        }
            

    }
}
