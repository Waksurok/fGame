using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public enum BattleResult {Win, Lose, Mercy}

public class BattleManager : MonoBehaviour
{
    private enum BattleState {None, PlayerTurn, EnemyTurn}
    private BattleState state;
    private Action<BattleResult> onBattleFinished;
    private EnemyData currentEnemyData;
    private float currentEnemyHP;
    private GameObject player;

    private InputAction atack;
    private InputAction mercy;

    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        atack = new InputAction("PlayerAtack", InputActionType.Button);
        atack.AddBinding("<Keyboard>/f");

        mercy = new InputAction("MercyOpponent", InputActionType.Button);
        mercy.AddBinding("<Keyboard>/g");
    }

    void Update()
    {
        if(state == BattleState.PlayerTurn)
        {
            if (atack.WasPressedThisFrame())
            {
                PlayerAttack();
            }
            if (mercy.WasPressedThisFrame())
            {
                Finish(BattleResult.Mercy);
            }
        }   
    }

    public void Open(EnemyData enemyData, Action<BattleResult> onFinished = null)
    {
        if(state != BattleState.None) return;
        PlayerMovement.canMove = false;
        currentEnemyData = enemyData;
        currentEnemyHP = currentEnemyData.maxhp;
        onBattleFinished = onFinished;
        atack.Enable();
        if (currentEnemyData.canBeMercied){mercy.Enable();}
        if(UnityEngine.Random.Range(0, 2) == 1) state = BattleState.PlayerTurn;
        else
        {
            state = BattleState.EnemyTurn;
            StartCoroutine(EnemyTurnRoutine());
        }
    }
    private void Finish(BattleResult result)
    {
        state = BattleState.None;
        PlayerMovement.canMove = true;   
        atack.Disable();
        if(mercy.enabled) mercy.Disable();
        var callback = onBattleFinished;
        onBattleFinished = null;
        callback?.Invoke(result);
    }
    
    private void ChangeHp(float amount)
    {
        currentEnemyHP = Mathf.Clamp(currentEnemyHP + amount, 0, currentEnemyData.maxhp);
    }
    void PlayerAttack()
    {
        ChangeHp(-GameState.Instance.playerDamage);
        Debug.Log($"enemyData HP: {currentEnemyHP}");

        if (currentEnemyHP <= 0) { Finish(BattleResult.Win); return; }

        state = BattleState.EnemyTurn;
        StartCoroutine(EnemyTurnRoutine());

    }

    IEnumerator EnemyTurnRoutine()
    {
        yield return new WaitForSeconds(1f);

        player.GetComponent<PlayerHealth>().Change(-currentEnemyData.damage);
        Debug.Log($"player HP: {GameState.Instance.hp}");

        if (GameState.Instance.hp <= 0) { Finish(BattleResult.Lose); yield break; }

        state = BattleState.PlayerTurn;
    }
}
