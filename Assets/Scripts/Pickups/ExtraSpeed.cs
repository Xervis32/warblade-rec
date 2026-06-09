using UnityEngine;

public class ExtraSpeed : MonoBehaviour, Pickup
{
    private void OnTriggerEnter2D()
    {
        Collect();
    }

    public void Collect()
    {
        PlayerController.Instance.AddSpeed();
        Destroy(gameObject);
    }
}
