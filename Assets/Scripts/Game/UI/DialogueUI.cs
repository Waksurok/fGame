using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour, DialogueInterface
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text text;
    [SerializeField]private GameObject dialoguePage;
    [SerializeField]private bool withPlayer = true;
    private PlayerMovement playerMovement;
    private InputAction interactWithDialogue;
    private bool isDialogueOpened = false;
    private DialogueData currentDialogue;
    private int currentDialogueIndex;
    
    void Awake()
    {
        interactWithDialogue = new InputAction("DialogueInteract", InputActionType.Button);
        interactWithDialogue.AddBinding("<Keyboard>/Space");
        playerMovement = withPlayer? GameObject.FindWithTag("Player").GetComponent<PlayerMovement>(): null;
    }
    void OnEnable()
    {
        interactWithDialogue.Enable();
    }
    void OnDisable()
    {
        interactWithDialogue.Disable();
    }
    void Update()
    {
        if (isDialogueOpened)
        {
            if (interactWithDialogue.WasPressedThisFrame() && Time.timeScale != 0) 
            {
                if (currentDialogueIndex <= currentDialogue.lines.Length - 1)
                {
                    this.title.SetText(currentDialogue.lines[currentDialogueIndex].speaker);
                    this.text.SetText(currentDialogue.lines[currentDialogueIndex].text);
                    currentDialogueIndex ++;
                }
                else
                {
                    dialoguePage.SetActive(false);
                    isDialogueOpened = false;
                    playerMovement?.ChangeMoveAble(true);
                }
            }
        }
    }
    public void SetDialogue(DialogueData dialogue)
    {
        currentDialogue = dialogue;
    }
    public void OpenDialogue()
    {
        currentDialogueIndex = 0;
        this.title.SetText(currentDialogue.lines[currentDialogueIndex].speaker);
        this.text.SetText(currentDialogue.lines[currentDialogueIndex].text);
        currentDialogueIndex ++;
        dialoguePage.SetActive(true);
        isDialogueOpened = true;
        if (playerMovement != null) if (playerMovement.GetMoveAble()) playerMovement.ChangeMoveAble(false);
    }
    public bool IsDialogueOpened()
    {
        return isDialogueOpened;
    }
}
