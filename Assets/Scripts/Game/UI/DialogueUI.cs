using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class DialogueUI : MonoBehaviour, DialogueInterface
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text text;
    [SerializeField]private GameObject dialoguePage;
    private PlayerMovement playerMovement;
    private InputAction interactWithDialogue;
    private bool isDialogueOpened = false;
    public void OpenDialogue(string title, string text)
    {
        this.title.SetText(title);
        this.text.SetText(text);
        dialoguePage.SetActive(true);
        isDialogueOpened = true;
        if (playerMovement.GetMoveAble())
            {
                playerMovement.ChangeMoveAble(false);
            }
    }
    void Awake()
    {
        interactWithDialogue = new InputAction("DialogueInteract", InputActionType.Button);
        interactWithDialogue.AddBinding("<Keyboard>/Space");
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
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
                dialoguePage.SetActive(false);
                playerMovement.ChangeMoveAble(true);
            }
        }
    }
}
