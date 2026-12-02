using UnityEngine;

public class Npc :  Interactable
{
    [SerializeField] protected DialogueData[] dialogueDatas;
    private DialogueInterface dialogueUI;
    protected DialogueInterface dialogue
    {
        get
        {
            if (dialogueUI == null)
                dialogueUI = GameObject.FindWithTag("MainCanva").GetComponent<DialogueInterface>();
            return dialogueUI;
        }
    }
    protected bool hasTalked = false;

    protected virtual DialogueData GetDialogue()
    {
        if(dialogueDatas.Length <= 0) return null;
        if (hasTalked && dialogueDatas.Length > 1) return dialogueDatas[1];
        return dialogueDatas[0];
    }

    protected override void OnInteract()
    {
        var data = GetDialogue();
        if (data == null) return;
        dialogue.Open(data, OnDialogueFinished);
        hasTalked = true;
    }
    protected virtual void OnDialogueFinished(){}
}
