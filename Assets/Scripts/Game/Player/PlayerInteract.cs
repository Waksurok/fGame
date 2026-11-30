using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private InputAction interactAction;
    private Interactable current;

    private void Awake()
    {
        interactAction = new InputAction("Interact", InputActionType.Button);
        interactAction.AddBinding("<Keyboard>/e");
    }

    private void OnEnable() => interactAction.Enable();
    private void OnDisable() => interactAction.Disable();

    private void OnTriggerEnter2D(Collider2D other)
    {
        Interactable interactable = other.GetComponentInParent<Interactable>();
        if (interactable != null) current = interactable;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Interactable interactable = other.GetComponentInParent<Interactable>();
        if (interactable != null && interactable == current) current = null;
    }

    private void Update()
    {
        if (current != null && interactAction.WasPressedThisFrame() && Time.timeScale != 0 && !DialogueUI.isDialogueOpened && !BackgroundSettings.cantClick)
        {
            current.Interact();
        }
    }
}