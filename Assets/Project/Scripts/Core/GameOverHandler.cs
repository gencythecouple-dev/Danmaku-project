using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverHandler : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Key restartKey = Key.R;

    private bool isGameOver;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (playerHealth == null) Debug.LogError("GameOverHandler: Player Health is not assigned.", this);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerHealth != null) playerHealth.GameOver += OnGameOver;
    }

    private void OnDisable()
    {
        if (playerHealth != null) playerHealth.GameOver -= OnGameOver;
    }

    private void Update()
    {
        if (!isGameOver) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard[restartKey].wasPressedThisFrame) Restart();
    }

    private void OnGameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over");
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    private void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}