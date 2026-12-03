using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public event Action<float> OnHealthChanged;

    [SerializeField] private float max = 100;
    [SerializeField] private float current = 100;
    public float Value01 => current/max;
    void Awake()
    {
        current = max;
    }
    void Update()
    {
        if (GameState.Instance.hp != current)
        {
            GameState.Instance.hp = current;
        }
    }

    public void Change(float amount)
    {
        current = Math.Clamp(current + amount, 0f, max);
        GameState.Instance.hp = current;
        OnHealthChanged?.Invoke(Value01);
    }
}