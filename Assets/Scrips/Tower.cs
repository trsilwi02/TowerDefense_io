using UnityEngine;

public class Tower : MonoBehaviour
{
    [SerializeField] private ProjectileType projectileType;
    [SerializeField] private Transform projectilePrefab; // Thêm dòng này!
    [SerializeField] private float targetMaxRadius = 2f;
    [SerializeField] private float shootTimerMax;
    private float shootTimer;
    private Enemy targetEnemy;

    private float lookForTargetTimer;
    private float lookForTargetTimeMax = .2f;

    private Vector3 projecttileSpawnPosition;

    private void Awake()
    {
        projecttileSpawnPosition = transform.Find("projectSpawnPosition").position;
    }

    private void Update()
    {
        HandleTargeting();
        HandleShooting();
    }

    private void HandleTargeting()
    {
        lookForTargetTimer -= Time.deltaTime;
        if (lookForTargetTimer < 0)
        {
            lookForTargetTimer += lookForTargetTimeMax;
            LookForTargets();
        }
    }

    private void HandleShooting()
    {
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f && targetEnemy != null) // Bắn nếu có mục tiêu
        {
            shootTimer = shootTimerMax; // Reset lại thời gian bắn
            Projectile.Create(projecttileSpawnPosition, targetEnemy, projectilePrefab, projectileType);
        }
    }

    private void LookForTargets()
    {
        Collider2D[] collider2DArray = Physics2D.OverlapCircleAll(transform.position, targetMaxRadius);

        Enemy closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D collider2D in collider2DArray)
        {
            Enemy enemy = collider2D.GetComponent<Enemy>();
            if (enemy != null)
            {
                float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);
                if (distanceToEnemy < closestDistance)
                {
                    closestEnemy = enemy;
                    closestDistance = distanceToEnemy;
                }
            }
        }

        // Set targetEnemy to the closest one
        targetEnemy = closestEnemy;
    }

}
