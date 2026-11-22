using UnityEngine;

public class MoodSystem : MonoBehaviour
{
    public event System.Action<float> OnMoodChanged;

    [SerializeField] private float max = 100f;
    [SerializeField] private float current = 70f;

    public float Value01 => current / max;

    public void Change(float amount)
    {
        current = Mathf.Clamp(current + amount, 0f, max);
        OnMoodChanged?.Invoke(Value01);
    }
}