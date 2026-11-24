using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image fill;

    void OnEnable()
    {
        UpdateUI(playerHealth.Value01);
        playerHealth.OnHealthChanged += UpdateUI;
    }
    void OnDisable()
    {
        playerHealth.OnHealthChanged -= UpdateUI;
    }

    public void UpdateUI(float value01)
    {
        fill.fillAmount = value01;
    }

}
