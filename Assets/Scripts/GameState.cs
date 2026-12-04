using UnityEngine;

public enum Choosed{None, No,  Yes};
public class GameState : MonoBehaviour
{
    public static GameState Instance { get; private set; }
    public float mood = 100f;
    public float hp = 100f;
    public string playerName = "UnknownPlayer";
    public int kindness;
    public Choosed choosedState;
    public float reachDistance = 1.4f; 
    public float playerDamage = 10;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        if (Instance == null)
            new GameObject("GameState").AddComponent<GameState>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}