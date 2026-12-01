public class Matte : Npc
{
    protected override DialogueData GetDialogue()
    {
        if(dialogueDatas.Length == 0) return null;
        if(hasTalked && dialogueDatas.Length > 2)
        {
            if(GameState.Instance.kindness > 0) return dialogueDatas[1];
            else return dialogueDatas[2];
        }
        return dialogueDatas[0];
    }
}
