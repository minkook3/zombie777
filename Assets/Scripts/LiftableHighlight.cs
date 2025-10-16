using UnityEngine;

/// <summary>
/// 들 수 있는 오브젝트 하이라이트 효과
/// </summary>
public class LiftableHighlight : MonoBehaviour
{
    [Header("하이라이트 설정")]
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private float highlightIntensity = 0.3f;
    [SerializeField] private float pulseSpeed = 2f;
    
    private Renderer[] renderers;
    private Material[] originalMaterials;
    private Material[] highlightMaterials;
    private bool isHighlighted = false;
    
    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[renderers.Length];
        highlightMaterials = new Material[renderers.Length];
        
        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].material;
            highlightMaterials[i] = new Material(originalMaterials[i]);
            highlightMaterials[i].EnableKeyword("_EMISSION");
        }
    }
    
    private void Update()
    {
        if (isHighlighted)
        {
            // 펄스 효과
            float emission = Mathf.PingPong(Time.time * pulseSpeed, highlightIntensity);
            
            for (int i = 0; i < renderers.Length; i++)
            {
                highlightMaterials[i].SetColor("_EmissionColor", highlightColor * emission);
                renderers[i].material = highlightMaterials[i];
            }
        }
    }
    
    /// <summary>
    /// 하이라이트 활성화
    /// </summary>
    public void EnableHighlight()
    {
        isHighlighted = true;
    }
    
    /// <summary>
    /// 하이라이트 비활성화
    /// </summary>
    public void DisableHighlight()
    {
        isHighlighted = false;
        
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].material = originalMaterials[i];
        }
    }
    
    private void OnDestroy()
    {
        // 메모리 정리
        foreach (Material mat in highlightMaterials)
        {
            if (mat != null)
            {
                Destroy(mat);
            }
        }
    }
}
