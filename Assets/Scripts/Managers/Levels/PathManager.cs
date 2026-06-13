using UnityEngine;

public class PathManager : MonoBehaviour
{
    [SerializeField] private Transform[] paths;

    public Transform GetPath(int index)
    {
        if (index < 0 || index >= paths.Length)
        {
            Debug.LogError($"Path index {index} is out of bounds.");
            return null;
        }
        return paths[index];
    }
}
