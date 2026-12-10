using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class StageClearHandler : MonoBehaviour
{
    [SerializeField] private StageRunner stageRunner;
    [SerializeField] private ScoreKeeper scoreKeeper;
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private SceneLoader sceneLoader;
    [SerializeField] private Key retryKey = Key.R;

    private bool cleared;

    private void Awake()
    {
        if (sceneLoader == null) sceneLoader = GetComponent<SceneLoader>();
        if (stageRunner == null) Debug.LogError("StageClearHandler: Stage Runner is not assigned.", this);
        if (panel != null) panel.SetActive(false);
    }

    private void OnEnable()
    {
        if (stageRunner != null) stageRunner.Completed += OnCompleted;
    }

    private void OnDisable()
    {
        if (stageRunner != null) stageRunner.Completed -= OnCompleted;
    }

    private void Update()
    {
        if (!cleared || sceneLoader == null) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard[retryKey].wasPressedThisFrame) sceneLoader.Reload();
    }

    private void OnCompleted()
    {
        cleared = true;

        if (scoreText != null && scoreKeeper != null)
            scoreText.text = "Score: " + scoreKeeper.Score.ToString("D9");

        Time.timeScale = 0f;
        if (panel != null) panel.SetActive(true);
    }
}