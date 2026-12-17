using UnityEngine;

public class AlfredTrigger : MonoBehaviour
{
    [SerializeField] private DialogueData dialogueData;
    
    private DialogueInterface dialogueUI;
    private DialogueInterface dialogue
    {
        get
        {
            if (dialogueUI == null)
                dialogueUI = GameObject.FindWithTag("MainCanva").GetComponent<DialogueInterface>();
            return dialogueUI;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogue.Open(dialogueData, null);
            GameState.Instance.gameFlags["AlfredHide"] = false;
            Destroy(gameObject);
        }

    }
}
