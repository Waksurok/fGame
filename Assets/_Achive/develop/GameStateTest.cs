using UnityEngine;
using UnityEngine.InputSystem;

public class GameStateTest : MonoBehaviour
{
    private InputAction getAllValues;
    void Awake()
    {

        getAllValues = new InputAction("getAllGameStateValues", InputActionType.Button);
        getAllValues.AddBinding("<Keyboard>/p");

    }
    void OnEnable()
    {
        getAllValues.Enable();
    }
    void OnDisable()
    {
        getAllValues.Disable();
    }
    void Update()
    {
        if (getAllValues.WasPressedThisFrame())
        {
            Debug.Log($"\nName {GameState.Instance.playerName} \nMood {GameState.Instance.mood}");
        }
    }
}
