using UnityEngine;

public class Consts : MonoBehaviour
{
    public static BackgroundSettings backgroundSettings;
    public static GameObject player;
    public static BattleManager battleManager;

    void Awake()
    {
        backgroundSettings = GameObject.FindWithTag("MainCanva").GetComponent<BackgroundSettings>();
        player = GameObject.FindWithTag("Player");
        battleManager = GameObject.FindWithTag("GameManager").GetComponent<BattleManager>();
    }
}
