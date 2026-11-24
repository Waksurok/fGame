using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public event System.Action<float> OnHealthChanged;

    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float current = 100;
    public float Value01 => current/maxHealth;
    void Awake()
    {
        
        current = maxHealth;
    }

    public void Change(float amount)
    {
        current = Math.Clamp(current + amount, 0f, maxHealth);
        OnHealthChanged?.Invoke(Value01);
    }
}
