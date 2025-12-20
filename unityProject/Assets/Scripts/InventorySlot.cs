using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public ItemData data;
    public int count;

    public InventorySlot(ItemData data, int count)
    {
        this.data = data;
        this.count = count;
    }
}
