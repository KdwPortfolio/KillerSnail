using System.Collections.Generic;
using UnityEngine;

public enum ItemType { Salt, Coffee, Alcohol, Kill}

public class ItemManager : MonoBehaviour
{
    public static ItemManager instance;

    Dictionary<ItemType, int> useCounts = new Dictionary<ItemType, int>();
    static readonly float[] resistance = { 1f, 0.6f, 0.3f, 0.1f };

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    public float GetResistance(ItemType item)
    {
        int count = useCounts.TryGetValue(item, out int cnt) ? cnt : 0;
        int index = Mathf.Min(count, resistance.Length - 1);
        return resistance[index];
    }

    public void AddResistance(ItemType item)
    {
        useCounts[item] = useCounts.TryGetValue(item, out int cnt) ? cnt + 1 : 1;
    }
}
