using UnityEngine;

public class MoodSystem : MonoBehaviour
{
    public event System.Action<float> OnMoodChanged;

    [SerializeField] private float max = 100f;
    [SerializeField] private float changed = 70;
    private float current = 70f;

    public float Value01 => current / max;

    void Awake()
    {
        GameState.Instance.mood = changed;
    }
    void Update()
    {
        if (changed != current)
        {
            changed = Mathf.Clamp(changed, 0f, max);
            current = changed;
            GameState.Instance.mood = current;
            OnMoodChanged?.Invoke(Value01);
        }
    }
    public void Change(float amount)
    {
        changed = Mathf.Clamp(changed + amount, 0f, max);
        GameState.Instance.mood = changed;
        OnMoodChanged?.Invoke(Value01);
    }
}