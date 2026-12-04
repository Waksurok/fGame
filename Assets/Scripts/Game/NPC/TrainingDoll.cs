using UnityEngine;

public class TrainingDoll : Enemy1
{
    protected override void OnBattleFinished(BattleResult result)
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
