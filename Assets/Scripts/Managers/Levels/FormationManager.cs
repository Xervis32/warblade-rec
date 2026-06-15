using UnityEngine;

public class FormationManager : MonoBehaviour
{
    [SerializeField] private Transform leftSlotsRoot;
    [SerializeField] private Transform rightSlotsRoot;

    public Transform GetFormationSlot(SpawnSide side, int row, int column)
    {
        Transform selectedSlotsSide = null;

        switch (side)
        {
            case SpawnSide.Left:
                selectedSlotsSide = leftSlotsRoot;
                break;

            case SpawnSide.Right:
                selectedSlotsSide = rightSlotsRoot;
                break;
        }

        if (selectedSlotsSide == null)
        {
            return null;
        }

        if (row < 0 || row >= selectedSlotsSide.childCount)
        {
            return null;
        }

        Transform selectedRow = selectedSlotsSide.GetChild(row);

        if (column < 0 || column >= selectedRow.childCount)
        {
            return null;
        }

        return selectedRow.GetChild(column);
        
    }
}
