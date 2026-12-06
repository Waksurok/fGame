using System;
using UnityEngine;
public enum ItemOpened {Closed, Opened}
public class ItemUI : ItemInterface
{
    [SerializeField] private GameObject itemPage;
    [SerializeField] private ItemSlotUI itemSlotUIPrefab;
    [SerializeField] private Transform container;
    private ItemOpened state = ItemOpened.Closed;
    public override void OpenItem(ItemData[] items)
    {
        state = ItemOpened.Opened;
        OnInteractWithItem?.Invoke(state);
        PlayerMovement.canMove = false;
        for (int i = 0; i < container.childCount; i++)
        {
            Destroy(container.GetChild(i).gameObject);
        }
        foreach (ItemData slot in items)
        {
            ItemSlotUI newSlot = Instantiate(itemSlotUIPrefab, container);
            newSlot.Setup(slot);
        }
        itemPage.SetActive(true);
    }
    public void CloseItem()
    {
        state = ItemOpened.Closed;
        OnInteractWithItem?.Invoke(state);
        PlayerMovement.canMove = true;
        itemPage.SetActive(false);
    }
}
