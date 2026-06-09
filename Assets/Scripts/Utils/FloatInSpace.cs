using UnityEngine;

public class FloatInSpace : MonoBehaviour
{

    void Update()
    {
        float moveY = Random.Range(0.002f, 0.008f);
        transform.position += new Vector3(0, -moveY);
        if (transform.position.y < -5.5f)
        {
            Destroy(gameObject);
        }
    }
}
