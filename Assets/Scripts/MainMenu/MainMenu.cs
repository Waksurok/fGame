using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string playScene;
    
    public void Play1()
    {
        if (Application.CanStreamedLevelBeLoaded(playScene))
        {
            SceneManager.LoadScene(playScene);
        }
        else
        {
            Debug.Log("playScene isn't found");
        }
    }
    public void Exit()
    {
        Application.Quit();
        Debug.LogError("ByeBye, leaving from game");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
