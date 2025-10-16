using UnityEngine;

/// <summary>
/// 좀비 스포너 - 여러 좀비를 자동으로 생성합니다
/// </summary>
public class ZombieSpawner : MonoBehaviour
{
    [Header("스폰 설정")]
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private int zombieCount = 5;
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private bool spawnOnStart = true;
    
    private void Start()
    {
        if (spawnOnStart)
        {
            SpawnZombies();
        }
    }
    
    /// <summary>
    /// 좀비들을 생성합니다
    /// </summary>
    public void SpawnZombies()
    {
        for (int i = 0; i < zombieCount; i++)
        {
            Vector3 randomPosition = transform.position + Random.insideUnitSphere * spawnRadius;
            randomPosition.y = transform.position.y; // Y 위치는 스포너와 동일하게
            
            GameObject zombie = Instantiate(zombiePrefab, randomPosition, Quaternion.identity);
            zombie.name = $"Zombie_{i + 1}";
        }
        
        Debug.Log($"{zombieCount}마리의 좀비를 생성했습니다!");
    }
    
    /// <summary>
    /// 디버그용 기즈모 그리기
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
