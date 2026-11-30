public class Matte : Npc
{
    void Awake()
    {
        base.Awake();
        dialogue.SetDialogue(dialogueDatas[0]);
    }
}
