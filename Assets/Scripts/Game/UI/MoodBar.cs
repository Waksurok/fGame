using UnityEngine;
using UnityEngine.UI;

public class MoodBar : MonoBehaviour
{
    [SerializeField] private MoodSystem moodSystem;
    [SerializeField] private Image fill;

    private void OnEnable()
    {
        if (moodSystem != null)
        {
            UpdateUI(moodSystem.Value01);
            moodSystem.OnMoodChanged += UpdateUI; 
        }
    }

    private void OnDisable()
    {
        if (moodSystem != null)
        {
            moodSystem.OnMoodChanged -= UpdateUI; 
        }
    }

    private void UpdateUI(float value01)
    {
        fill.fillAmount = value01;
    }
}