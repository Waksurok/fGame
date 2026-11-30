using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BackgroundSettings : MonoBehaviour
{
    [SerializeField] private GameObject background;
    [SerializeField] private float changeTransparency_From;
    [SerializeField] private float changeTransparency_To;
    [SerializeField] private float changeTransparency_Duration;
    [SerializeField] private float nextSpeed;
    public static bool cantClick = false;
    private Image image;

    void Awake()
    {
        image = background.GetComponent<Image>();
        StopAllCoroutines();
        background.SetActive(true);
        StartCoroutine(ChangeTransparency(changeTransparency_From, changeTransparency_To, changeTransparency_Duration));
    }
    void Update()
    {
        if (background.activeSelf && !cantClick)
        {
            cantClick = true;
        }
        if (!background.activeSelf && cantClick)
        {
            cantClick = false;
        }
    }

    private IEnumerator ChangeTransparency(float from, float to, float duration)
    {
        Color color = image.color;
        color.a = from;
        image.color = color;
        float time = 0f;
        while (time < duration && color.a > 0.7f)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(from, to, time / duration);
            image.color = color;
            yield return null;
        }
        time = 0f;
        float forNext = color.a;
        while (time < duration && color.a > 0.1f)
        {
            time += Time.deltaTime;
            color.a = Mathf.Lerp(forNext, to, time / duration * nextSpeed);
            image.color = color;
            yield return null;
        }
        color.a = to;
        image.color = color;
        background.SetActive(false);
    }
}
