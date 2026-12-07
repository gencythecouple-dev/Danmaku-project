using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Danmaku/Stage Data", fileName = "Stage01")]
public class StageData : ScriptableObject
{
    public string stageName = "Stage 1";
    [Min(0.1f)] public float paceScale = 1f;
    [Min(1f)] public float targetDuration = 225f;
    [Min(0f)] public float finishDelay = 8f;
    public List<StageEvent> events = new List<StageEvent>();

    [ContextMenu("Log Stage Length")]
    private void LogStageLength()
    {
        float lastBaseTime = 0f;
        int enemies = 0;

        foreach (StageEvent stageEvent in events)
        {
            int repeats = Mathf.Max(1, stageEvent.repeatCount);
            lastBaseTime = Mathf.Max(lastBaseTime, stageEvent.time + (repeats - 1) * stageEvent.repeatInterval);

            if (stageEvent.preset != null)
                enemies += repeats * Mathf.Clamp(stageEvent.preset.formation.count, 1, 4);
        }

        float lastSpawn = lastBaseTime * paceScale;
        float end = lastSpawn + finishDelay;
        float suggested = lastBaseTime > 0f ? (targetDuration - finishDelay) / lastBaseTime : 1f;

        Debug.Log(
            $"{stageName}: last spawn at {Format(lastSpawn)}, waves end at {Format(end)}, about {enemies} enemies. " +
            $"To end at {Format(targetDuration)}, set Pace Scale to {suggested:0.00}.", this);
    }

    private static string Format(float seconds)
    {
        int total = Mathf.RoundToInt(seconds);
        return $"{total / 60}:{total % 60:00}";
    }
}

[System.Serializable]
public class StageEvent
{
    public string note;
    [Min(0f)] public float time;
    public FormationPreset preset;
    [Min(1)] public int repeatCount = 1;
    [Min(0.1f)] public float repeatInterval = 5f;
    public bool waitForBossDefeat;
}