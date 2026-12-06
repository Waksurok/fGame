using UnityEngine;

public class Chest : Interactable
{
    private ItemInterface _itemUi;
    protected ItemInterface itemUI
    {
        get
        { 
            if (_itemUi == null)
                _itemUi = GameObject.FindWithTag("MainCanva").GetComponent<ItemInterface>();   
            return _itemUi;

        }
    }
    [SerializeField] private ItemData[] itemKeep;

    protected override void OnInteract()
    {
        itemUI.OpenItem(itemKeep);
    }
}
