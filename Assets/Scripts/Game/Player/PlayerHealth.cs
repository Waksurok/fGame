using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public event Action<float> OnHealthChanged;

    [SerializeField] private float max = 100;
    [SerializeField] private float startHp;
    public float Value01 => GameState.Instance.hp/max;
    void Awake()
    {
        GameState.Instance.hp = Math.Clamp(startHp, 0f, max);;
    }

    public void Change(float amount)
    {
       
        GameState.Instance.hp = Math.Clamp(GameState.Instance.hp + amount, 0f, max);
        OnHealthChanged?.Invoke(Value01);
    }
    public void FullHP()
    {
        GameState.Instance.hp = max;
        OnHealthChanged?.Invoke(Value01);
    }
}