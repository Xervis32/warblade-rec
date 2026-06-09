using UnityEngine;

public class ExtraBullet : MonoBehaviour, Pickup
{
    private void OnTriggerEnter2D()
    {
        Collect();
    }

    public void Collect()
    {
        PlayerController.Instance.AddBullet();
        Destroy(gameObject);
    }
}
