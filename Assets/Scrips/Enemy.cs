using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed; // Tốc độ di chuyển của enemy
    public int bonus;
    private float originalSpeed;
    [HideInInspector]public bool findedPath = false;
    private List<PathNode> path; // Danh sách các node tạo thành đường đi
    private int currentNodeIndex = 0; // Chỉ số của node hiện tại mà enemy đang di chuyển đến
    private HealthSystem healthSystem;
    private Coroutine slowCoroutine;
    private BuildingManager buildingManager;
    //private Collider2D collider2D;

    private float lookForTargetTimer;
    private float lookForTargetTimerMax = .2f;

    private void Start()
    {
        //collider2D = GetComponent<Collider2D>();
        originalSpeed = moveSpeed;
        // Đảm bảo rằng enemy không di chuyển khi chưa có đường đi
        path = new List<PathNode>();
        healthSystem = GetComponent<HealthSystem>();
        healthSystem.OnDead += HealthSystem_OnDead;
        if (buildingManager == null)
        {
            buildingManager = FindAnyObjectByType<BuildingManager>();
        }

        lookForTargetTimer = Random.Range(0f, lookForTargetTimerMax);
    }

    private void HealthSystem_OnDead(object sender, System.EventArgs e)
    {
        Debug.Log("Enemy has died"); // Kiểm tra xem sự kiện có được gọi không
        buildingManager.money += bonus;
        Destroy(gameObject);
    }

    void Update()
    {
        if (path != null && path.Count > 0 && findedPath)
        {
            MoveAlongPath();
        }else
        {
            Debug.Log("path null");
        }
    }

    public void SetPath(List<PathNode> newPath)
    {
        path = newPath;
        currentNodeIndex = 0; // Đặt lại chỉ số để bắt đầu di chuyển từ node đầu tiên
    }

    private void MoveAlongPath()
    {
        if (currentNodeIndex < path.Count)
        {
            // Lấy vị trí của node hiện tại
            PathNode targetNode = path[currentNodeIndex];
            Vector3 targetPosition = new Vector3(targetNode.x * 1f + 0.2f, targetNode.y * 1f + .5f, 0); // Chuyển từ (x, y) sang vị trí trong world
            Debug.Log("Target Position: " + targetPosition);

            // Di chuyển đến targetPosition
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

            // Kiểm tra nếu enemy đã đến vị trí của node hiện tại
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                currentNodeIndex++; // Tiến đến node tiếp theo trong đường đi
            }
        }
    }

    public void ApplySlow(float slowFactor, float duration)
    {
        if (slowCoroutine != null)
        {
            StopCoroutine(slowCoroutine);
            moveSpeed = originalSpeed; // Reset trước khi áp dụng lại
        }

        slowCoroutine = StartCoroutine(SlowEffect(slowFactor, duration));
    }

    private IEnumerator SlowEffect(float factor, float duration)
    {
        moveSpeed = originalSpeed * factor;
        yield return new WaitForSeconds(duration);
        moveSpeed = originalSpeed;
        slowCoroutine = null;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Castle"))
        {
            GameOverManager castleHealth = collision.GetComponent<GameOverManager>();
            if (castleHealth != null)
            {
                castleHealth.OnDamageCastle(1); // Gây 1 sát thương, có thể chỉnh thành biến
            }

            Destroy(gameObject); // Enemy tự huỷ sau khi va chạm
        }
    }
}
