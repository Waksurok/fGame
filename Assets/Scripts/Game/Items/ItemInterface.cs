using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemInterface : MonoBehaviour
{
    public Action<ItemOpened> OnInteractWithItem;
    public virtual void OpenItem(Inventory own, Inventory other, string _windowTitleName) {}
}
