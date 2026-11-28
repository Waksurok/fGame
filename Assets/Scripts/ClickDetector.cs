using UnityEngine;
using UnityEngine.InputSystem;

public class ClickDetector : MonoBehaviour
{
    [SerializeField] Camera cam;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

            Collider2D hit = Physics2D.OverlapPoint(worldPos);
            if (hit != null && hit.TryGetComponent(out IInteractable target))
                target.Interact();
        }
    }
}

public interface IInteractable
{
    void Interact();
}