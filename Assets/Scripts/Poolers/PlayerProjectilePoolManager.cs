using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectilePoolManager : MonoBehaviour
{
    public static PlayerProjectilePoolManager Instance;

    [SerializeField] private int initialPoolSize = 5;
    public int ActiveBullets { get; private set; }

    private Dictionary<PlayerProjectile, List<PlayerProjectile>> pools = new Dictionary<PlayerProjectile, List<PlayerProjectile>>();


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

    public PlayerProjectile GetProjectile(PlayerProjectile prefab)
    {
        if (!pools.ContainsKey(prefab))
        {
            CreatePool(prefab);
        }
        List<PlayerProjectile> pool = pools[prefab];

        foreach (var projectile in pool)
        {
            if (!projectile.gameObject.activeSelf)
            {
                return projectile;
            }
        }

        PlayerProjectile newProjectile = Instantiate(prefab, transform);
        newProjectile.gameObject.SetActive(false);
        pool.Add(newProjectile);

        return newProjectile;
    }

    private void CreatePool(PlayerProjectile prefab)
    {
        List<PlayerProjectile> pool = new List<PlayerProjectile>();

        for (int i = 0; i < initialPoolSize; i++)
        {
            PlayerProjectile projectile = Instantiate(prefab, transform);
            projectile.gameObject.SetActive(false);
            pool.Add(projectile);
        }

        pools.Add(prefab, pool);
    }

    public void RegisterBullet()
    {
        ActiveBullets++;
    }

    public void UnregisterBullet()
    {
        ActiveBullets--;
    }
}

