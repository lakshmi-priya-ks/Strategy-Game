using UnityEngine;

public class PlayerUnit : MonoBehaviour
{
    [Header("Player Stats")]
    public int health = 100;

    [Header("Selection")]
    public bool selected = true;

    [Header("Turn Actions")]
    public bool hasMoved = false;
    public bool hasAttacked = false;

    void Update()
    {
        // Stop during enemy turn
        if (!GameManager.instance.playerTurn)
        {
            return;
        }

        // Controls only if selected
        if (selected)
        {
            HandleMovement();
            HandleAttack();
        }
    }

    void HandleMovement()
    {
        // Already moved this turn
        if (hasMoved)
        {
            return;
        }

        Vector3 moveDirection = Vector3.zero;

        // WASD Controls
        if (Input.GetKeyDown(KeyCode.W))
        {
            moveDirection = Vector3.forward;
        }

        else if (Input.GetKeyDown(KeyCode.S))
        {
            moveDirection = Vector3.back;
        }

        else if (Input.GetKeyDown(KeyCode.A))
        {
            moveDirection = Vector3.left;
        }

        else if (Input.GetKeyDown(KeyCode.D))
        {
            moveDirection = Vector3.right;
        }

        // Arrow Keys
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            moveDirection = Vector3.forward;
        }

        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            moveDirection = Vector3.back;
        }

        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            moveDirection = Vector3.left;
        }

        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            moveDirection = Vector3.right;
        }

        // Move if valid direction chosen
        if (moveDirection != Vector3.zero)
        {
            Vector3 targetPosition =
                transform.position + moveDirection;

            // Keep inside grid
            targetPosition.x =
                Mathf.Clamp(targetPosition.x, 0, 5);

            targetPosition.z =
                Mathf.Clamp(targetPosition.z, 0, 5);

            transform.position = targetPosition;

            hasMoved = true;

            Debug.Log("Player Moved");
        }
    }

    void HandleAttack()
    {
        // Already attacked
        if (hasAttacked)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            Attack();

            hasAttacked = true;
        }
    }

    void Attack()
    {
        EnemyAI enemy =
            FindFirstObjectByType<EnemyAI>();

        if (enemy == null)
        {
            return;
        }

        Vector3 playerPos =
            transform.position;

        Vector3 enemyPos =
            enemy.transform.position;

        int playerX =
            Mathf.RoundToInt(playerPos.x);

        int playerZ =
            Mathf.RoundToInt(playerPos.z);

        int enemyX =
            Mathf.RoundToInt(enemyPos.x);

        int enemyZ =
            Mathf.RoundToInt(enemyPos.z);

        // Adjacent attack check
        bool adjacent =
            (Mathf.Abs(playerX - enemyX) == 1 &&
            playerZ == enemyZ)

            ||

            (Mathf.Abs(playerZ - enemyZ) == 1 &&
            playerX == enemyX);

        if (adjacent)
        {
            enemy.TakeDamage(25);

            Debug.Log("Enemy Hit");
        }
        else
        {
            Debug.Log("Enemy Not Adjacent");
        }
    }
    // Reset actions for next turn
    public void ResetTurn()
    {
        hasMoved = false;
        hasAttacked = false;
    }
}