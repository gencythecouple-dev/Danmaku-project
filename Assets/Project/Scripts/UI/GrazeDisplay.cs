using TMPro;
using UnityEngine;

public class GrazeDisplay : MonoBehaviour
{
    [SerializeField] private ScoreKeeper scoreKeeper;
    [SerializeField] private TMP_Text text;
    [SerializeField] private string prefix = "Graze: ";

    private void Awake()
    {
        if (text == null) text = GetComponent<TMP_Text>();
        if (scoreKeeper == null) Debug.LogError("GrazeDisplay: Score Keeper is not assigned.", this);
        if (text == null) Debug.LogError("GrazeDisplay: Text is not assigned.", this);
    }

    private void OnEnable()
    {
        if (scoreKeeper != null) scoreKeeper.GrazeChanged += Refresh;
    }

    private void Start()
    {
        if (scoreKeeper != null) Refresh(scoreKeeper.Graze);
    }

    private void OnDisable()
    {
        if (scoreKeeper != null) scoreKeeper.GrazeChanged -= Refresh;
    }

    private void Refresh(int graze)
    {
        if (text != null) text.text = prefix + graze;
    }
}