using UnityEngine;
/// <summary>
/// 战斗地图层
/// 目前主要用于控制地图层移动速度
/// </summary>
public class FightMapLayer : MonoBehaviour
{
    private Transform _target;
    private float _fixTargetX;
    private float _targetSpeed;
    private float _selfSpeed;
    
    private Transform _self;
    private void Awake()
    {
        _self = transform;
    }

    void LateUpdate()
    {
        if(_target != null)
            _self.position = new Vector3(- (_selfSpeed - _targetSpeed)/_targetSpeed * (_target.position.x - _fixTargetX), _self.position.y);
    }

    public void Init(Transform target, float targetSpeed, float selfSpeed)
    {
        _target = target;
        _fixTargetX = target.position.x;
        _targetSpeed = targetSpeed;
        _selfSpeed = selfSpeed;
    }

    public void UpdateSpeed(float targetSpeed, float selfSpeed)
    {
        _targetSpeed = targetSpeed;
        _selfSpeed = selfSpeed;
    }

    public void ResetPos()
    {
        transform.position = Vector3.zero;
    }
}
