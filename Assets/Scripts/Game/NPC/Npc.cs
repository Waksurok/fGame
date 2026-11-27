using UnityEngine;

public class Npc : MonoBehaviour, Interactable
{
    [SerializeField] private DialogueData[] dialogueDatas;

    [SerializeField] private int mood = 10;
    public void Interact()
    {
        DialogueInterface dialogue = GameObject.FindWithTag("MainCanva").GetComponent<DialogueInterface>();
        if (mood <= 100) dialogue.SetDialogue(dialogueDatas[0]);
        if (mood <= 50) dialogue.SetDialogue(dialogueDatas[1]);
        dialogue.OpenDialogue();
    }
}
