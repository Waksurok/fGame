using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuSettings : MonoBehaviour
{
    [SerializeField] private string mainMenuScene;
    [SerializeField] private GameObject menuPage;
    public static bool pause = false;

    private InputAction escButton;

    void Awake()
    {
        escButton = new InputAction("ESC", InputActionType.Button);
        escButton.AddBinding("<Keyboard>/escape");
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
        if (escButton.WasPressedThisFrame() && PlayerMovement.canMove && pause == false)
        {
            pause = true;
            PlayerMovement.canMove = false;
            Time.timeScale = 0f;
            menuPage.SetActive(true);
        }
    }

    public void Resume()
    {
        pause = false;
        menuPage.SetActive(false);
        Time.timeScale = 1f;
        PlayerMovement.canMove = true;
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
            pause = false;
            Time.timeScale = 1f;
            PlayerMovement.canMove = true;
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            Debug.LogError("scene isn't found");
        }
    }
}
