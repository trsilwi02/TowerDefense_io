using UnityEngine;

[CreateAssetMenu(menuName = "Waves/EnemyWave")]
public class EnemyWave : ScriptableObject
{
    public GameObject enemyPrefab;
    public int spawnCount;
    public float spawnInterval;
}
