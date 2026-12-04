using UnityEngine;
public class Enemy1 : Interactable
{
    [SerializeField] private EnemyData enemyData;
    [SerializeField] protected int mercyChangeKindness = 1;
    [SerializeField] protected int killChangeKindness = -1;

    protected override void OnInteract()
    {
        if (Consts.battleManager == null)
        {
            Debug.LogError($"{gameObject.name}: battleManager have not found");
            return;
        }
        Consts.battleManager.Open(enemyData, OnBattleFinished);
    }
    protected virtual void OnBattleFinished(BattleResult result)
    {
        switch (result)
        {
            case BattleResult.Win:   
                GameState.Instance.kindness += killChangeKindness;
                Destroy(gameObject); 
                Debug.Log("Enemy died");
                break;
            case BattleResult.Lose:  
                Debug.Log("You died"); 
                break;
            case BattleResult.Mercy: 
                GameState.Instance.kindness += mercyChangeKindness;
                Debug.Log("Opponent have been mercied"); 
                break;
        }
    }
}
