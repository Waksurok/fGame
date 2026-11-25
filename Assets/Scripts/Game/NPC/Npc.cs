using UnityEngine;

public class Npc : MonoBehaviour, Interactable
{
    [SerializeField] private string dialogueText = "None";
    [SerializeField] private string dialogueTitle = "Unknown";
    public void Interact()
    {
        DialogueInterface dialogue = GameObject.FindWithTag("MainCanva").GetComponent<DialogueInterface>();
        dialogue.OpenDialogue(dialogueTitle, dialogueText);
    }
}
