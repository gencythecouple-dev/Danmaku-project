using UnityEngine;

[CreateAssetMenu(menuName = "Danmaku/Formation Preset", fileName = "NewFormation")]
public class FormationPreset : ScriptableObject
{
    public Formation formation = new Formation();
}