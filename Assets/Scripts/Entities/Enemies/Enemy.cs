using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private ObjectPooler destroyEffectPool;
    [SerializeField] private ObjectPooler bulletPool;

    [SerializeField] protected int maxHp;
    [SerializeField] protected int hp;
    private float shootInterval;
    private float shootTimer;
    private bool idle = true;
    public int points;
    
    private Vector3 endPosition;

    protected RandomDrop randomDrop;

    protected override void Awake()
    {
        base.Awake();
        randomDrop = GetComponent<RandomDrop>();
    }

    protected override void Start()
    {
        shootTimer = Random.Range(1f, 10f); ;
        EnterIdle();
    }

    protected override void Update()
    {
        if (idle)
        {
            transform.position = endPosition + Vector3.right * Mathf.Sin(Time.time * 6) * 0.05f;
        }
        
        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }
        else
        {
            Shoot();

        }
    }

    private void Shoot()
    {
        //AudioManager.Instance.PlaySound(AudioManager.Instance.shoot);
        GameObject bullet = bulletPool.GetPooledObject();
        bullet.transform.position = new Vector2(transform.position.x, transform.position.y -0.5f);
        bullet.SetActive(true);
        shootInterval = Random.Range(0.5f, 10f);
        shootTimer = shootInterval;
    }

    public virtual void TakeDamage(int damage)
    {
        hp -= damage;
        //AudioManager.Instance.PlaySound(hitSound);
        if (hp > 0)
        {
            entityVfx.PlayOnDamageVfx();
        }
        else
        {
            Die();
        }
    }

    public virtual void Die()
    {
        //AudioManager.Instance.PlaySound(destroySound);
        ScoreManager.Instance.AddScore(points);
        randomDrop.Drop();
        GameObject destroyEffect = destroyEffectPool.GetPooledObject();
        destroyEffect.transform.position = transform.position;
        destroyEffect.transform.rotation = transform.rotation;
        destroyEffect.SetActive(true);
        Destroy(gameObject);
    }

    private void EnterIdle()
    {
        endPosition = transform.position;
        idle = true;
    }
}
