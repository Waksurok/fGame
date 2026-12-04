using System;
using System.Collections;
using UnityEngine;
public enum BattleResult {None, Win, Lose, Mercy}

public class BattleManager : MonoBehaviour
{
    public event Action<Sprite, string, float> OnOpen; 
    public event Action OnFinish; 
    public event Action<float> OnEnemyAtacked;
    public event Action CanMercy;
    public event Action<bool> OnPlayerDied;
    private enum BattleState {None, PlayerTurn, EnemyTurn}
    private BattleState state;
    private Action<BattleResult> onBattleFinished;
    private EnemyData currentEnemyData;
    private float currentEnemyHP;
    private GameObject player;
    private bool canMercy = false;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        state = BattleState.None;
    }

    public void PlayerAttackButton()
    {
        if(state == BattleState.PlayerTurn)
        {
            PlayerAttack();
        }
    }
    public void PlayerMercyButton()
    {
        if(state == BattleState.PlayerTurn && canMercy)
        {
            Finish(BattleResult.Mercy);
        }
    }

    public void Open(EnemyData enemyData, Action<BattleResult> onFinished = null)
    {
        if(state != BattleState.None) return;
        PlayerMovement.canMove = false;
        currentEnemyData = enemyData;
        currentEnemyHP = currentEnemyData.maxhp;
        OnOpen?.Invoke(currentEnemyData.sprite, currentEnemyData.enemyName, currentEnemyHP/currentEnemyData.maxhp);
        onBattleFinished = onFinished;
        if(UnityEngine.Random.Range(0, 2) == 1) state = BattleState.PlayerTurn;
        else
        {
            state = BattleState.EnemyTurn;
            StartCoroutine(EnemyTurnRoutine());
        }
    }
    private void Finish(BattleResult result)
    {
        OnFinish?.Invoke();
        state = BattleState.None;
        PlayerMovement.canMove = true;   
        var callback = onBattleFinished;
        onBattleFinished = null;
        callback?.Invoke(result);
        canMercy = false;
    }
    
    private void ChangeHp(float amount)
    {
        currentEnemyHP = Mathf.Clamp(currentEnemyHP + amount, 0, currentEnemyData.maxhp);
    }
    void PlayerAttack()
    {
        ChangeHp(-GameState.Instance.playerDamage);
        if(currentEnemyHP < currentEnemyData.maxhp / 2 && !canMercy && currentEnemyData.canBeMercied)
        {
            canMercy = true;
            CanMercy?.Invoke();
        }
        Debug.Log($"enemyData HP: {currentEnemyHP}");
        OnEnemyAtacked?.Invoke(currentEnemyHP/currentEnemyData.maxhp);

        if (currentEnemyHP <= 0) { Finish(BattleResult.Win); return; }

        state = BattleState.EnemyTurn;
        StartCoroutine(EnemyTurnRoutine());

    }

    IEnumerator EnemyTurnRoutine()
    {
        yield return new WaitForSeconds(1f);

        player.GetComponent<PlayerHealth>().Change(-currentEnemyData.damage);
        Debug.Log($"player HP: {GameState.Instance.hp}");

        if (GameState.Instance.hp <= 0) 
        { 
            Finish(BattleResult.Lose); 
            OnPlayerDied?.Invoke(true);
            yield break; 
        }

        state = BattleState.PlayerTurn;
    }
}
