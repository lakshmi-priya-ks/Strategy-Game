using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Turn System")]
    public bool playerTurn = true;

    [Header("Resources")]
    public int gold = 100;

    [Header("Score")]
    public int score = 0;

    [Header("UI")]
    public TextMeshProUGUI turnText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI scoreText;

    [Header("References")]
    public EnemyAI[] enemies;

    public GameObject playerPrefab;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        // Only allow controls during player turn
        if (playerTurn)
        {
            // End Turn
            if (Input.GetKeyDown(KeyCode.Space))
            {
                StartCoroutine(EnemyTurn());
            }

            // Spawn Unit
            if (Input.GetKeyDown(KeyCode.B))
            {
                SpawnUnit();
            }
        }
    }

    IEnumerator EnemyTurn()
    {
        // Switch to enemy turn
        playerTurn = false;

        UpdateUI();

        // Delay so enemy turn text is visible
        yield return new WaitForSeconds(1f);

        // Find all enemies
        enemies = FindObjectsByType<EnemyAI>(
            FindObjectsSortMode.None
        );

        // Enemy actions
        foreach (EnemyAI enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.TakeTurn();
            }
        }

        // Give gold every round
        gold += 20;

        // Back to player turn
        playerTurn = true;

        // Reset all player turns
        PlayerUnit[] players =
            FindObjectsByType<PlayerUnit>(
                FindObjectsSortMode.None
            );

        foreach (PlayerUnit player in players)
        {
            player.ResetTurn();
        }

        UpdateUI();
    }

    void SpawnUnit()
    {
        int unitCost = 50;

        // Enough gold?
        if (gold >= unitCost)
        {
            gold -= unitCost;

            // Random spawn position
            Vector3 spawnPosition =
                new Vector3(
                    Random.Range(0, 2),
                    1,
                    Random.Range(0, 2)
                );

            Instantiate(
                playerPrefab,
                spawnPosition,
                Quaternion.identity
            );

            Debug.Log("New Unit Spawned");

            UpdateUI();
        }
        else
        {
            Debug.Log("Not Enough Gold");
        }
    }

    // Increase score
    public void AddScore(int amount)
    {
        score += amount;

        UpdateUI();
    }

    void UpdateUI()
    {
        // Turn text
        if (turnText != null)
        {
            if (playerTurn)
            {
                turnText.text = "PLAYER TURN";
            }
            else
            {
                turnText.text = "ENEMY TURN";
            }
        }

        // Gold text
        if (goldText != null)
        {
            goldText.text = "Gold: " + gold;
        }

        // Score text
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}