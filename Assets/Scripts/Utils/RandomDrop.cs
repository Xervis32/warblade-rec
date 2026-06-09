using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DropEntry
{
    public GameObject prefab;
    [Range(0f, 100f)]
    public float chance;
}

public class RandomDrop : MonoBehaviour
{

    [SerializeField] private List<DropEntry> dropList = new List<DropEntry>();

    public void Drop()
    {
        float roll = Random.Range(0f, 100f);

        List<GameObject> possibleDrops = new List<GameObject>();

        foreach (DropEntry entry in dropList)
        {
            if (entry.prefab != null && entry.chance > roll)
            {
                possibleDrops.Add(entry.prefab);
            }
        }

        if (possibleDrops.Count == 0) return;

        GameObject selectedDrop = possibleDrops[Random.Range(0, possibleDrops.Count)];

        Instantiate(selectedDrop, transform.position, Quaternion.identity);
    }

}
