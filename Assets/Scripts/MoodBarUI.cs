using UnityEngine;
using UnityEngine.UI;

public class MoodBarUI : MonoBehaviour
{
    [SerializeField] private MoodSystem moodSystem;
    [SerializeField] private Image fill;

    private void OnEnable()
    {
        UpdateBar(moodSystem.Value01);
        moodSystem.OnMoodChanged += UpdateBar; 
    }

    private void OnDisable()
    {
        moodSystem.OnMoodChanged -= UpdateBar; 
    }

    private void UpdateBar(float value01)
    {
        fill.fillAmount = value01;
    }
}