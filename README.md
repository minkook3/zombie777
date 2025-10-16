# 좀비 들어올리기 시스템 (Zombie Lifting System)

Unity에서 모든 좀비를 들어올릴 수 있는 시스템입니다.

## 📋 기능

- ✅ **모든 좀비 들어올리기 가능**: 모든 좀비는 `ILiftable` 인터페이스를 구현하여 들 수 있습니다
- ✅ **플레이어 컨트롤**: WASD로 이동, E 키로 좀비 들기/내려놓기
- ✅ **자동 좀비 스폰**: `ZombieSpawner`를 사용하여 여러 좀비를 자동으로 생성
- ✅ **하이라이트 효과**: 들 수 있는 오브젝트에 시각적 하이라이트 추가 가능
- ✅ **물리 기반**: Rigidbody를 사용한 자연스러운 물리 효과

## 🚀 사용 방법

### 1. Unity 씬 설정

#### 플레이어 설정:
1. 빈 GameObject를 생성하고 이름을 "Player"로 변경
2. `PlayerController.cs` 스크립트 추가
3. 카메라를 플레이어의 자식으로 추가 (선택사항)
4. Capsule 같은 시각적 메시 추가 (선택사항)

#### 좀비 프리팹 만들기:
1. GameObject 생성 → 이름을 "Zombie"로 변경
2. 시각적 메시 추가 (Capsule 또는 모델)
3. `Rigidbody` 컴포넌트 추가
4. `Zombie.cs` 스크립트 추가
5. (선택사항) `LiftableHighlight.cs` 추가로 하이라이트 효과
6. Prefabs 폴더로 드래그하여 프리팹 생성

#### 좀비 스포너 설정:
1. 빈 GameObject 생성 → 이름을 "ZombieSpawner"로 변경
2. `ZombieSpawner.cs` 스크립트 추가
3. Zombie Prefab 필드에 위에서 만든 좀비 프리팹 할당
4. 좀비 개수(Zombie Count)와 스폰 범위(Spawn Radius) 설정

### 2. 컨트롤

- **이동**: WASD 키
- **좀비 들기/내려놓기**: E 키
- **범위**: 플레이어 주변 3미터 내 가장 가까운 좀비 자동 선택

### 3. 스크립트 설명

#### `ILiftable.cs`
들어올릴 수 있는 오브젝트를 위한 인터페이스입니다.

#### `Zombie.cs`
좀비 클래스로, `ILiftable` 인터페이스를 구현합니다.
- 모든 좀비는 기본적으로 들어올릴 수 있습니다
- 들어올려진 상태에서는 물리 효과가 비활성화됩니다
- 플레이어의 앞쪽에 부드럽게 따라옵니다

**설정 가능한 파라미터:**
- `Health`: 좀비 체력
- `Move Speed`: 좀비 이동 속도
- `Lift Offset`: 들어올렸을 때 위치 오프셋
- `Lift Smooth Speed`: 들어올렸을 때 따라오는 속도

#### `PlayerController.cs`
플레이어 컨트롤러로 좀비를 들고 내려놓을 수 있습니다.

**설정 가능한 파라미터:**
- `Move Speed`: 플레이어 이동 속도
- `Rotation Speed`: 플레이어 회전 속도
- `Pickup Range`: 들어올리기 가능 범위
- `Lift Key`: 들기/내려놓기 키 (기본: E)

#### `ZombieSpawner.cs`
좀비를 자동으로 생성하는 스포너입니다.

**설정 가능한 파라미터:**
- `Zombie Prefab`: 스폰할 좀비 프리팹
- `Zombie Count`: 생성할 좀비 수
- `Spawn Radius`: 스폰 범위
- `Spawn On Start`: 시작 시 자동 스폰 여부

#### `LiftableHighlight.cs`
들 수 있는 오브젝트에 하이라이트 효과를 추가합니다 (선택사항).

## 🎮 확장 가능성

이 시스템은 쉽게 확장할 수 있습니다:

1. **다른 오브젝트 추가**: `ILiftable` 인터페이스를 구현하면 어떤 오브젝트든 들 수 있습니다
   ```csharp
   public class Box : MonoBehaviour, ILiftable
   {
       // ILiftable 구현
   }
   ```

2. **던지기 기능**: `PlayerController`에 던지기 로직 추가
3. **무게 시스템**: 무거운 오브젝트는 이동 속도 감소
4. **애니메이션**: 들기/내려놓기 애니메이션 추가
5. **UI**: 현재 들고 있는 오브젝트 정보 표시

## 📝 주요 특징

- **모듈식 설계**: `ILiftable` 인터페이스로 확장 가능
- **물리 기반**: Unity Rigidbody 사용
- **디버그 지원**: Scene 뷰에서 범위 표시 (Gizmos)
- **성능 최적화**: 오브젝트 풀링 추가 가능

## 🔧 요구사항

- Unity 2020.3 이상
- Standard Assets (선택사항)

## 💡 팁

1. 좀비가 바닥을 뚫고 떨어지면 Rigidbody의 Collision Detection을 "Continuous"로 설정하세요
2. 더 많은 좀비를 스폰하려면 여러 개의 ZombieSpawner를 배치하세요
3. 좀비 AI를 추가하려면 NavMesh Agent를 사용하세요

---

만든이: Unity Zombie Lifting System
