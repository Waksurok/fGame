using System.Xml.Serialization;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EnterName : MonoBehaviour
{
    [SerializeField] private DialogueData[] dialogueDatas;
    [SerializeField] private GameObject enterNameArea;
    private InputAction enterNameButton;
    private float gameTime = 0;
    private bool isNameEntered = false;
    private string enteredName => enterNameArea.GetComponent<TMP_InputField>().text;
    private DialogueInterface dialogue;
    private 

    void Awake()
    {
        dialogue = gameObject.GetComponent<DialogueInterface>();
        enterNameButton = new InputAction("EnterName", InputActionType.Button);
        enterNameButton.AddBinding("<Keyboard>/enter");
    }
    void OnEnable()
    {
        enterNameButton.Enable();
    }
    void OnDisable()
    {
        enterNameButton.Disable();
    }
    void Update()
    {
        gameTime += Time.deltaTime;
        if(gameTime >= 5.0f && gameTime <= 5.5f && !dialogue.IsDialogueOpened())
        {
            dialogue.SetDialogue(dialogueDatas[0]);
            dialogue.OpenDialogue();
        }
        if(gameTime >= 6.0f && !dialogue.IsDialogueOpened() && !isNameEntered)
        {
            enterNameArea.SetActive(true);
            NameEntering(false);
        }

    }
    private void NameEntering(bool a)
    {
        if((enterNameButton.WasPressedThisFrame() || a) && enteredName.Length > 3)
            {
                GameState.Instance.playerName = enteredName;
                Debug.Log("GameState.Instance.playerName = " + GameState.Instance.playerName);
                SceneManager.LoadScene("Game1");
            }
    }
    public void EnterButton()
    {
        NameEntering(true);
    }
}
