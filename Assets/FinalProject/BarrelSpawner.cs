using UnityEngine;
using UnityEngine.InputSystem;

public class BarrelSpawner : MonoBehaviour
{
    public GameObject barrelPrefab;
    public float spawnInterval = 3.0f;
    public bool spawnOnStart = true;
    public bool IsActive = true; 

    private float spawnTimer;


    void Start()
    {
       
        spawnTimer = spawnInterval;

        if (barrelPrefab)
        {
            barrelPrefab.SetActive(false);
        }

        if (spawnOnStart)
        {
            SpawnBarrel();
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (IsActive)
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <=0)
            {
                SpawnBarrel();
                spawnTimer = spawnInterval;
            }
        }
    }

    void SpawnBarrel()
    {
        if (!barrelPrefab)
        {
            return;
        }

        GameObject barrel = Instantiate(barrelPrefab, transform.position, barrelPrefab.transform.rotation);

        barrel.SetActive(true); 
        
    }
}
