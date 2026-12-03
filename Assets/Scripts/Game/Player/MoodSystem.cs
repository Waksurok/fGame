using UnityEngine;

public class MoodSystem : MonoBehaviour
{
    public event System.Action<float> OnMoodChanged;

    [SerializeField] private float max = 100f;
    [SerializeField] private float current = 100;

    public float Value01 => current / max;

    void Awake()
    {
        current = max;
    }
    void Update()
    {
        if (GameState.Instance.mood != current)
        {
            GameState.Instance.mood = current;
        }
    }
    public void Change(float amount)
    {
        current = Mathf.Clamp(current + amount, 0f, max);
        OnMoodChanged?.Invoke(Value01);
    }
}