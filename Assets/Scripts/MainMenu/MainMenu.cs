using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string playScene;
    public void Play1()
    {
        if (Application.CanStreamedLevelBeLoaded(playScene))
        {
            GameState.Instance.ResetFlags();
            GameState.Instance.kindness = 0;
            GameState.Instance.choosedState = Choosed.None;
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
        Debug.Log("ByeBye, leaving from game");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
