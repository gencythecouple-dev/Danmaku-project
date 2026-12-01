using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ScoreKeeper : MonoBehaviour
{
    private long score;
    private int graze;

    public static ScoreKeeper Current { get; private set; }

    public event Action<long> ScoreChanged;
    public event Action<int> GrazeChanged;

    public long Score => score;
    public int Graze => graze;

    private void Awake()
    {
        Current = this;
    }

    private void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    public void Add(int points)
    {
        if (points <= 0) return;

        score += points;
        ScoreChanged?.Invoke(score);
    }

    public void AddGraze(int points)
    {
        graze++;
        GrazeChanged?.Invoke(graze);
        Add(points);
    }
}