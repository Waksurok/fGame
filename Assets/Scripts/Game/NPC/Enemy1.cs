using UnityEngine;
public class Enemy1 : Interactable
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private int mercyKindness = 1;
    [SerializeField] private int killKindness = -1;
    private BattleManager battleManager;
    private BattleManager battle
    {
        get
        {
            if (battleManager == null) battleManager = GameObject.FindWithTag("GameManager").GetComponent<BattleManager>();
            return battleManager;
        }
    }

    protected override void OnInteract()
    {
        if (battle == null)
        {
            Debug.LogError($"{gameObject.name}: battleManager have not found");
            return;
        }
        battle.Open(enemyData, OnBattleFinished);
    }
    protected void OnBattleFinished(BattleResult result)
    {
        switch (result)
        {
            case BattleResult.Win:   
                GameState.Instance.kindness += killKindness;
                Destroy(gameObject); 
                Debug.Log("Enemy died");
                break;
            case BattleResult.Lose:  
                Debug.Log("You died"); 
                break;
            case BattleResult.Mercy: 
                GameState.Instance.kindness += mercyKindness;
                Debug.Log("Opponent have been mercied"); 
                break;
        }
    }
}
