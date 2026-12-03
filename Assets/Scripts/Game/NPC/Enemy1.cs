using UnityEngine;
public class Enemy1 : Interactable
{
    [SerializeField] private EnemyData enemyData;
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
                Destroy(gameObject); 
                Debug.Log("Enemy died");
                break;
            case BattleResult.Lose:  Debug.Log("You died"); break;
            case BattleResult.Spared: /* позже */ break;
        }
    }
}
