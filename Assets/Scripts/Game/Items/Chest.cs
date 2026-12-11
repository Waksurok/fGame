using UnityEngine;

public class Chest : Interactable
{
    private Animator _animator;
    public bool canInteract = true;
    private Animator animator
    {
        get
        {
            if(_animator == null) _animator = gameObject.GetComponent<Animator>();
            return _animator;
        }
    }
    [SerializeField] private Inventory inventory = new Inventory();
    void OnDisable()
    {
        if (Consts.itemUi != null) Consts.itemUi.OnInteractWithItem -= AnimatorControll;
    }

    protected override void OnInteract()
    {
        if (canInteract)
        {
            Consts.itemUi.OnInteractWithItem -= AnimatorControll;
            Consts.itemUi.OnInteractWithItem += AnimatorControll;
            Consts.itemUi.OpenItem(GameState.Instance.inventory, inventory, "Chest");
        }
    }
    private void AnimatorControll(ItemOpened state)
    {
        animator.SetBool("Opened", state == ItemOpened.Opened);
        if (state == ItemOpened.Closed) Consts.itemUi.OnInteractWithItem -= AnimatorControll;
        return;
    }
}
