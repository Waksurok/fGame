using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleUI : MonoBehaviour
{
    [SerializeField] private Image enemyHpFill;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private Image enemySprite;
    [SerializeField] private TMP_Text enemyNameArea;
    [SerializeField] private GameObject battlePage;
    [SerializeField] private Button mercyButton;

    void OnEnable()
    {
        if (battleManager != null)
        {
            battleManager.OnEnemyAtacked += UpdateEnemyHpBar;
            battleManager.OnOpen += OnBattleOpen;
            battleManager.OnFinish += OnBattleFinish;
            battleManager.CanMercy += CanMercy;
        }
    }
    void OnDisable()
    {
        if (battleManager != null)
        {
            battleManager.OnEnemyAtacked -= UpdateEnemyHpBar;
            battleManager.OnOpen -= OnBattleOpen;
            battleManager.OnFinish -= OnBattleFinish;
            battleManager.CanMercy -= CanMercy;
        }
    }

    public void CanMercy()
    {
        mercyButton.interactable = true;
    }

    public void UpdateEnemyHpBar(float value)
    {
        enemyHpFill.fillAmount = value;
    }
    public void OnBattleOpen(Sprite enemySprite, string enemyName, float enemyHp01)
    {
        mercyButton.interactable = false;
        UpdateEnemyHpBar(enemyHp01);
        this.enemySprite.sprite = enemySprite;
        enemyNameArea.text = enemyName;
        battlePage.SetActive(true);
    }
    public void OnBattleFinish()
    {
        battlePage.SetActive(false);
        mercyButton.interactable = false;
    }
}
