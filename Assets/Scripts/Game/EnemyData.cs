using UnityEngine;

[CreateAssetMenu(menuName = "Enemies/Enemy")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public float maxhp = 100;
    public float damage;
    public Sprite sprite;
    public bool canBeMercied;
}