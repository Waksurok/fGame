using UnityEngine;
using UnityEngine.InputSystem;

public class ClickDetector : MonoBehaviour
{
    [SerializeField] private Camera cam;
    private GameObject player => GameObject.FindWithTag("Player");
    [SerializeField] private LayerMask interactableMask = ~0;
    

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame && !DialogueUI.isDialogueOpened && Time.timeScale != 0)
        {
            Vector2 screenPos = Mouse.current.position.ReadValue();
            Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

            Collider2D hit = Physics2D.OverlapPoint(worldPos, interactableMask);
            if (hit != null && hit.TryGetComponent(out Interactable target))
            {
                if (Vector2.Distance(player.transform.position, hit.transform.position) <= GameState.Instance.reachDistance) 
                {
                    target.Interact();
                }
            }
        }
    }
}

