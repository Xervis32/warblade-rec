using System.Collections;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [SerializeField] private LevelData[] levels;
    [SerializeField] private PathManager pathManager;
    [SerializeField] private FormationManager formationManager;
    [SerializeField] private Transform enemyParent;

    private int currentLevelIndex;
    private int aliveEnemies;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    [ContextMenu("Start Game")]
    public void StartGame()
    {
        currentLevelIndex = 0;
        StartCoroutine(StartNextLevel());
    }

    private IEnumerator StartNextLevel()
    {
        yield return new WaitForSeconds(3f);
        yield return StartCoroutine(PlayLevel(levels[currentLevelIndex]));
        currentLevelIndex++;
    }

    private IEnumerator PlayLevel(LevelData level)
    {
        if (level == null)
        {
            yield break;
        }

        yield return StartCoroutine(UIManager.Instance.ShowLevelText(level.levelName));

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
        Transform path = pathManager.GetPath(entry.pathSide, entry.pathIndex);
        Transform formationSlot = formationManager.GetFormationSlot(entry.formationSide, entry.row, entry.column);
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
            RegisterEnemy();
        }
        else
        {
            Debug.LogError("Spawned object does not have an Enemy component.");
            Destroy(enemyObj);
        }
    }

    public void RegisterEnemy()
    {
        aliveEnemies++;
    }

    public void UnregisterEnemy()
    {
        aliveEnemies--;
        if (aliveEnemies <= 0)
        {
            StartCoroutine(StartNextLevel());
        }
    }
}
