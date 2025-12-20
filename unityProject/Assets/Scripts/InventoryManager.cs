using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [Header("UI Slots")]
    [SerializeField] private InventorySlotUI[] uiSlots; // Slot1, Slot2, Slot3 드래그해서 넣기

    private InventorySlot[] slots;

    
    private void Awake()
    {
        slots = new InventorySlot[uiSlots.Length];
        RefreshUI();
    }

    public bool AddItem(ItemData data)
    {
        if (data == null) return false;

        //이미 있는 아이템이면 count 증가
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i].data == data)
            {
                slots[i].count++;
                RefreshUI();
                Debug.Log($"{data.name} 개수 증가 → {slots[i].count}");
                return true;
            }
        }

        //빈 슬롯에 새로 추가
        for(int i=0; i<slots.Length; i++)
        {
            if(slots[i]==null)
            {
                slots[i] = new InventorySlot(data, 1);
                RefreshUI();
                Debug.Log($"{data.name} 새 슬롯 추가 (slot {i})");
            return true;
            }
        }

        Debug.Log("인벤토리 가득 참");
        return false;
    }

    private void RefreshUI()
    {
        for (int i = 0; i < uiSlots.Length; i++)
        {
            if (slots[i] == null)
            uiSlots[i].Set(null);
        else
            uiSlots[i].Set(slots[i].data, slots[i].count);
        }
    }
}
