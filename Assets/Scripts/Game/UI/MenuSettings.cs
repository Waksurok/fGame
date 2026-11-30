using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuSettings : MonoBehaviour
{
    [SerializeField] private string mainMenuScene;
    [SerializeField] private GameObject menuPage;

    private InputAction escButton;
    private PlayerMovement playerMovement;

    void Awake()
    {
        escButton = new InputAction("ESC", InputActionType.Button);
        escButton.AddBinding("<Keyboard>/q");
        playerMovement = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
    }
    void OnEnable()
    {
        escButton.Enable();
    }
    void OnDisable()
    {
        escButton.Disable();
    }
    void Update()
    {
        if (escButton.WasPressedThisFrame() && playerMovement.GetMoveAble() && !BackgroundSettings.cantClick)
        {
            playerMovement.ChangeMoveAble(false);
            Time.timeScale = 0f;
            menuPage.SetActive(true);
        }
    }

    public void Resume()
    {
        menuPage.SetActive(false);
        Time.timeScale = 1f;
        playerMovement.ChangeMoveAble(true);
    }
    public void Settings()
    {
        //NOT FINISHED
        Debug.LogWarning("settings menu has not finished");
    }
    public void BackToMainMenu()
    {
        if (Application.CanStreamedLevelBeLoaded(mainMenuScene))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            Debug.LogError("scene isn't found");
        }
    }
}
