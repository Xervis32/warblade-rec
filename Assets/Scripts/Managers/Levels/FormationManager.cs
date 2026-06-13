using UnityEngine;

public class FormationManager : MonoBehaviour
{
    [SerializeField] private Transform[] formationSlots;

    public Transform GetFormationSlot(int index)
    {
        if (index < 0 || index >= formationSlots.Length)
        {
            Debug.LogError($"Formation slot index {index} is out of bounds.");
            return null;
        }
        return formationSlots[index];
    }
}
