using UnityEngine;

public class Enemy : Entity
{

    [SerializeField] private ObjectPooler bulletPool;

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

    public override void Die()
    {
        //score =+ points;
        randomDrop.Drop();
        base.Die();
    }

    private void EnterIdle()
    {
        endPosition = transform.position;
        idle = true;
    }
}
