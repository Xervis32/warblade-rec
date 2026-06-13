using System.Collections;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private ObjectPooler destroyEffectPool;
    [SerializeField] private ObjectPooler bulletPool;

    [SerializeField] protected int maxHp;
    [SerializeField] protected int hp;
    private float shootInterval;
    private float shootTimer;
    public int points;

    private Transform path;
    private Transform formationSlot;

    private int currentPoint;
    private bool enteringFormation;
    private bool inFormation;

    protected RandomDrop randomDrop;

    protected override void Awake()
    {
        base.Awake();
        randomDrop = GetComponent<RandomDrop>();
    }

    protected override void Update()
    {
        if (enteringFormation)
        {
            MoveAlongPath();
        }
        else
        {
            FormationMovement();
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

    public void Initialize(Transform path, Transform formationSlot)
    {
        this.path = path;
        this.formationSlot = formationSlot;

        currentPoint = 0;
        enteringFormation = true;
        shootTimer = Random.Range(1f, 6f);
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

    private void MoveAlongPath()
    {
        Transform target = path.GetChild(currentPoint);
        transform.position = Vector2.MoveTowards(transform.position, target.position, 2f * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            currentPoint++;
            if (currentPoint >= path.childCount)
            {
                StartCoroutine(MoveToFormation());
            }
        }
    }

    private IEnumerator MoveToFormation()
    {
        enteringFormation = false;
        
        while(Vector2.Distance(transform.position, formationSlot.position) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, formationSlot.position, 2f * Time.deltaTime);
            yield return null;
        }

        transform.position = formationSlot.position;

        inFormation = true;
    }

    private void FormationMovement()
    {
        if (inFormation)
        {
            transform.position = formationSlot.position + Vector3.right * Mathf.Sin(Time.time * 6) * 0.05f;
        }
    }
}
