using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    [Header("Item Info")]
    public string itemID;

    public void PickUp()
    {
        Debug.Log(itemID + "을 획득했다!");

        // 인벤토리에 저장
        //Inventory.Instance.AddItem(itemID);

        // 맵에서 제거
        Destroy(gameObject);
    }
    /*
    [Header("Item Data")]
    public ItemData data;
    */
    private void Reset()
    {
        // 아이템은 보통 Trigger
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

}
