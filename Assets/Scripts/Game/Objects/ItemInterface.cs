using System;
using UnityEngine;

public class ItemInterface : MonoBehaviour
{
    public Action<ItemOpened> OnInteractWithItem;
    public virtual void OpenItem(ItemData[] item) {}
}
