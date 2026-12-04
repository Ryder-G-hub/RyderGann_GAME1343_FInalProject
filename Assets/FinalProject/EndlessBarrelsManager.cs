using UnityEngine;
using TMPro;

public class EndlessBarrelsManager : MonoBehaviour
{
    public static EndlessBarrelsManager Instance;
    public TextMeshProUGUI playerScorefield;
    public TextMeshProUGUI playerLivesfield;

    public GameObject gamePlayUI;
    public GameObject gameOverUI;
    int gameScore = 0;
    int playerLives = 3;


    private void Awake()
    {
        Instance = this;

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameScore = 0;
        playerLives = 3;
        gamePlayUI.SetActive(true);
        gameOverUI.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        playerScorefield.text = gameScore.ToString();
        playerLivesfield.text = playerLives.ToString();
    }

    public void AddScore(int value)
    {
        gameScore += value;
    }

    public void RemoveLife()
    { 
        playerLives--;
        CheckForGameOver(); 
    }

    public void CheckForGameOver()
    {
        if (playerLives == 0)
        {
            Debug.Log("GAme Over, MAn!");

            OnGameOver();


        }
    }

    public void OnGameOver()
    {
        gamePlayUI.SetActive(false);
        gameOverUI.SetActive(true);


        PlayerController.instance.IsActive = false;

        BarrelSpawner[] spawners = GameObject.FindObjectsByType<BarrelSpawner>(FindObjectsSortMode.None);
        foreach (BarrelSpawner spawn in spawners)
        {
            spawn.IsActive = false;
        }

        BarrrelPrefab[] barrels = GameObject.FindObjectsByType<BarrrelPrefab>(FindObjectsSortMode.None);
        foreach (BarrrelPrefab barrel in barrels)
        {
            barrel.OnRemoveFromWorld(); 
        }
    }
}
