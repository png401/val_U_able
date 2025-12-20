using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Item : MonoBehaviour
{
    public ItemData data;

    private void Reset()
    {
        // 실수 방지: 아이템은 트리거가 일반적
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // 인벤 매니저가 씬에 있어야 함
        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager.Instance가 씬에 없습니다!");
            return;
        }

        bool added = InventoryManager.Instance.AddItem(data);

        // 인벤에 들어갔을 때만 사라지게
        if (added)
        {
            Destroy(gameObject);
        }
        else
        {
            // 인벤이 꽉 찼으면 사라지지 않음
            Debug.Log("인벤토리가 가득 차서 아이템을 줍지 못했어요.");
        }
    }
}
