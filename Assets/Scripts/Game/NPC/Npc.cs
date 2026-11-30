using UnityEngine;

public class Npc :  Interactable
{
    [SerializeField] protected DialogueData[] dialogueDatas;
    protected DialogueInterface dialogue => GameObject.FindWithTag("MainCanva").GetComponent<DialogueInterface>();

    protected override void OnInteract()
    {
        dialogue.OpenDialogue();
    }
}
