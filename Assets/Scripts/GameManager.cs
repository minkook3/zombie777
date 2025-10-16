using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 게임 매니저 - UI와 게임 상태를 관리합니다
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("UI 설정")]
    [SerializeField] private Text infoText;
    [SerializeField] private bool showDebugInfo = true;
    
    private PlayerController player;
    private Zombie[] zombies;
    
    private void Start()
    {
        player = FindObjectOfType<PlayerController>();
        
        // Canvas가 없으면 생성
        if (infoText == null && showDebugInfo)
        {
            CreateDebugUI();
        }
    }
    
    private void Update()
    {
        UpdateZombieList();
        UpdateDebugUI();
        
        // 디버그 키
        if (Input.GetKeyDown(KeyCode.F1))
        {
            showDebugInfo = !showDebugInfo;
            if (infoText != null)
            {
                infoText.gameObject.SetActive(showDebugInfo);
            }
        }
    }
    
    /// <summary>
    /// 좀비 리스트 업데이트
    /// </summary>
    private void UpdateZombieList()
    {
        zombies = FindObjectsOfType<Zombie>();
    }
    
    /// <summary>
    /// 디버그 UI 업데이트
    /// </summary>
    private void UpdateDebugUI()
    {
        if (!showDebugInfo || infoText == null) return;
        
        int totalZombies = zombies.Length;
        int liftedZombies = 0;
        
        foreach (Zombie zombie in zombies)
        {
            if (zombie.IsLifted)
            {
                liftedZombies++;
            }
        }
        
        string info = "=== 좀비 들어올리기 시스템 ===\n\n";
        info += $"전체 좀비: {totalZombies}마리\n";
        info += $"들어올린 좀비: {liftedZombies}마리\n\n";
        info += "조작법:\n";
        info += "- WASD: 이동\n";
        info += "- E: 좀비 들기/내려놓기\n";
        info += "- F1: 정보 표시 토글\n\n";
        info += "상태: ";
        info += liftedZombies > 0 ? "좀비를 들고 있음" : "자유로움";
        
        infoText.text = info;
    }
    
    /// <summary>
    /// 디버그 UI 생성
    /// </summary>
    private void CreateDebugUI()
    {
        // Canvas 생성
        GameObject canvasObj = new GameObject("DebugCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        
        // 텍스트 오브젝트 생성
        GameObject textObj = new GameObject("InfoText");
        textObj.transform.SetParent(canvasObj.transform);
        
        infoText = textObj.AddComponent<Text>();
        infoText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        infoText.fontSize = 16;
        infoText.color = Color.white;
        infoText.alignment = TextAnchor.UpperLeft;
        
        // RectTransform 설정
        RectTransform rectTransform = textObj.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0, 1);
        rectTransform.anchorMax = new Vector2(0, 1);
        rectTransform.pivot = new Vector2(0, 1);
        rectTransform.anchoredPosition = new Vector2(10, -10);
        rectTransform.sizeDelta = new Vector2(400, 300);
        
        // 배경 추가
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(textObj.transform);
        bgObj.transform.SetAsFirstSibling();
        
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0, 0, 0, 0.7f);
        
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = new Vector2(-10, -10);
        bgRect.offsetMax = new Vector2(10, 10);
        
        Debug.Log("디버그 UI가 생성되었습니다!");
    }
}
