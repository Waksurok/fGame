using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text titleName;

    public void Setup(ItemData item)
    {
        image.sprite = item.iconSprite;
        titleName.text = item.titleName;
    }
}
