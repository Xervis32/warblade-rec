using NUnit.Framework;
using System;
using System.Collections;
using Unity.VisualScripting;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : Entity
{
    public static PlayerController Instance;

    private Animator playerAnimator;
    private PolygonCollider2D playerCollider;
    [SerializeField] private GameObject destroyEffect;
    [SerializeField] private PlayerProjectilePoolManager bulletManager;
    [SerializeField] private GameObject playerHitbox;

    [Header("Stats")]
    [SerializeField] private int lifes;
    [SerializeField] private float moveSpeed;
    public int bullets;
    public float bulletSpeed = 0f;
    public float extraTime = 1f;
    public int money = 0;
    private int maxLifes = 4;
    private int maxMoveSpeed = 8;
    private int maxBullets = 30;
    private int MaxBulletSpeed = 3;
    private int MaxExtraTime = 2;
    private int MaxMoney = 9990;

    public bool isDead = false;

    [Header("Shooting")]
    [SerializeField] private WeaponData currentWeapon;
    [SerializeField] private Transform firePoint;
    [SerializeField] private bool autoFireEnabled = false;

    private float nextShootTime;
    private bool isFireButtonHeld;
    private Coroutine shieldCoroutine;

    private Vector2 moveInput;


    protected override void Awake()
    {
        base.Awake();
        playerAnimator = GetComponent<Animator>();
        playerCollider = GetComponent<PolygonCollider2D>();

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

        if (isFireButtonHeld && autoFireEnabled)
        {
            Shoot();
        }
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
        if (isDead)
        {
            return;
        }

        isFireButtonHeld = value.isPressed;

        if (isFireButtonHeld && !autoFireEnabled)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (Time.time < nextShootTime)
        {
            return;
        }

        if (bulletManager.ActiveBullets >= bullets)
        {
            return;
        }

        nextShootTime = Time.time + currentWeapon.fireRate;

        //AudioManager.Instance.PlaySound(AudioManager.Instance.shoot);

        for (int i = 0; i < currentWeapon.angleOffsets.Length; i++)
        {
            PlayerProjectile projectile = bulletManager.GetProjectile(currentWeapon.projectilePrefab);

            float xOffset = 0;

            if (currentWeapon.angleOffsets.Length % 2 == 0)
            {
                xOffset = (i - (currentWeapon.angleOffsets.Length / 2 - 0.5f)) * 0.2f;
            }
            projectile.transform.position = firePoint.position;
            projectile.transform.position += new Vector3(xOffset, 0, 0);
            Vector2 dir = Quaternion.Euler(0, 0, currentWeapon.angleOffsets[i]) * Vector2.up;

            projectile.Init(dir, currentWeapon.speed + bulletSpeed, currentWeapon.damage);
            projectile.gameObject.SetActive(true);
        }
    }

    public void SetWeapon(WeaponData newWeapon)
    {
        currentWeapon = newWeapon;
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
    }

    public void AddMoney(int amount)
    {
        if (money + amount <= MaxMoney)
        {
            money += amount;
        }
        else
        {
            money = MaxMoney;
        }
    }

    public void RemoveMoney(int amount)
    {
        if (money - amount <= 0)
        {
            money = 0;

        }
        else
        {
            money -= amount;
        }
    }

    public void AddBulletSpeed()
    {
        if (bulletSpeed < MaxBulletSpeed)
        {
            bulletSpeed += 0.4f;
        }
        else
        {
            ScoreManager.Instance.AddScore(25000);
        }
    }

    public void RemoveBulletSpeed()
    {
        if (bulletSpeed > 0f)
        {
            bulletSpeed *= 0.8f;
        }
    }


    [ContextMenu("Activate Shield")]
    public void ActivateShield()
    {
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
        }
        
        shieldCoroutine = StartCoroutine(ShieldRoutine());
    }

    private IEnumerator ShieldRoutine()
    {
        playerHitbox.SetActive(false);
        yield return new WaitForSeconds(6f * extraTime);
        playerHitbox.SetActive(true);
    }
}