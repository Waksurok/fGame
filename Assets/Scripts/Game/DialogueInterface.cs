using System;

public interface DialogueInterface
{
    bool OpenDialogue();
    void SetDialogue(DialogueData dialogue);
    bool IsDialogueOpened();
    void Open(DialogueData data, Action onClosed);
}
