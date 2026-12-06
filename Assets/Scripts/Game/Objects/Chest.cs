using UnityEngine;

public class Chest : Interactable
{
    private Animator _animator;
    private Animator animator
    {
        get
        {
            if(_animator == null) _animator = gameObject.GetComponent<Animator>();
            return _animator;
        }
    }
    private ItemInterface _itemUi;
    protected ItemInterface itemUi
    {
        get
        { 
            if (_itemUi == null)
                _itemUi = GameObject.FindWithTag("MainCanva").GetComponent<ItemInterface>();   
            return _itemUi;

        }
    }
    [SerializeField] private ItemData[] itemKeep;
    void OnDisable()
    {
        if (_itemUi != null) _itemUi.OnInteractWithItem -= AnimatorControll;
    }

    protected override void OnInteract()
    {
        itemUi.OnInteractWithItem += AnimatorControll;
        itemUi.OpenItem(itemKeep);
    }
    private void AnimatorControll(ItemOpened state)
    {
        animator.SetBool("Opened", state == ItemOpened.Opened);
        if (state == ItemOpened.Closed) itemUi.OnInteractWithItem -= AnimatorControll;
        return;
    }
}
