using UnityEngine;
using UnityEngine.SceneManagement;

public class AlfredDestroyPlayer : MonoBehaviour
{
    [SerializeField] private string nextScene;
    void Update()
    {
        if (GameState.Instance.gameFlags["AlfredDestroyPlayer"])
        {
            Consts.backgroundSettings.RunTransition(() =>
            {
                if (Application.CanStreamedLevelBeLoaded(nextScene))
                {
                    SceneManager.LoadScene(nextScene);
                }
            });
        }
    }
}
