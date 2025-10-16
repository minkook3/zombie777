using UnityEngine;

/// <summary>
/// 들어올릴 수 있는 오브젝트를 위한 인터페이스
/// </summary>
public interface ILiftable
{
    /// <summary>
    /// 오브젝트를 들어올립니다
    /// </summary>
    void Lift(Transform holder);
    
    /// <summary>
    /// 오브젝트를 내려놓습니다
    /// </summary>
    void Drop();
    
    /// <summary>
    /// 현재 들려있는지 여부
    /// </summary>
    bool IsLifted { get; }
    
    /// <summary>
    /// 오브젝트의 Transform
    /// </summary>
    Transform Transform { get; }
}
