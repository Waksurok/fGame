using UnityEngine;

public class moodsystemtest : MonoBehaviour
{
    [SerializeField] private MoodSystem moodSystem;
    [SerializeField] private float amount = 10;
    private bool enteredToZone = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        enteredToZone = true;
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        enteredToZone = false;
    }

    void FixedUpdate()
    {
        if (enteredToZone) moodSystem.Change(amount * Time.fixedDeltaTime);
    }
}
