using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : Entity
{
    public static PlayerController Instance;

    private Animator anim;
    [SerializeField] private PlayerBulletsPool bulletPool;

    [Header("Stats")]
    [SerializeField] private float moveSpeed;
    public int bullets;
    public float bulletSpeed;
    private int maxMoveSpeed = 8;
    private int maxBullets = 30;

    private Vector2 moveInput;

    protected override void Awake()
    {
        base.Awake();
        anim = GetComponent<Animator>();
     
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    protected override void Start()
    {

    }

    protected override void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed;
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        //AudioManager.Instance.PlaySound(AudioManager.Instance.shoot);
        if (bulletPool.GetPooledObject() != null)
        {
            GameObject bullet = bulletPool.GetPooledObject();
            bullet.transform.position = new Vector2(transform.position.x, -4);
            bullet.SetActive(true);
        }
    }

    public void AddBullet()
    {
        if (bullets < maxBullets)
        {
            bullets += 1;
            bulletPool.CreateNewBullet();
        } else
        {
            //score += 25000;
        }
    }

    public void AddSpeed()
    {
        if (moveSpeed < maxMoveSpeed)
        {
            moveSpeed += 0.2f;
        }
        else
        {
            //score += 25000;
        }
    }
}