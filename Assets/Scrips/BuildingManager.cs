using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    [Header("Dữ liệu xây dựng")]
    private BuildingType buildingType;
    [SerializeField] private BuildingList buildingList;

    [Header("Thông tin lưới")]
    public float cellSize = 1f;
    private HashSet<Vector2Int> buildableSet;

    [Header("Tiền ban đầu")]
    public int money;
    [SerializeField] private TextMeshProUGUI moneyText;

    private Camera mainCamera;
    private UI ui;

    public static BuildingManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        mainCamera = Camera.main;

        buildingList = Resources.Load<BuildingList>(typeof(BuildingList).Name);
        buildingType = buildingList.buildingList[0];

        // Lấy danh sách từ EnemyPathFinding
        EnemyPathFinding pathfinding = FindAnyObjectByType<EnemyPathFinding>();
        if (pathfinding != null)
        {
            buildableSet = new HashSet<Vector2Int>(pathfinding.SharedBuildableCells);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy EnemyPathFinding!");
            buildableSet = new HashSet<Vector2Int>();
        }
    }

    private void Update()
    {
        moneyText.text = money.ToString();
        if (Input.GetMouseButtonDown(0) && buildingType != null && money >= buildingType.cash)
        {
            Vector2 mouseWorldPos = GetMouseWorldPosition();
            Vector2Int gridPos = WorldToGrid(mouseWorldPos);

            if (buildableSet.Contains(gridPos))
            {
                Vector3 spawnPos = GridToWorld(gridPos);
                Instantiate(buildingType.prefabs, spawnPos, Quaternion.identity);
                buildableSet.Remove(gridPos);
                money -= buildingType.cash;
                Debug.Log($"Đã xây tại ô {gridPos}");
            }
            else
            {
                Debug.Log("Không thể xây ở đây!");
            }
        }
    }

    private Vector2Int WorldToGrid(Vector2 worldPos)
    {
        Vector2 localPos = worldPos - (Vector2)transform.position;
        int x = Mathf.FloorToInt(localPos.x / cellSize);
        int y = Mathf.FloorToInt(localPos.y / cellSize);
        return new Vector2Int(x, y);
    }

    private Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(gridPos.x + 0.5f, gridPos.y + 0.5f, 0f) * cellSize + transform.position;
    }

    private Vector2 GetMouseWorldPosition()
    {
        Vector3 mouseWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        return new Vector2(mouseWorld.x, mouseWorld.y);
    }

    public void PickDamageTower()
    {
        buildingType = buildingList.buildingList[0];
    }

    public void PickSlowTower()
    {
        buildingType = buildingList.buildingList[1];
    }

    public void PickMagicTower()
    {
        buildingType = buildingList.buildingList[2];
    }

    public void DontPickBuilding()
    {
        buildingType = null;
    }
}
