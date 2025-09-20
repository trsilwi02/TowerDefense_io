using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
public class EnemyPathFinding : MonoBehaviour
{
    private Pathfinding pathfinding;
    [Header("Kích thước Grid")]
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private float cellSize;
    [Header("Tọa độ tìm đường")]
    [SerializeField] private Vector2Int startCoords;
    [SerializeField] private Vector2Int endCoords;
    [Header("Vị trí cho đi")]
    [SerializeField] private List<Vector2Int> availableCells = new List<Vector2Int>();
    private List<PathNode> currentPath; // lưu path hiện tại

    [Header("Ô được phép xây dựng")]
    [SerializeField] private List<Vector2Int> buildableCells = new List<Vector2Int>();

    public List<Vector2Int> SharedBuildableCells;  // Biến static để chia sẻ

    private HashSet<Enemy> processedEnemies = new HashSet<Enemy>();
    private float checkInterval = 1f; // khoảng thời gian giữa mỗi lần kiểm tra
    private float timer;

    //private int count = 0;

    private void Awake()
    {
        SharedBuildableCells = buildableCells;
    }

    private void Start()
    {
        pathfinding = new Pathfinding(width, height, cellSize, Vector3.zero);

        // Đánh dấu các ô bị chặn
        foreach (var pos in availableCells)
        {
            if (pathfinding.GetGrid().IsPositionValid(pos.x, pos.y))
                pathfinding.GetGrid().GetGridObject(pos.x, pos.y).isWalkable = true;
        }
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = checkInterval;
            FindEnemies();
            Debug.Log("dang tim enemy");
        }
    }

    private void FindEnemies()
    {
        // Lấy tất cả các GameObject có tag là "Enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
        {
            Debug.Log("Không tìm thấy đối tượng Enemy!");
        }
        else
        {
            // Tìm đường cho tất cả các enemy
            foreach (GameObject enemyObject in enemies)
            {
                Enemy enemy = enemyObject.GetComponent<Enemy>();
                if (enemy != null && enemy.findedPath == false)
                {
                    FindPathWithEnemy(enemy);
                }
                else
                {
                    Debug.Log("Không tìm thấy component Enemy trên đối tượng!");
                }
            }
            Debug.Log("da tim thay enemy");
        }
    }

    public void FindPathWithEnemy(Enemy enemy)
    {
        if (pathfinding == null)
        {
            Debug.LogWarning("Pathfinding chưa được khởi tạo!");
        }
        currentPath = pathfinding.FindPath(startCoords.x, startCoords.y, endCoords.x, endCoords.y);
        if (currentPath != null)
        {
            Debug.Log("Đường đi tìm được:");
            enemy.SetPath(currentPath);
            enemy.findedPath = true;
        }
        else
        {
            Debug.LogWarning("Không tìm thấy đường đi!");
        }
    }

//    //để hiện lưới trên màn ( có thể ẩn đi để build)
//    private void OnDrawGizmos()
//    {
//        if (pathfinding == null || pathfinding.GetGrid() == null) return;
//#if UNITY_EDITOR
//        for (int x = 0; x < pathfinding.GetGrid().GetWidth(); x++)
//        {
//            for (int y = 0; y < pathfinding.GetGrid().GetHeight(); y++)
//            {
//                PathNode node = pathfinding.GetGrid().GetGridObject(x, y);
//                Vector3 worldPos = pathfinding.GetGrid().GetWorldPosition(x, y) + new Vector3(cellSize, cellSize) * 0.5f;
//                // Vẽ ô vuông
//                Gizmos.color = node.isWalkable ? Color.white : Color.red;
//                Gizmos.DrawWireCube(worldPos, Vector3.one * cellSize);
//                // Vẽ số 0 hoặc 1
//                string label = node.isWalkable ? "0" : "1";
//                Handles.Label(worldPos, label);
//            }
//        }
//        // Vẽ đường tìm được
//        if (currentPath != null)
//        {
//            for (int i = 0; i < currentPath.Count - 1; i++)
//            {
//                Vector3 startPos = pathfinding.GetGrid().GetWorldPosition(currentPath[i].x, currentPath[i].y) + new Vector3(cellSize, cellSize) * 0.5f;
//                Vector3 endPos = pathfinding.GetGrid().GetWorldPosition(currentPath[i + 1].x, currentPath[i + 1].y) + new Vector3(cellSize, cellSize) * 0.5f;
//                Gizmos.color = Color.green;
//                Gizmos.DrawLine(startPos, endPos);
//            }
//        }
//#endif
//    }


}