using UnityEngine;

public class EnemyBullet : MonoBehaviour
{

    void Update()
    {
        transform.position += new Vector3(0f, -3f * Time.deltaTime);
        if (transform.position.y < -5.5f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        { 
            PlayerController.Instance.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}
