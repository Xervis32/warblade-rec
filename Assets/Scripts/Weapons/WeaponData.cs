using UnityEngine;

[CreateAssetMenu(menuName = "Weapoons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public int damage;
    public GameObject projectilePrefab;
}
