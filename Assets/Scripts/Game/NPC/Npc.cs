using UnityEngine;

public class Npc : MonoBehaviour, Interactable
{
    [SerializeField] private string dialogueText = "";
    public void Interact()
    {
        Debug.Log(dialogueText);
    }
}
