using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Dialogue")]
public class DialogueData : ScriptableObject
{
    public DialogueLine[] lines;
    public DialogueData next;
    public DialogueChoice[] choices;
}