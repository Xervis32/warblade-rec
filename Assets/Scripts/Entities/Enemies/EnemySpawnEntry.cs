using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject enemyPrefab;
    
    public SpawnSide side;

    [Header("Path")]
    public int pathIndex;

    [Header("Formation")]
    public int row;
    public int column;

    [Header("Spawn Timing")]
    public float spawnDelay;
}