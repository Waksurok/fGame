[System.Serializable]
public class DialogueChoice
{
    public string buttonText;
    public DialogueData next;     
    public int kindnessChange;  
    public Choice state;
}