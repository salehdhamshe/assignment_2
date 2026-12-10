using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform enemySpawnPoint;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private string winMessage = "You Won";
    [SerializeField] private string loseMessage = "You Lose";

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (resultText == null)
        {
            Debug.LogError("GameManager: no result text assigned");
        }
    }

    void Start()
    {
        SpawnRandomEnemy();
    }

    private void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("GameManager: no enemy prefabs assigned");
            return;
        }
        if (enemySpawnPoint == null)
        {
            Debug.LogError("GameManager: no spawn point assigned");
            return;
        }

        int index = Random.Range(0, enemyPrefabs.Length);
        Instantiate(enemyPrefabs[index], enemySpawnPoint.position, Quaternion.identity);
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public void PlayerWon()
    {
        EndGame(winMessage);
    }

    public void LostPlayer()
    {
        EndGame(loseMessage);
    }

    private void EndGame(string message)
    {
         if (isGameOver)
          {
            return;
        }
         
        isGameOver = true;

        if (resultText == null)
        {
            return;
        }
        
        
        resultText.text = message;
        
        resultText.gameObject.SetActive(true);
    }
}