using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelData[] levels;
    [SerializeField] private PathManager pathManager;
    [SerializeField] private FormationManager formationManager;
    [SerializeField] private Transform enemyParent;

    private int currentLevelIndex;

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        currentLevelIndex = 0;
        StartCoroutine(PlayLevels());
    }

    private IEnumerator PlayLevels()
    {
        while (currentLevelIndex < levels.Length)
        {
            yield return StartCoroutine(PlayLevel(levels[currentLevelIndex]));
            currentLevelIndex++;

            yield return new WaitForSeconds(3f); // Delay between levels
        }
    }

    private IEnumerator PlayLevel(LevelData level)
    {
        if (level == null)
        {
            yield break;
        }

        foreach (WaveData wave in level.waves)
        {
            if (wave == null)
            {
                continue;
            }

            yield return new WaitForSeconds(wave.waveStartDelay);

            foreach (EnemySpawnEntry entry in wave.enemies)
            {
                yield return new WaitForSeconds(entry.spawnDelay);
                SpawnEnemy(entry);
            }
        }
    }

    private void SpawnEnemy(EnemySpawnEntry entry)
    {
        if (entry.enemyPrefab == null)
        {
            Debug.LogError("Enemy prefab is null in spawn entry.");
            return;
        }
        Transform path = pathManager.GetPath(entry.side, entry.pathIndex);
        Transform formationSlot = formationManager.GetFormationSlot(entry.side, entry.row, entry.column);
        if (path == null || formationSlot == null)
        {
            Debug.LogError("Invalid path or formation slot index in spawn entry.");
            return;
        }
        GameObject enemyObj = Instantiate(entry.enemyPrefab, enemyParent);
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.Initialize(path, formationSlot);
        }
        else
        {
            Debug.LogError("Spawned object does not have an Enemy component.");
            Destroy(enemyObj);
        }
    }
}
