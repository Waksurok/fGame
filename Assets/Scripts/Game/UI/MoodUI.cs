using UnityEngine;
using UnityEngine.UI;

public class MoodUI : MonoBehaviour
{
    [SerializeField] private MoodSystem moodSystem;
    [SerializeField] private Image faceImage;
    [SerializeField] private Sprite[] sprites;

    private void OnEnable()
    {
        UpdateUI(moodSystem.Value01);
        moodSystem.OnMoodChanged += UpdateUI; 
    }

    private void OnDisable()
    {
        moodSystem.OnMoodChanged -= UpdateUI; 
    }

    private void UpdateUI(float value01)
    {
        if (sprites.Length == 0) return;

        int index = Mathf.Min((int)(value01 * sprites.Length), sprites.Length - 1);
        faceImage.sprite = sprites[index];

    }
}