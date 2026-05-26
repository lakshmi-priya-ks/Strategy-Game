using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Stats")]
    public int health = 75;

    private bool isDead = false;

    public void TakeTurn()
    {
        // Stop if already destroyed
        if (isDead)
        {
            return;
        }

        PlayerUnit player =
            FindFirstObjectByType<PlayerUnit>();

        // No player found
        if (player == null)
        {
            return;
        }

        Vector3 enemyPos =
            transform.position;

        Vector3 playerPos =
            player.transform.position;

        // Round positions to grid
        int enemyX = Mathf.RoundToInt(enemyPos.x);
        int enemyZ = Mathf.RoundToInt(enemyPos.z);

        int playerX = Mathf.RoundToInt(playerPos.x);
        int playerZ = Mathf.RoundToInt(playerPos.z);

        // Same tile = game over
        if (enemyX == playerX &&
            enemyZ == playerZ)
        {
            Destroy(player.gameObject);

            Debug.Log("GAME OVER");

            return;
        }

        Vector3 moveDirection =
            Vector3.zero;

        // Horizontal movement priority
        if (Mathf.Abs(playerX - enemyX) >
            Mathf.Abs(playerZ - enemyZ))
        {
            moveDirection =
                new Vector3(
                    Mathf.Sign(playerX - enemyX),
                    0,
                    0
                );
        }
        else
        {
            moveDirection =
                new Vector3(
                    0,
                    0,
                    Mathf.Sign(playerZ - enemyZ)
                );
        }

        Vector3 targetPosition =
            transform.position + moveDirection;

        // Keep enemy inside grid
        targetPosition.x =
            Mathf.Clamp(targetPosition.x, 0, 5);

        targetPosition.z =
            Mathf.Clamp(targetPosition.z, 0, 5);

        // Snap exactly to grid
        targetPosition.x =
            Mathf.Round(targetPosition.x);

        targetPosition.z =
            Mathf.Round(targetPosition.z);

        transform.position = targetPosition;

        Debug.Log("Enemy Moved");
    }

    // Safe destroy function
    public void TakeDamage(int damage)
    {
        if (isDead)
        {
            return;
        }

        health -= damage;

        Debug.Log("Enemy Health: " + health);

        if (health <= 0)
        {
            isDead = true;

            GameManager.instance.AddScore(100);

            Destroy(gameObject);

            Debug.Log("YOU WIN");
        }
    }
}