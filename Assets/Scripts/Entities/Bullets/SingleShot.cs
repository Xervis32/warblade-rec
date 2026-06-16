//using UnityEngine;

//public class SingleShot : Projectile
//{
//    private Vector2 dir;
//    private float speed;
//    private int damage;

//    public override void Init(Vector2 direction, float speed, int damage)
//    {
//        this.dir = direction.normalized;
//        this.speed = speed;
//        this.damage = damage;
//    }

//    void Update()
//    {
//        transform.position +=  (Vector3)(dir * speed * Time.deltaTime);
//        if (transform.position.y > 5.5f)
//        {
//            gameObject.SetActive(false);
//        }
//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if (collision.gameObject.CompareTag("Enemy"))
//        {
//            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
//            if (enemy) enemy.TakeDamage(damage);
//            gameObject.SetActive(false);
//        }
//    }
//}
