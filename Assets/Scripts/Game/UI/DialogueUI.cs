using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System;

public class DialogueUI : MonoBehaviour, DialogueInterface
{
    [SerializeField] private TMP_Text titleArea;
    [SerializeField] private TMP_Text textArea;
    [SerializeField] private Image speakerPicArea;
    [SerializeField]private GameObject dialoguePage;
    [SerializeField]private GameObject[] options;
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
    private bool waitingForChoice = false;
    private Action onClosed;
    
    void Awake()
    {
        interactWithDialogue = new InputAction("DialogueInteract", InputActionType.Button);
        interactWithDialogue.AddBinding("<Keyboard>/Space");
        interactWithDialogue_Mouse = new InputAction("DialogueInteract_Mouse", InputActionType.Button);
        interactWithDialogue_Mouse.AddBinding("<Mouse>/leftButton");
        isDialogueOpened = false;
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
            if ((interactWithDialogue.WasPressedThisFrame() || interactWithDialogue_Mouse.WasPressedThisFrame()) && Time.timeScale != 0 && !waitingForChoice) 
            {
                NextPhrase();
            }
        }
    }
    public void SetDialogue(DialogueData dialogue)
    {
        currentDialogue = dialogue;
    }
    public bool OpenDialogue()
    {
        if (currentDialogue == null || lines.Length == 0)
        {
            Debug.LogError("currentDialogue have not set or wrong dialogue");
            return false;
        }
        currentDialogueIndex = 0;
        dialoguePage.SetActive(true);
        if(options.Length > 0 && options != null)
        {
            foreach (var item in options){item.SetActive(false);} 
        }
        isDialogueOpened = true;
        if (PlayerMovement.canMove) PlayerMovement.canMove = false;
        skipThisFrame = true;
        NextPhrase();
        return true;
    }
    public void Open(DialogueData data, Action onClosed = null)
    {
        SetDialogue(data);
        if (OpenDialogue()) this.onClosed = onClosed;
    }
    public bool IsDialogueOpened()
    {
        return isDialogueOpened;
    }
    private void CloseDialogue()
    {
        dialoguePage.SetActive(false);
        isDialogueOpened = false;
        PlayerMovement.canMove = true;

        var callback = onClosed;
        onClosed = null;
        callback?.Invoke();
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
        else if (currentDialogue.choices != null && currentDialogue.choices.Length > 0)
        {
            ShowChoices();
        }
        else if (currentDialogue.next != null)
        {
            currentDialogue = currentDialogue.next;
            currentDialogueIndex = 0;
            NextPhrase();
        }
        else
        {
            CloseDialogue();
        }
    }
    private void ShowChoices()
    {
        if(currentDialogue.choices.Length > options.Length) {
            Debug.LogError($"Too many choices, should be not much than {options.Length}");
            return;
        }
        waitingForChoice = true;
        for(int i = 0; i < currentDialogue.choices.Length; i++)
        {
            options[i].GetComponentInChildren<TMP_Text>().text = currentDialogue.choices[i].buttonText;
            options[i].SetActive(true);
        }
        
    }
    public void Choose(int a)
    {
        for(int i = 0; i < currentDialogue.choices.Length; i++)
        {
            options[i].SetActive(false);
        }
            waitingForChoice = false;
            GameState.Instance.kindness += currentDialogue.choices[a].kindnessChange;
            if (currentDialogue.choices[a].state == Choosed.Yes)GameState.Instance.choosedState = Choosed.Yes;
            if (currentDialogue.choices[a].state == Choosed.No)GameState.Instance.choosedState = Choosed.No;
            var nextDialogue = currentDialogue.choices[a].next;
            if (nextDialogue != null)
            {
                currentDialogue = nextDialogue;
                currentDialogueIndex = 0;
                NextPhrase();
            }
            else
            {
                CloseDialogue();
            }
    }
}
