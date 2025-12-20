using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [SerializeField]
    public ItemData itemData;

    bool picked;               // ⭐ 중복 방지
    Collider2D col;
    Item item;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        item = GetComponent<Item>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        Debug.Log($"[PickupItem] ENTER itemObj={gameObject.name} id={gameObject.GetInstanceID()} compId={GetInstanceID()} other={other.name} frame={Time.frameCount}");
        if (picked) return;
        if (!other.CompareTag("Player")) return;

        var inv = other.GetComponentInParent<InventoryManager>();
        if (inv == null) return;
        if (item == null || item.data == null) return;

        picked = true;
        if (col) col.enabled = false;

        if (inv.AddItem(item.data))
            Destroy(gameObject);
        else
        {
            picked = false;
            if (col) col.enabled = true;
        }
    }
}
