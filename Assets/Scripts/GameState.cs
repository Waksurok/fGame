using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum Choice{None, No,  Yes};
public class GameState : MonoBehaviour
{
    public static GameState Instance { get; private set; }
    public float mood;
    public float hp;
    public string playerName = "UnknownPlayer";
    public int kindness;
    public Choice chosenState;
    public float reachDistance = 1.6f; 
    public float playerDamage = 111;
    public string[] savedFlags = new string[1];
   [SerializeField] public Inventory inventory = new Inventory();
    [SerializeField] public Dictionary<string, bool> gameFlags = new Dictionary<string, bool>()
    {
        {"test", false},
        {"TrainingDollKilled", false},
        {"BattleWithTrainingDoll", false},
        {"DiedByTrainingDoll", false},
        {"AlfredHide", true},
        {"AlfredDestroyPlayer", false}
    };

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
    public bool GetFlag(string flag) => gameFlags.TryGetValue(flag, out bool v) && v;

    public void SetFlag(string flag, bool value) => gameFlags[flag] = value;
    public void ResetFlags()
    {
        foreach (var key in new List<string>(gameFlags.Keys))
        {
            if (savedFlags.Contains(key)) continue;
            gameFlags[key] = false;
        }
    }
}