using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text titleName;
    [SerializeField] private TMP_Text amount;
    [SerializeField] private Button button;

    public void Setup(ItemData item, int itemAmount, Action<ItemData> onClick)
    {
        image.sprite = item.iconSprite;
        titleName.text = item.titleName;
        amount.text = itemAmount.ToString();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick?.Invoke(item));
    }
}
