using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum ProjectileType
{
    Arrow,
    Slow,
    Magic
}

public class Projectile : MonoBehaviour
{
    public static Projectile Create(Vector3 position, Enemy enemy, Transform arrowPrefab, ProjectileType type)
    {
        Transform projectileTransform = Instantiate(arrowPrefab, position, Quaternion.identity);
        Projectile projectile = projectileTransform.GetComponent<Projectile>();
        projectile.projectileType = type;
        projectile.SetTarget(enemy);
        return projectile;
    }

    [SerializeField] private int damage;
    private Enemy targetEnemy;
    private Vector3 lastMoveDir;
    public float timeToDie;
    public float moveSpeed = 20f;

    public ProjectileType projectileType;

    // Update is called once per frame
    void Update()
    {
        Vector3 moveDir;
        if (targetEnemy != null)
        {
            moveDir = (targetEnemy.transform.position - transform.position).normalized;
            lastMoveDir = moveDir;
        }
        else
        {
            moveDir = lastMoveDir;
        }

        transform.eulerAngles = new Vector3(0, 0, Mathf.Atan2(moveDir.y, moveDir.x) * Mathf.Rad2Deg);
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        timeToDie -= Time.deltaTime;
        if (timeToDie < 0)
        {
            Destroy(gameObject);
        }
    }


    private void SetTarget(Enemy targetEnemy)
    {
        this.targetEnemy = targetEnemy;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponent<Enemy>();
        if (enemy != null)
        {
            switch (projectileType)
            {
                case ProjectileType.Arrow:
                    enemy.GetComponent<HealthSystem>().Damage(damage);
                    break;

                case ProjectileType.Slow:
                    enemy.GetComponent<HealthSystem>().Damage(damage);
                    enemy.ApplySlow(0.5f, 2f); // 50% tốc độ trong 2 giây
                    enemy.GetComponent<HealthSystem>().Damage(damage);
                    break;

                case ProjectileType.Magic:
                    enemy.GetComponent<HealthSystem>().DamageOverTime(damage/2, 5, 1f); // 1 sát thương, 5 lần, mỗi 1s
                    break;
            }
            Destroy(gameObject);
        }
    }
}
