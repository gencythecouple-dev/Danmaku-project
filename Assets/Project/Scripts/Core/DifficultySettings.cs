using UnityEngine;

[DefaultExecutionOrder(-100)]
public class DifficultySettings : MonoBehaviour
{
    [SerializeField] private Difficulty difficulty = Difficulty.Normal;
    [SerializeField] private float[] lifeDropMultipliers = { 0.75f, 1f, 1.25f, 1.5f };
    [SerializeField] private float[] patternDensities = { 0.75f, 1f, 1.25f, 1.5f };

    private void Awake()
    {
        GameDifficulty.Level = difficulty;
        GameDifficulty.LifeDropMultiplier = Pick(lifeDropMultipliers);
        GameDifficulty.PatternDensity = Pick(patternDensities);
    }

    private float Pick(float[] table)
    {
        if (table == null || table.Length == 0) return 1f;

        int index = Mathf.Clamp((int)difficulty, 0, table.Length - 1);
        return table[index];
    }
}