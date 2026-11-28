using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    private Color originalColor;

    protected virtual void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void Interact()
    {
        OnInteract();
    }

    protected virtual void OnInteract() { }

    public void Highlight(Color color)
    {
        if (spriteRenderer != null) spriteRenderer.color = color;
    }

    public void Unhighlight()
    {
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }
}