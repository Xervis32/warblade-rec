using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    private Vector2 dir;
    private float speed;
    private int damage;

    private void OnEnable()
    {
        PlayerProjectilePoolManager.Instance.RegisterBullet();
    }

    private void OnDisable()
    {
        PlayerProjectilePoolManager.Instance.UnregisterBullet();
    }

    public void Init(Vector2 direction, float speed, int damage)
    {
        dir = direction.normalized;
        this.speed = speed;
        this.damage = damage;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    void Update()
    {
        transform.position += (Vector3)(dir * speed * Time.deltaTime);

        if (transform.position.y > 5.5f)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Enemy>(out var enemy))
        {
            enemy.TakeDamage(damage);
            gameObject.SetActive(false);
        }
    }
}