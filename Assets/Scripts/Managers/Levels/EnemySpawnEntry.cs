using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject enemyPrefab;
    [Min(0)]
    public int pathIndex;
    [Min(0)]
    public int formationSlotIndex;
    [Min(0f)]
    public float spawnDelay;
}