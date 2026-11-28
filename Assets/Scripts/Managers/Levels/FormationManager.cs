using UnityEngine;

public class FormationManager : MonoBehaviour
{
    [SerializeField] private Transform leftSlotsRoot;
    [SerializeField] private Transform rightSlotsRoot;

    public Transform GetFormationSlot(FormationSide side, int row, int column)
    {
        Transform selectedSlotsSide = null;

        switch (side)
        {
            case FormationSide.Left:
                selectedSlotsSide = leftSlotsRoot;
                break;

            case FormationSide.Right:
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
