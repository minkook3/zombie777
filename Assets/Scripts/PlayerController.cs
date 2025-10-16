using UnityEngine;

/// <summary>
/// 플레이어 컨트롤러 - 좀비를 들고 내려놓을 수 있습니다
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    
    [Header("들어올리기 설정")]
    [SerializeField] private float pickupRange = 3f;
    [SerializeField] private KeyCode liftKey = KeyCode.E;
    [SerializeField] private LayerMask liftableLayer;
    
    private ILiftable currentLiftedObject;
    private Camera mainCamera;
    
    private void Awake()
    {
        mainCamera = Camera.main;
    }
    
    private void Update()
    {
        HandleMovement();
        HandleLifting();
    }
    
    /// <summary>
    /// 플레이어 이동 처리
    /// </summary>
    private void HandleMovement()
    {
        // WASD 입력
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        Vector3 moveDirection = new Vector3(horizontal, 0, vertical).normalized;
        
        if (moveDirection.magnitude >= 0.1f)
        {
            // 이동
            transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.World);
            
            // 회전
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
    
    /// <summary>
    /// 좀비 들기/내려놓기 처리
    /// </summary>
    private void HandleLifting()
    {
        if (Input.GetKeyDown(liftKey))
        {
            if (currentLiftedObject != null)
            {
                // 들고 있는 오브젝트 내려놓기
                DropObject();
            }
            else
            {
                // 가까운 오브젝트 들어올리기
                TryLiftNearestObject();
            }
        }
    }
    
    /// <summary>
    /// 가장 가까운 들 수 있는 오브젝트를 찾아 들어올립니다
    /// </summary>
    private void TryLiftNearestObject()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, pickupRange);
        ILiftable nearestLiftable = null;
        float nearestDistance = float.MaxValue;
        
        foreach (Collider collider in hitColliders)
        {
            ILiftable liftable = collider.GetComponent<ILiftable>();
            
            if (liftable != null && !liftable.IsLifted)
            {
                float distance = Vector3.Distance(transform.position, collider.transform.position);
                
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestLiftable = liftable;
                }
            }
        }
        
        if (nearestLiftable != null)
        {
            LiftObject(nearestLiftable);
        }
        else
        {
            Debug.Log("주변에 들 수 있는 오브젝트가 없습니다.");
        }
    }
    
    /// <summary>
    /// 오브젝트를 들어올립니다
    /// </summary>
    private void LiftObject(ILiftable liftable)
    {
        currentLiftedObject = liftable;
        currentLiftedObject.Lift(transform);
        Debug.Log("오브젝트를 들어올렸습니다!");
    }
    
    /// <summary>
    /// 들고 있는 오브젝트를 내려놓습니다
    /// </summary>
    private void DropObject()
    {
        if (currentLiftedObject != null)
        {
            currentLiftedObject.Drop();
            currentLiftedObject = null;
            Debug.Log("오브젝트를 내려놓았습니다!");
        }
    }
    
    /// <summary>
    /// 디버그용 기즈모 그리기
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // 들어올리기 범위 표시
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}
