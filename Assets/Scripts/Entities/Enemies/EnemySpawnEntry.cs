using UnityEngine;

[System.Serializable]
public class EnemySpawnEntry
{
    public GameObject enemyPrefab;
    

    [Header("Path")]
    public SpawnSide pathSide;
    public int pathIndex;

    [Header("Formation")]
    public FormationSide formationSide;
    public int row;
    public int column;

    [Header("Spawn Timing")]
    public float spawnDelay;
}