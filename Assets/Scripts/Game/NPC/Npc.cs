using UnityEngine;

public class Npc :  Interactable
{
    [SerializeField] protected DialogueData[] dialogueDatas;
    protected bool hasTalked = false;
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
    protected virtual DialogueData FindDialogueByName(string dialogueName)
    {
        foreach (var item in dialogueDatas)
        {
            if (item.dialogueName == dialogueName)
            {
                return item;
            }
        }
        Debug.LogWarning($"dialogue with name {dialogueName} have not found");
        return null;
    }
}
