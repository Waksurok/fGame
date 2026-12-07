using System;
using System.Collections.Generic;
using UnityEngine;
[Serializable]
public class Inventory
{
    [SerializeField]public Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();
    public event Action OnChanged;
    public bool TryAdd(ItemData item, int amount = 1)
    {
        if (amount <= 0) return false;
        if (items.ContainsKey(item))
        {
            items[item] += amount;
            OnChanged?.Invoke();
            return true;
        }
        else
        {
            items.Add(item, amount);
            OnChanged?.Invoke();
            return true;
        }
    }
    public bool TryRemove(ItemData item, int amount = 1)
    {
        if (amount <= 0) return false;
        if(!items.TryGetValue(item, out int _value) || _value < amount) return false;
        if (_value >= amount)
        {
            items[item] -= amount;
            if(items.ContainsKey(item) && items[item] == 0)
            {
                items.Remove(item);
            }
            OnChanged?.Invoke();
            return true;
        }
        return false;
    }
}
