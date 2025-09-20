using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject directionPanel;

    private void Start()
    {
        directionPanel.SetActive(false); // Ẩn panel hướng dẫn lúc đầu
    }

    // Gọi khi bấm nút Play
    public void ShowDirection()
    {
        directionPanel.SetActive(true);
    }

    public void UnshowDirection()
    {
        directionPanel.SetActive(false);
    }

    // Gọi khi bấm nút "Start Game" trong panel hướng dẫn
    public void StartGame()
    {
        SceneManager.LoadScene("Level 1"); // Tải scene tên "lv1"
    }
}
