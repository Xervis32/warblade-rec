using UnityEngine;

public class Money100 : MonoBehaviour, Pickup
{
    private void OnTriggerEnter2D()
    {
        Collect();
    }

    public void Collect()
    {
        PlayerController.Instance.AddMoney(100);
        Destroy(gameObject);
    }
}
