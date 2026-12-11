using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image fill;

    void OnEnable()
    {
        if (playerHealth != null)
        {
            UpdateUI(playerHealth.Value01);
            playerHealth.OnHealthChanged += UpdateUI;
        }
    }
    void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateUI;
        }
    }

    public void UpdateUI(float value01)
    {
        fill.fillAmount = value01;
    }

}
