using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour, DialogueInterface
{
    [SerializeField] private TMP_Text titleArea;
    [SerializeField] private TMP_Text textArea;
    [SerializeField] private Image speakerPicArea;
    [SerializeField]private GameObject dialoguePage;
    [SerializeField]private bool withPlayer = true;
    private PlayerMovement playerMovement;
    private InputAction interactWithDialogue;
    private InputAction interactWithDialogue_Mouse;
    public static bool isDialogueOpened = false; 
    private DialogueData currentDialogue;
    private DialogueLine[] lines => currentDialogue.lines;
    private int currentDialogueIndex = 0;
    private string speaker;
    private string text;
    private Sprite speakerPic;
    private bool skipThisFrame = false;
    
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
        interactWithDialogue.Disable();
        interactWithDialogue_Mouse.Disable();
    }
    void Update()
    {
        if (isDialogueOpened)
        {
            if (skipThisFrame)
            {
                skipThisFrame = false;
                return;
            }
            if ((interactWithDialogue.WasPressedThisFrame() || interactWithDialogue_Mouse.WasPressedThisFrame()) && Time.timeScale != 0) 
            {
                NextPhrase();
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
        dialoguePage.SetActive(true);
        isDialogueOpened = true;
        if (playerMovement != null) if (playerMovement.GetMoveAble()) playerMovement.ChangeMoveAble(false);
        skipThisFrame = true;
        NextPhrase();
    }
    public bool IsDialogueOpened()
    {
        return isDialogueOpened;
    }
    private void CloseDialogue()
    {
        dialoguePage.SetActive(false);
        isDialogueOpened = false;
        playerMovement?.ChangeMoveAble(true);
    }
    private void NextPhrase()
    {
        if (currentDialogueIndex <= lines.Length - 1)
        {
            speaker = lines[currentDialogueIndex].speaker;
            text = lines[currentDialogueIndex].text;
            speakerPic = lines[currentDialogueIndex].speakerPic;
            if (speaker == "Player.name") speaker = GameState.Instance.playerName;
            text = text.Replace("Player.name", GameState.Instance.playerName);
            this.titleArea.SetText(speaker);
            this.textArea.SetText(text);
            this.speakerPicArea.sprite = speakerPic;
            currentDialogueIndex ++;
        }
        else
        {
            CloseDialogue();
        }
    }
}
