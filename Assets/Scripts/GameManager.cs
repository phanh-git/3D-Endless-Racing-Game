using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Audio;

public class GameManager : MonoBehaviour
{
    public GameObject restartButton;      // Nút Restart
    public TextMeshProUGUI scoreText;     // Text hiển thị điểm
    public AudioSource MusicPlayer;       // Gắn nhạc nền vào đây
    public GameObject winPanel;         // Panel hiện khi thắng

    private int score = 0;                // Biến điểm
    private bool isGameOver = false;      // Trạng thái game

    void Start()
    {
        // Ẩn nút Restart khi bắt đầu
        restartButton.SetActive(false);

        // Reset điểm và bắt đầu tăng điểm theo thời gian
        score = 0;
        scoreText.text = "Score: 0";
        InvokeRepeating("IncreaseScore", 1f, 1f);
    }

    void IncreaseScore()
    {
        score++;
        scoreText.text = "Score: " + score;
    }

    public void GameOver()
    {
        Time.timeScale = 0f; // Dừng game
        restartButton.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // Reset time
        SceneManager.LoadScene("GameScene");
    }
    
    public void WinGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (MusicPlayer != null) MusicPlayer.Stop();

        Time.timeScale = 0f;
        if (winPanel != null) winPanel.SetActive(true); // Hiện Panel Win

        Invoke("BackToMainMenu", 2f);
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit(); // Thoát game khi build
    }
}
