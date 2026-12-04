using JetBrains.Annotations;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance; 

    public GameObject PlayerModel; 
    public float moveSpeed = 4f;
    public float gravity = -9.8f;
    public int inputNumber = 1;
    public int playerScore = 0;
    public int playerLives = 3;

    public float checkGroundDistance = 0.2f;

    public float jumpOverCheckDistance = 4.0f;

    bool jumpHeld = false;

    bool isGameOver = false;
    private bool isGrounded = true;

    public AudioSource source;

    public AudioClip clip_jump;

    public AudioClip clip_hit;

    
    public float jumpforce = 1000;

    public float BarrelViewDistance = 25f;

    public bool IsActive = true;

    bool JumpKeyPressed = false;
    public float JumpDelay = 1f; 

    InputData data;
    Rigidbody rb;


    private void Awake()
    {
        // lazy singleton
        instance = this; 
    }

    void Start()
    {
        rb  = GetComponent<Rigidbody>();
        source = gameObject.AddComponent<AudioSource>();
        IsActive = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsActive) { return;  }

        data = InputPoller.reference.GetInput(inputNumber);

        MovePlayer(data.leftStick.x);
        if (!JumpKeyPressed)
        {
            JumpPlayer(data.leftStick.y);
        }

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
        if (JumpKeyPressed) { return; }

        StartCoroutine(Cooldown());

        rb.AddForce(Vector3.up * jumpforce);
        SoundManager.self.PlayPlayerJump(); 
    }

   IEnumerator Cooldown()
    {
        Debug.Log("Press");
        JumpKeyPressed = true;
        yield return new WaitForSeconds(JumpDelay);
        //yield return new WaitForEndOfFrame();
        JumpKeyPressed = false;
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
            source.PlayOneShot(clip_hit);

        }
            

    }


 
}
