using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupItem : MonoBehaviour
{
    [SerializeField] private ItemData itemData;

    private bool picked;
    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (picked) return;
        if (!other.CompareTag("Player")) return;
        if (itemData == null) return;

        var inv = other.GetComponentInParent<InventoryManager>();
        if (inv == null) return;

        picked = true;
        if (col) col.enabled = false;

        if (inv.AddItem(itemData))
        {
            Destroy(gameObject);
        }
        else
        {
            picked = false;
            if (col) col.enabled = true;
        }
    }
}
