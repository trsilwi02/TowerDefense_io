using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private int castleHealth;
    [SerializeField] private GameObject gameoverPanel;
    [SerializeField] private GameObject previewPanel;
    [SerializeField] private GameObject marketPanel;

    private EnemyWaveManager enemyWaveManager;
    private EnemyPathFinding enemyPathFinding;
    //private Collider2D collider2D;

    private void Start()
    {
        Time.timeScale = 0f;
        //collider2D = GetComponent<Collider2D>();
        gameoverPanel.SetActive(false);
        enemyWaveManager =  FindAnyObjectByType<EnemyWaveManager>();
        enemyPathFinding = FindAnyObjectByType<EnemyPathFinding>();
    }

    public void OnDamageCastle(int amout)
    {
        castleHealth -= amout;
        enemyWaveManager.enemyAlive--;
        if (castleHealth <= 0 )
        {
            OnGameOver();
        }
    }

    private void Update()
    {
        
    }

    private void OnGameOver()
    {
        gameoverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Replay()
    {
        Time.timeScale = 1f; // Khôi phục thời gian game
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Tải lại scene hiện tại
    }

    public void NextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        // Kiểm tra nếu còn scene tiếp theo
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            Resources.UnloadUnusedAssets();
            SceneManager.LoadScene(nextIndex);
            Debug.Log("level: " +  nextIndex);
        }
        else
        {
            Debug.Log("No more levels!");
            SceneManager.LoadScene("Main menu");
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f; // Khôi phục thời gian game
        SceneManager.LoadScene("Main menu"); // Tải scene tên "menu"
    }

    public void GamePreviewOff()
    {
        marketPanel.SetActive(true);
        previewPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
