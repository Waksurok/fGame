using UnityEngine;
using UnityEngine.InputSystem;

public class ContourLighting : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private LayerMask interactableMask = ~0;

    private Transform player;
    private Interactable hovered;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    private void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
    }

    private void Update()
    {
        Interactable found = FindTarget();
        if (found == hovered) return;

        if (hovered != null) hovered.Unhighlight();
        hovered = found;
        if (hovered != null && Time.timeScale != 0) hovered.Highlight(highlightColor);
    }

    private Interactable FindTarget()
    {
        if (Mouse.current == null) return null;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

        Collider2D hit = Physics2D.OverlapPoint(worldPos, interactableMask);
        if (hit == null) return null;

        Interactable target = hit.GetComponentInParent<Interactable>();
        if (target == null) return null;

        float dist = Vector2.Distance(player.position, target.transform.position);
        return dist <= GameState.Instance.reachDistance ? target : null;
    }

    private void OnDisable()
    {
        if (hovered != null) hovered.Unhighlight();
        hovered = null;
    }
}