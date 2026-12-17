using System.Collections;
using UnityEngine;

public class Alfred : Npc
{
    [SerializeField] private Transform pos1;
    [SerializeField] private Transform pos2;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private float goAwayDuration;
    [SerializeField] private GameObject visual;
    [SerializeField] private GameObject matteVisual;
    [SerializeField] private GameObject matte;
    private enum AlfredState {FirstMeet, Waiting, Attack, PlayerDead}
    private AlfredState state = AlfredState.Waiting;
    private BattleManager battleManager;

    protected override void Awake()
    {
        base.Awake();
        battleManager = Consts.battleManager;
    }
    void OnEnable()
    {
        battleManager.OnPlayerDied += OnPlayerDead;
    }
    void OnDisable()
    {
        battleManager.OnPlayerDied -= OnPlayerDead;
    }
    void Update()
    {
        if (state == AlfredState.Waiting && !GameState.Instance.gameFlags["AlfredHide"])
        {
            state = AlfredState.FirstMeet;
            transform.position = pos2.position;
        }
        if (GameState.Instance.gameFlags["AlfredHide"])
        {
            transform.position = pos1.position;
        }
        if (visual.GetComponent<SpriteRenderer>().color.a == 0)
        {
            transform.position = pos1.position;
            GameState.Instance.gameFlags["AlfredDestroyPlayer"] = true;
        }
    }

    protected override DialogueData GetDialogue()
    {
        if (!hasTalked)
        {
            hasTalked = true;
            state = AlfredState.Attack;
            return FindDialogueByName("AlfredWannaKillYou");
        }
        if (state == AlfredState.PlayerDead)
        {
            return FindDialogueByName("AlfredDestroyPlayer");
        }
        return null;
    }

    protected override void OnDialogueFinished()
    {
        if (state == AlfredState.Attack)
        {
            Consts.battleManager.Open(enemyData, null);
        }
        if (state == AlfredState.PlayerDead)
        {
            StartCoroutine(AlfredGoAway(goAwayDuration));
        }
    }
    private void OnPlayerDead(bool isDead)
    {
        state = AlfredState.PlayerDead;
        base.OnInteract();
    }
    IEnumerator AlfredGoAway(float duration)
    {
        var spriteRenderer = visual.GetComponent<SpriteRenderer>();
        var spriteRenderer2 = matteVisual.GetComponent<SpriteRenderer>();
        var baseColor = spriteRenderer.color;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            baseColor.a = Mathf.Lerp(1f, 0f, time / duration);
            spriteRenderer.color = baseColor;
            spriteRenderer2.color = baseColor;
            yield return null;   
        }
        baseColor.a = 0f;
        spriteRenderer.color = baseColor;
        spriteRenderer2.color = baseColor;
        Destroy(matte);
        Destroy(gameObject);

    }
}
