using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Key pauseKey = Key.Escape;

    private bool paused;

    private void Awake()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard[pauseKey].wasPressedThisFrame) return;

        if (paused) Resume();
        else Pause();
    }

    private void OnDisable()
    {
        if (!paused) return;

        paused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    public void Pause()
    {
        if (paused || Time.timeScale <= 0f) return;

        paused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!paused) return;

        paused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        if (pausePanel != null) pausePanel.SetActive(false);
    }
}