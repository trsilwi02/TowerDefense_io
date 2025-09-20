using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyWaveManager : MonoBehaviour
{
    public List<EnemyWave> waves; // Danh sách các wave
    public Transform spawnPoint;
    public float timeBetweenWaves; // Thời gian chờ giữa các wave

    private int currentWaveIndex = 0;
    [HideInInspector] public int enemyAlive = 0;

    private bool isSpawning = false;

    public TextMeshProUGUI waveText;
    public TextMeshProUGUI timerText;
    public GameObject winPanel; // UI Thắng
    private GameOverManager gameOverManager;

    private void Start()
    {
        gameOverManager = FindAnyObjectByType<GameOverManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isSpawning)
        {
            StartCoroutine(SpawnAllWaves());
        }

        // Kiểm tra thắng
        if (currentWaveIndex >= waves.Count && enemyAlive <= 0)
        {
            WinGame();
        }
    }

    private IEnumerator SpawnAllWaves()
    {
        isSpawning = true;

        for (int waveIndex = 0; waveIndex < waves.Count; waveIndex++)
        {
            EnemyWave currentWave = waves[waveIndex];
            currentWaveIndex = waveIndex + 1;
            waveText.text = $"Current Wave: {currentWaveIndex}";

            for (int i = 0; i < currentWave.spawnCount; i++)
            {
                Instantiate(currentWave.enemyPrefab, spawnPoint.position, Quaternion.identity);
                enemyAlive++;
                yield return new WaitForSeconds(currentWave.spawnInterval);
            }

            // Đếm ngược nếu chưa phải wave cuối
            if (waveIndex < waves.Count - 1)
            {
                float countDown = timeBetweenWaves;

                while (countDown > 0)
                {
                    timerText.text = $"Next wave in {Mathf.CeilToInt(countDown)} seconds...";
                    yield return new WaitForSeconds(1f);
                    countDown--;
                }

                timerText.text = "Wave starting!";
                yield return new WaitForSeconds(1f);
            }
        }

        isSpawning = false;
        Debug.Log("All waves completed.");
    }

    private void WinGame()
    {
        Time.timeScale = 0f;
        winPanel.SetActive(true);
    }
}

