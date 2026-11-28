using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour, DialogueInterface
{
    [SerializeField] private TMP_Text titleArea;
    [SerializeField] private TMP_Text textArea;
    [SerializeField]private GameObject dialoguePage;
    [SerializeField]private bool withPlayer = true;
    private PlayerMovement playerMovement;
    private InputAction interactWithDialogue;
    private InputAction interactWithDialogue_Mouse;
    private bool isDialogueOpened = false;
    private DialogueData currentDialogue;
    private DialogueLine[] lines => currentDialogue.lines;
    private int currentDialogueIndex;
    private string speaker;
    private string text;
    
    void Awake()
    {
        interactWithDialogue = new InputAction("DialogueInteract", InputActionType.Button);
        interactWithDialogue.AddBinding("<Keyboard>/Space");
        interactWithDialogue_Mouse = new InputAction("DialogueInteract_Mouse", InputActionType.Button);
        interactWithDialogue_Mouse.AddBinding("<Mouse>/leftButton");
        playerMovement = withPlayer? GameObject.FindWithTag("Player").GetComponent<PlayerMovement>(): null;
    }
    void OnEnable()
    {
        interactWithDialogue.Enable();
        interactWithDialogue_Mouse.Enable();
    }
    void OnDisable()
    {
        interactWithDialogue.Enable();
        interactWithDialogue_Mouse.Enable();
    }
    void Update()
    {
        if (isDialogueOpened)
        {
            if ((interactWithDialogue.WasPressedThisFrame() || interactWithDialogue_Mouse.WasPressedThisFrame()) && Time.timeScale != 0) 
            {
                
                if (currentDialogueIndex <= lines.Length - 1)
                {
                    speaker = lines[currentDialogueIndex].speaker;
                    text = lines[currentDialogueIndex].text;
                    if (speaker == "Player.name") speaker = GameState.Instance.playerName;
                    text.Replace("Player.name", GameState.Instance.playerName);
                    this.titleArea.SetText(speaker);
                    this.textArea.SetText(text);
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
        speaker = lines[currentDialogueIndex].speaker;
        text = lines[currentDialogueIndex].text;
        this.titleArea.SetText(speaker);
        this.textArea.SetText(text);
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
