using TMPro;
using UnityEngine;

public class ScoreDisplay : MonoBehaviour
{
    [SerializeField] private ScoreKeeper scoreKeeper;
    [SerializeField] private TMP_Text text;
    [SerializeField] private string prefix = "Score: ";
    [SerializeField, Range(1, 12)] private int digits = 9;

    private void Awake()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        if (scoreKeeper == null) Debug.LogError("ScoreDisplay: Score Keeper is not assigned.", this);
        if (text == null) Debug.LogError("ScoreDisplay: Text is not assigned.", this);
    }

    private void OnEnable()
    {
        if (scoreKeeper != null) scoreKeeper.ScoreChanged += Refresh;
    }

    private void Start()
    {
        if (scoreKeeper != null) Refresh(scoreKeeper.Score);
    }

    private void OnDisable()
    {
        if (scoreKeeper != null) scoreKeeper.ScoreChanged -= Refresh;
    }

    private void Refresh(long score)
    {
        if (text != null) text.text = prefix + score.ToString("D" + digits);
    }
}