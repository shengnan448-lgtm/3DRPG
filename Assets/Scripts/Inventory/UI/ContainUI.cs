using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainUI : MonoBehaviour
{
    public SlotHolder[] slotHolders;
    public void Refresh_SlotHolder()
    {
        for (int i = 0; i < slotHolders.Length; i++)
        {
            slotHolders[i].Index = i;
            slotHolders[i].SetUpSlotUI();
        }
    }
}
