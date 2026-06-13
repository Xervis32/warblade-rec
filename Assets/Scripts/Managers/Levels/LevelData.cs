using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Data", fileName = "LevelData")]
public class LevelData : ScriptableObject
{
    public string levelName;
    public WaveData[] waves;
    [Min(0f)]
    public float levelStartDelay = 1f;
}