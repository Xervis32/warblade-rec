using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : Entity
{
    public static PlayerController Instance;

    private Animator playerAnimator;
    private CapsuleCollider2D playerCollider;
    [SerializeField] private GameObject destroyEffect;
    [SerializeField] private PlayerBulletsPool bulletPool;

    public bool isDead = false;

    [Header("Stats")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private int lifes;
    private int maxLifes = 4;
    public int bullets;
    public float bulletSpeed;
    private int maxMoveSpeed = 8;
    private int maxBullets = 30;

    private Vector2 moveInput;

    protected override void Awake()
    {
        base.Awake();
        playerAnimator = GetComponent<Animator>();
        playerCollider = GetComponent<CapsuleCollider2D>();
     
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
        if (isDead)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed;
        playerAnimator.SetFloat("xVelocity", rb.linearVelocity.x);
    }

    private void OnMove(InputValue value)
    {
        if (!isDead)
        { 
            moveInput = value.Get<Vector2>();
        }
    }

    private void OnFire(InputValue value)
    {
        if (!isDead)
        {
            if (value.isPressed)
            {
                Shoot();
            }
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

    public void TakeDamage(int damage)
    {
        //if (noArmor)
        RemoveLife();
        isDead = true;
        moveInput = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        spriteRenderer.enabled = false;
        playerCollider.enabled = false;
        Instantiate(destroyEffect, transform);
        //PlaySound;
        if (lifes <= 0)
        {
            GameManager.Instance.GameOver();
        } 
        else
        { 
            StartCoroutine(Respawn());
        }
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(2);

        RemoveSpeed();
        RemoveBullet(Convert.ToInt32(bullets * 0.15f));
        transform.position = new Vector3(0, -4.35f, 0);
        isDead = false;
        spriteRenderer.enabled = true;
        playerCollider.enabled = true;
    }

    public void AddLife()
    {
        if (lifes < maxLifes)
        {
            lifes += 1;
            //Zmiana UI
        }
        else
        {
            ScoreManager.Instance.AddScore(1000000);
        }
    }

    public void RemoveLife()
    {
        if (lifes > 0)
        {
            lifes -= 1;
            //Zmiana UI
        }
    }

    public void AddBullet()
    {
        if (bullets < maxBullets)
        {
            bullets += 1;
            bulletPool.CreateNewBullet();
        } 
        else
        {
            ScoreManager.Instance.AddScore(25000);
        }
    }

    public void RemoveBullet(int numberOfBullets)
    {
        if (bullets > 5)
        {
            bullets -= numberOfBullets;
            bulletPool.DestroyExistingBullet(numberOfBullets);
        } 
        else
        {
            return;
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
            ScoreManager.Instance.AddScore(25000);
        }
    }

    public void RemoveSpeed()
    {
        if (moveSpeed > 1.6f)
        {
            moveSpeed *= 0.8f;
        }
        else
        {
            return;
        }
    }
}