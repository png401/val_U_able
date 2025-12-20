using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [Header("UI")]
    public Image iconImage;          // 아이콘 표시
    //public TMP_Text countText;       // 개수 표시(없으면 null로 둬도 됨)
    public Text countText;

    public void Set(ItemData data, int count = 1)
    {
        if (data == null)
        {
            iconImage.enabled = false;
            if (countText != null) countText.text = "";
            return;
        }

        iconImage.sprite = data.icon;     // ItemData에 icon 필드가 있어야 함
        iconImage.enabled = true;

        if (countText != null)
            countText.text = (count > 1) ? count.ToString() : "";
    }
}
