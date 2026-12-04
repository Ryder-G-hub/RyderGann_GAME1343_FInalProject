using UnityEngine;

public class BarrrelPrefab : MonoBehaviour
{

    public bool barrelHasScored = false; 
    public int scoreGiven = 100;
    public float lifetime = 80;

    public float DestroyDelay = .3f; 

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void OnPlayerOver()
    {
        if (barrelHasScored) { return;  }

        barrelHasScored = true;
        EndlessBarrelsManager.Instance.AddScore(scoreGiven);
        // Play sound here

        Destroy(gameObject, DestroyDelay); 


    }

    public void OnRemoveFromWorld()
    {
        // Play sound here

        Destroy(gameObject, DestroyDelay);


    }

}
