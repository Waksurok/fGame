using UnityEngine;

public class Consts : MonoBehaviour
{
    public static BackgroundSettings backgroundSettings;
    public static GameObject player;
    public static BattleManager battleManager;
    public static Vector2 zeroXzeroYPos;

    void Awake()
    {
        backgroundSettings = GameObject.FindWithTag("MainCanva").GetComponent<BackgroundSettings>();
        player = GameObject.FindWithTag("Player");
        battleManager = GameObject.FindWithTag("GameManager").GetComponent<BattleManager>();
        zeroXzeroYPos = new Vector2(0, 0);
    }
}
