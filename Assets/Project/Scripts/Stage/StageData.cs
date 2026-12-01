using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Danmaku/Stage Data", fileName = "Stage01")]
public class StageData : ScriptableObject
{
    public string stageName = "Stage 1";
    [Min(0f)] public float finishDelay = 8f;
    public List<StageEvent> events = new List<StageEvent>();
}

[System.Serializable]
public class StageEvent
{
    public string note;
    [Min(0f)] public float time;
    public FormationPreset preset;
    [Min(1)] public int repeatCount = 1;
    [Min(0.1f)] public float repeatInterval = 5f;
}