using UnityEngine;
using UnityEditor;

/// <summary>
/// 좀비 설정을 도와주는 에디터 유틸리티
/// </summary>
public class ZombieSetupHelper : EditorWindow
{
    private GameObject zombiePrefab;
    private int zombieCount = 5;
    private float spawnRadius = 10f;
    
    [MenuItem("Tools/Zombie Setup Helper")]
    public static void ShowWindow()
    {
        GetWindow<ZombieSetupHelper>("좀비 설정 도우미");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("좀비 빠른 설정", EditorStyles.boldLabel);
        
        EditorGUILayout.Space();
        
        GUILayout.Label("1. 플레이어 생성", EditorStyles.boldLabel);
        if (GUILayout.Button("플레이어 생성"))
        {
            CreatePlayer();
        }
        
        EditorGUILayout.Space();
        
        GUILayout.Label("2. 좀비 프리팹 생성", EditorStyles.boldLabel);
        if (GUILayout.Button("좀비 프리팹 생성"))
        {
            CreateZombiePrefab();
        }
        
        EditorGUILayout.Space();
        
        GUILayout.Label("3. 좀비 스포너 설정", EditorStyles.boldLabel);
        zombiePrefab = (GameObject)EditorGUILayout.ObjectField("좀비 프리팹", zombiePrefab, typeof(GameObject), false);
        zombieCount = EditorGUILayout.IntField("좀비 개수", zombieCount);
        spawnRadius = EditorGUILayout.FloatField("스폰 반경", spawnRadius);
        
        if (GUILayout.Button("좀비 스포너 생성"))
        {
            CreateZombieSpawner();
        }
        
        EditorGUILayout.Space();
        
        GUILayout.Label("4. 완전한 씬 설정", EditorStyles.boldLabel);
        if (GUILayout.Button("전체 씬 자동 설정"))
        {
            SetupCompleteScene();
        }
    }
    
    private void CreatePlayer()
    {
        // 플레이어 오브젝트 생성
        GameObject player = new GameObject("Player");
        player.transform.position = Vector3.zero;
        
        // 시각적 표현 추가
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = Vector3.up;
        visual.name = "Visual";
        
        // PlayerController 추가
        player.AddComponent<PlayerController>();
        
        // 카메라 추가
        GameObject cameraObj = new GameObject("Camera");
        cameraObj.transform.SetParent(player.transform);
        cameraObj.transform.localPosition = new Vector3(0, 5, -10);
        cameraObj.transform.LookAt(player.transform);
        Camera cam = cameraObj.AddComponent<Camera>();
        cameraObj.tag = "MainCamera";
        
        Selection.activeGameObject = player;
        Debug.Log("플레이어가 생성되었습니다!");
    }
    
    private GameObject CreateZombiePrefab()
    {
        // 좀비 오브젝트 생성
        GameObject zombie = new GameObject("Zombie");
        
        // 시각적 표현 추가
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.transform.SetParent(zombie.transform);
        visual.transform.localPosition = Vector3.up;
        visual.name = "Visual";
        
        // 색상 변경 (녹색으로)
        Renderer renderer = visual.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = Color.green;
        renderer.material = mat;
        
        // 필수 컴포넌트 추가
        Rigidbody rb = zombie.AddComponent<Rigidbody>();
        rb.mass = 50f;
        
        zombie.AddComponent<Zombie>();
        zombie.AddComponent<LiftableHighlight>();
        
        // Prefab으로 저장
        string prefabPath = "Assets/Prefabs/Zombie.prefab";
        
        // Prefabs 폴더가 없으면 생성
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }
        
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(zombie, prefabPath);
        DestroyImmediate(zombie);
        
        Selection.activeObject = prefab;
        Debug.Log("좀비 프리팹이 생성되었습니다: " + prefabPath);
        
        return prefab;
    }
    
    private void CreateZombieSpawner()
    {
        if (zombiePrefab == null)
        {
            EditorUtility.DisplayDialog("오류", "먼저 좀비 프리팹을 할당해주세요!", "확인");
            return;
        }
        
        GameObject spawner = new GameObject("ZombieSpawner");
        spawner.transform.position = new Vector3(0, 0, 5);
        
        ZombieSpawner spawnerScript = spawner.AddComponent<ZombieSpawner>();
        
        // 리플렉션을 사용하여 private 필드 설정
        var serializedObject = new SerializedObject(spawnerScript);
        serializedObject.FindProperty("zombiePrefab").objectReferenceValue = zombiePrefab;
        serializedObject.FindProperty("zombieCount").intValue = zombieCount;
        serializedObject.FindProperty("spawnRadius").floatValue = spawnRadius;
        serializedObject.ApplyModifiedProperties();
        
        Selection.activeGameObject = spawner;
        Debug.Log("좀비 스포너가 생성되었습니다!");
    }
    
    private void SetupCompleteScene()
    {
        // 기존 오브젝트 확인
        if (GameObject.Find("Player") != null)
        {
            if (!EditorUtility.DisplayDialog("경고", "플레이어가 이미 존재합니다. 계속하시겠습니까?", "예", "아니오"))
            {
                return;
            }
        }
        
        // 1. 플레이어 생성
        CreatePlayer();
        
        // 2. 좀비 프리팹 생성
        GameObject prefab = CreateZombiePrefab();
        
        // 3. 좀비 스포너 생성
        zombiePrefab = prefab;
        CreateZombieSpawner();
        
        // 4. 바닥 생성
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(10, 1, 10);
        
        // 5. 라이트 확인
        if (GameObject.FindObjectOfType<Light>() == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            lightObj.transform.rotation = Quaternion.Euler(50, -30, 0);
        }
        
        Debug.Log("완전한 씬이 설정되었습니다! Play 버튼을 눌러 테스트하세요.");
        EditorUtility.DisplayDialog("완료", "씬 설정이 완료되었습니다!\n\n조작법:\n- WASD: 이동\n- E: 좀비 들기/내려놓기", "확인");
    }
}
