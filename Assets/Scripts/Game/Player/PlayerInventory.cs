using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    private InputAction openInventoryButton;

    void Awake()
    {
        openInventoryButton = new InputAction("OpenInventory", InputActionType.Button);
        openInventoryButton.AddBinding("<Keyboard>/tab");
    }
    void OnEnable()
    {
        openInventoryButton.Enable();
    }
    void OnDisable()
    {
        openInventoryButton.Disable();
    }

    void Update()
    {
        if (openInventoryButton.WasPressedThisFrame())
        {
            Consts.itemUi.OpenItem(GameState.Instance.inventory, null, null);
        }
    }
}
