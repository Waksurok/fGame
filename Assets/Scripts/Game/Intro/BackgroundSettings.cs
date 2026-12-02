using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundSettings : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private float duration = 0.5f;
    private bool isRunning;

    void Start()
    {
        StartCoroutine(Fade(1, 0, duration));
    }
    public void RunTransition(Action whileBlack)
    {
        if (isRunning) return;
        StartCoroutine(TransitionRoutine(whileBlack));
    }

    private IEnumerator TransitionRoutine(Action whileBlack)
    {
        isRunning = true;
        PlayerMovement.canMove = false;

        yield return Fade(0f, 1f, duration-1.5f);
        whileBlack?.Invoke();      
        yield return Fade(1f, 0f, duration);

        PlayerMovement.canMove = true;
        isRunning = false;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        Color color = image.color;
        color.a = from;
        image.color = color;
        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(from, to, time / duration);
            image.color = color;
            yield return null;
        }
        color.a = to;
        image.color = color;
    }
}