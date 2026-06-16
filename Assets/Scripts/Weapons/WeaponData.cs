using UnityEngine;

[CreateAssetMenu(menuName = "Weapoons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;

    public PlayerProjectile projectilePrefab;

    public int damage = 1;
    public float speed = 2f;
    public float fireRate = 0.1f;
    public int projectilesPerShot = 1;

    public float[] angleOffsets;
}
