using System;
using System.Collections;
using Unity.VisualScripting;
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

    [Header("Stats")]
    [SerializeField] private int lifes;
    [SerializeField] private float moveSpeed;
    public int bullets;
    public float bulletSpeed;
    [SerializeField] private WeaponData currentWeapon;
    private int maxLifes = 4;
    private int maxMoveSpeed = 8;
    private int maxBullets = 30;

    public bool isDead = false;

    [Header("Shooting")]
    [SerializeField] private Transform firePoint;

    [SerializeField] private bool autoFireEnabled = false;

    private float nextShootTime;
    private bool isFireButtonHeld; 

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

            if (currentWeapon.projectilesPerShot % 2 == 0)
            {
                xOffset = (i - (currentWeapon.projectilesPerShot / 2 - 0.5f)) * 0.2f;
                Debug.Log(xOffset);
            }
            projectile.transform.position = firePoint.position;
            projectile.transform.position += new Vector3(xOffset, 0, 0);
            Vector2 dir = Quaternion.Euler(0, 0, currentWeapon.angleOffsets[i]) * Vector2.up;

            projectile.Init(dir, currentWeapon.speed + bulletSpeed, currentWeapon.damage);
            projectile.gameObject.SetActive(true);
        }

        //foreach (float angle in currentWeapon.angleOffsets)
        //{
        //    PlayerProjectile projectile = bulletManager.GetProjectile(currentWeapon.projectilePrefab);

        //    projectile.transform.position = firePoint.position;
        //    Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.up;

        //    projectile.Init(dir, currentWeapon.speed + bulletSpeed, currentWeapon.damage);
        //    projectile.gameObject.SetActive(true);
        //}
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
}