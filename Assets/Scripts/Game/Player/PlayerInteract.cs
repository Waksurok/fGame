using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private InputAction interactAction;
    private List<Interactable> current = new List<Interactable>();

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
        if (interactable != null && !current.Contains(interactable)) current.Add(interactable);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Interactable interactable = other.GetComponentInParent<Interactable>();
        if (interactable != null && current.Contains(interactable)) current.Remove(interactable);
    }

    private void Update()
    {
        if (current.Count > 0 && interactAction.WasPressedThisFrame() && Time.timeScale != 0 && !DialogueUI.isDialogueOpened)
        {
            Interactable nearest = current[0];
            foreach (var item in current)
            {
                current.RemoveAll(i => i == null);
                if (Vector2.Distance(transform.position, item.gameObject.transform.position) <= Vector2.Distance(transform.position, nearest.gameObject.transform.position))
                {
                    nearest = item;
                }    
            }
            nearest.Interact();
        }
    }
    public void RemoveHit(Interactable i)
    {
        current.Remove(i);
    }
}