using System.Collections;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private GameObject destroyEffectPrefab;
    [SerializeField] private GameObject bulletPrefab;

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
        shootTimer = Random.Range(3f, 15f);
    }

    private void Shoot()
    {
        //AudioManager.Instance.PlaySound(AudioManager.Instance.shoot);
        Instantiate(bulletPrefab, new Vector2(transform.position.x, transform.position.y - 0.5f), Quaternion.Euler(new Vector3(0, 0, -180)));
        shootInterval = Random.Range(3f, 15f);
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
        Instantiate(destroyEffectPrefab, transform.position, transform.rotation);
        Destroy(gameObject);
        LevelManager.Instance.UnregisterEnemy();
    }

    private void MoveAlongPath()
    {
        Transform target = path.GetChild(currentPoint);
        
        Vector2 direction = target.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 360f * Time.deltaTime);
        transform.position = Vector2.MoveTowards(transform.position, target.position, 3f * Time.deltaTime);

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
            transform.position = Vector2.MoveTowards(transform.position, formationSlot.position, 3f * Time.deltaTime);
            transform.rotation = formationSlot.rotation;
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
