using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [Header("Assign")]
    public Image itemIcon;   // 슬롯 안의 아이콘 Image

    public void SetEmpty()
    {
        itemIcon.enabled = false;
        itemIcon.sprite = null;
    }

    public void SetItem(Sprite icon)
    {
        itemIcon.enabled = true;
        itemIcon.sprite = icon;
        itemIcon.preserveAspect = true;
    }

    public void Clear()
    {
        SetEmpty();
    }

    public void SetIcon(Sprite icon)
    {
        SetItem(icon);
    }
}
