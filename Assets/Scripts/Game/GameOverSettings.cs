using UnityEngine;

public class GameOverSettings : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPage;
    private BattleManager battleManager;
    private GameObject player;
    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        battleManager = gameObject.GetComponent<BattleManager>();
    }

    void OnEnable()
    {
        battleManager.OnPlayerDied += GameOverPage;
    }
    void OnDisable()
    {
        battleManager.OnPlayerDied -= GameOverPage;
    }

    public void GameOverPage(bool value)
    {
        PlayerMovement.canMove = !value;
        Time.timeScale = value ? 0 : 1;
        gameOverPage.SetActive(value);
    }
    public void Respawn()
    {
        GameOverPage(false);
        player.transform.position = new Vector2(0, 0);
        player.GetComponent<PlayerHealth>().FullHP();
        Debug.Log("You have been respawned");
    }
}
