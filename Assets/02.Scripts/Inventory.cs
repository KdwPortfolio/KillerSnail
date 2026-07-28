using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    Dictionary<ItemType, int> counts = new Dictionary<ItemType, int>();

    [SerializeField] int maxHoldPerItem = 3;

    public bool isHaving(ItemType item) => counts.TryGetValue(item, out int cnt) && cnt > 0;

    public bool ItemAdd(ItemType item)
    {
        int cnt = counts.TryGetValue(item, out int c) ? c : 0;

        if (cnt >= maxHoldPerItem)
            return false;

        counts[item] = cnt + 1;
        return true;
    }

    public void ItemUse(ItemType item)
    {
        if (isHaving(item)) counts[item]--;
    }
}
