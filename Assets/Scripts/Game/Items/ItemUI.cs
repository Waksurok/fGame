using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
public enum ItemOpened {Closed, Opened}
public class ItemUI : ItemInterface
{
    [SerializeField] private GameObject itemPage;
    [SerializeField] private GameObject playerInventoryPage;
    [SerializeField] private ItemSlotUI itemSlotUIPrefab;
    [SerializeField] private Transform playerInventoryContainer;
    [SerializeField] private Transform otherInventoryContainer_item;
    [SerializeField] private Transform otherInventoryContainer_player;
    private Inventory currentOwn;
    private Inventory currentOther;
    [SerializeField] private TMP_Text windowTitleName;
    private ItemOpened state = ItemOpened.Closed;
    public override void OpenItem(Inventory own, Inventory other, string _windowTitleName)
    {
        if(state == ItemOpened.Opened) return;
        if(MenuSettings.pause) return;
        currentOther = other;
        currentOwn = own;
        Time.timeScale = 0f;
        if(currentOther != null) currentOther.OnChanged += Refresh;
        if(currentOwn != null) currentOwn.OnChanged += Refresh;
        if (_windowTitleName != null) windowTitleName.text = _windowTitleName;
        state = ItemOpened.Opened;
        OnInteractWithItem?.Invoke(state);
        PlayerMovement.canMove = false;

        if (currentOther == null)
        {
            OpenInventory();
        }
        else if (currentOwn != null && currentOther != null)
        {
            OpenItemWithInventory();
        }
    }
    public void CloseItem()
    {
        if (state == ItemOpened.Closed) return;
        state = ItemOpened.Closed;
        if(currentOther != null) currentOther.OnChanged -= Refresh;
        if(currentOwn != null) currentOwn.OnChanged -= Refresh;
        currentOther = null;
        currentOwn = null;
        Time.timeScale = 1f;
        OnInteractWithItem?.Invoke(state);
        PlayerMovement.canMove = true;
        itemPage.SetActive(false);
        playerInventoryPage.SetActive(false);
    }
    private void Refresh()
    {
        if(currentOther == null) Fill(playerInventoryContainer, currentOwn, null);
        else
        {
            Fill(otherInventoryContainer_player, currentOwn, item => Transfer(item, currentOwn, currentOther));
            Fill(otherInventoryContainer_item, currentOther, item => Transfer(item, currentOther, currentOwn));
        }
    }
    private void Fill(Transform container, Inventory source, Action<ItemData> onClick)
    {
        for (int i = 0; i < container.childCount; i++)
        {
            Destroy(container.GetChild(i).gameObject);
        }
        foreach(KeyValuePair<ItemData, int> slot in source.items)
        {
            ItemSlotUI newSlot = Instantiate(itemSlotUIPrefab, container);
                newSlot.Setup(slot.Key, slot.Value, onClick);
        }
    }
    private void OpenInventory()
    {
        Refresh();
        playerInventoryPage.SetActive(true);
    }
    private void OpenItemWithInventory()
    {
        Refresh();
        itemPage.SetActive(true);
    }
    private void Transfer(ItemData item, Inventory from, Inventory to)
    {
        if (!from.TryRemove(item)) return;

        if(!to.TryAdd(item))
            from.TryAdd(item);
    }
}
