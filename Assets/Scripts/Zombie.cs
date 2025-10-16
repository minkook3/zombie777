using UnityEngine;

/// <summary>
/// 좀비 클래스 - 모든 좀비는 들어올릴 수 있습니다
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Zombie : MonoBehaviour, ILiftable
{
    [Header("좀비 설정")]
    [SerializeField] private float health = 100f;
    [SerializeField] private float moveSpeed = 2f;
    
    [Header("들어올리기 설정")]
    [SerializeField] private Vector3 liftOffset = new Vector3(0, 1.5f, 1f);
    [SerializeField] private float liftSmoothSpeed = 10f;
    
    private Rigidbody rb;
    private bool isLifted = false;
    private Transform holder;
    private Vector3 originalScale;
    
    public bool IsLifted => isLifted;
    public Transform Transform => transform;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        originalScale = transform.localScale;
    }
    
    private void Update()
    {
        if (isLifted && holder != null)
        {
            // 들고 있는 사람의 위치를 따라갑니다
            Vector3 targetPosition = holder.position + holder.forward * liftOffset.z + 
                                    holder.up * liftOffset.y + 
                                    holder.right * liftOffset.x;
            transform.position = Vector3.Lerp(transform.position, targetPosition, liftSmoothSpeed * Time.deltaTime);
            
            // 들고 있는 사람의 방향을 따라갑니다
            transform.rotation = Quaternion.Lerp(transform.rotation, holder.rotation, liftSmoothSpeed * Time.deltaTime);
        }
    }
    
    /// <summary>
    /// 좀비를 들어올립니다
    /// </summary>
    public void Lift(Transform newHolder)
    {
        if (isLifted) return;
        
        isLifted = true;
        holder = newHolder;
        
        // 물리 효과 비활성화
        rb.isKinematic = true;
        rb.useGravity = false;
        
        Debug.Log($"좀비 {gameObject.name}를 들어올렸습니다!");
    }
    
    /// <summary>
    /// 좀비를 내려놓습니다
    /// </summary>
    public void Drop()
    {
        if (!isLifted) return;
        
        isLifted = false;
        holder = null;
        
        // 물리 효과 활성화
        rb.isKinematic = false;
        rb.useGravity = true;
        
        Debug.Log($"좀비 {gameObject.name}를 내려놓았습니다!");
    }
    
    /// <summary>
    /// 좀비가 데미지를 받습니다
    /// </summary>
    public void TakeDamage(float damage)
    {
        health -= damage;
        
        if (health <= 0)
        {
            Die();
        }
    }
    
    /// <summary>
    /// 좀비가 죽습니다
    /// </summary>
    private void Die()
    {
        if (isLifted)
        {
            Drop();
        }
        
        Debug.Log($"좀비 {gameObject.name}가 죽었습니다!");
        // 여기에 죽음 효과, 애니메이션 등을 추가할 수 있습니다
        Destroy(gameObject, 2f);
    }
}
