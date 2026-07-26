using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    Dictionary<ItemType, int> counts = new Dictionary<ItemType, int>();

    public bool isHaving(ItemType item) => counts.TryGetValue(item, out int cnt) && cnt > 0;

    public void ItemAdd(ItemType item)
    {
        counts[item] = counts.TryGetValue(item, out int cnt) ? cnt + 1 : 1;
    }

    public void ItemUse(ItemType item)
    {
        if (isHaving(item)) counts[item]--;
    }
}
