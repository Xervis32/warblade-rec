using UnityEngine;

public class PathManager : MonoBehaviour
{
    [SerializeField] private Transform[] leftPaths;
    [SerializeField] private Transform[] rightPaths;

    public Transform GetPath(SpawnSide side, int index)
    {
        Transform[] selectedPathsSide = null;

        switch (side)
        {
            case SpawnSide.Left:
                selectedPathsSide = leftPaths;
                break;

            case SpawnSide.Right:
                selectedPathsSide = rightPaths;
                break;
        }

        if (selectedPathsSide == null)
        {
            return null;
        }

        if (index < 0 || index >= selectedPathsSide.Length)
        {
            return null;
        }
        return selectedPathsSide[index];
    }
}
