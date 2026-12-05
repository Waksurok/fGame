using UnityEngine;

public class MoodSystem : MonoBehaviour
{
    public event System.Action<float> OnMoodChanged;

    [SerializeField] private float max = 100f;
    [SerializeField] private float startMood = 100;

    public float Value01 => GameState.Instance.mood / max;

    void Awake()
    {
        Change(startMood);
    }
    public void Change(float amount)
    {
        GameState.Instance.mood = Mathf.Clamp(GameState.Instance.mood + amount, 0f, max);
        OnMoodChanged?.Invoke(Value01);
    }
    public void FullMood()
    {
        GameState.Instance.mood = max;
        OnMoodChanged?.Invoke(Value01);
    }
}