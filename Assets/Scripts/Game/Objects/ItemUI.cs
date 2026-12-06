using UnityEngine;

public class ItemUI : MonoBehaviour, ItemInterface
{
    [SerializeField] private GameObject objectPage;
    public void OpenItem(ItemData[] item)
    {
        objectPage.SetActive(true);
    }
    public void CloseItem()
    {
        objectPage.SetActive(false);
    }
}
