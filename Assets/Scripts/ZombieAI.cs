using UnityEngine;

/// <summary>
/// 간단한 좀비 AI - 플레이어를 따라다닙니다
/// </summary>
[RequireComponent(typeof(Zombie))]
public class ZombieAI : MonoBehaviour
{
    [Header("AI 설정")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1f;
    
    private Transform player;
    private Zombie zombie;
    private float lastAttackTime;
    
    private void Awake()
    {
        zombie = GetComponent<Zombie>();
    }
    
    private void Start()
    {
        // 플레이어 찾기
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }
    
    private void Update()
    {
        // 들려있는 동안은 AI 비활성화
        if (zombie.IsLifted || player == null)
        {
            return;
        }
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= detectionRange)
        {
            if (distanceToPlayer > attackRange)
            {
                // 플레이어에게 이동
                MoveTowardsPlayer();
            }
            else
            {
                // 공격 범위 내: 공격
                AttackPlayer();
            }
        }
    }
    
    /// <summary>
    /// 플레이어를 향해 이동합니다
    /// </summary>
    private void MoveTowardsPlayer()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0; // Y축 이동 제거
        
        // 이동
        transform.position += direction * moveSpeed * Time.deltaTime;
        
        // 회전
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
    
    /// <summary>
    /// 플레이어를 공격합니다
    /// </summary>
    private void AttackPlayer()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            Debug.Log($"{gameObject.name}이(가) 플레이어를 공격했습니다!");
            
            // 여기에 실제 공격 로직 추가 가능
            // 예: player.GetComponent<PlayerHealth>()?.TakeDamage(10);
        }
    }
    
    /// <summary>
    /// 디버그용 기즈모 그리기
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // 감지 범위
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        // 공격 범위
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
