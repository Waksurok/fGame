using UnityEngine;

public class TrainingDoll : Enemy1
{
    protected override void OnBattleFinished(BattleResult result)
    {
        GameState.Instance.SetFlag("BattleWithTrainingDoll", true);
        switch (result)
        {
            case BattleResult.Win:   
                GameState.Instance.SetFlag("TrainingDollKilled", true);
                gameObject.SetActive(false);
                Debug.Log("Enemy died");
                break;
            case BattleResult.Lose:  
                GameState.Instance.SetFlag("DiedByTrainingDoll", true);
                Debug.Log("You died"); 
                break;
            case BattleResult.Mercy: 
                GameState.Instance.SetFlag("TrainingDollKilled", false);
                Debug.Log("Opponent have been mercied"); 
                break;
        }
    }
}
