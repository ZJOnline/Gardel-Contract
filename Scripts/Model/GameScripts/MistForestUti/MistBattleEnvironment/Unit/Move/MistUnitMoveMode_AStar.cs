using ETModel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameClass.MistAStarPathFinding;
/// <summary>
/// 本机玩家A*寻路
/// </summary>
public class MistUnitMoveMode_AStar : MistUnitMoveMode
{
    public override float FrictionFactor { get => _speedFactor.LerpSpeed; set => _speedFactor.LerpSpeed = value; }
    private float CurSpeed => _host.MoveSpeed * _speedFactor.RealValue;
    private LerpValue _speedFactor = new LerpValue();
    private List<Vector2Int> _pathNodeList;
    private float _leftDistance;

    protected override bool OnUpdate()
    {
        if (_isMoving)
        {
            if (_host.IsUnderControl)
            {
                SetIsMoving(false);
                return false;
            }
            _speedFactor.Update();
            UpdateMove();
        }
        else
        {
            _onCheckTouch.Invoke(_host.UnityPosition);
        }
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="targetUnityPos">目标点（unity坐标）</param>
    public void PathTo(Vector2 targetUnityPos)
    {
        Vector2Int srcGridPos = MistUnit.LogicPos2GridPos(_host.Position);
        var result = MistBattleEnvironment.Instance.FindPath(srcGridPos, targetUnityPos, out _pathNodeList);
        OnPathTo(result);
    }

    public void PathTo(Vector2Int targetGridPos)
    {
        Vector2Int srcGridPos = MistUnit.LogicPos2GridPos(_host.Position);
        var result = MistBattleEnvironment.Instance.FindPath(srcGridPos, targetGridPos, out _pathNodeList);
        OnPathTo(result);
    }

    private void OnPathTo(FindingResult result)
    {
        if (result == MistAStarPathFinding.FindingResult.Succ)
        {
            if (_isMoving)
            {
                _pathNodeList.RemoveAt(0);
            }
            SetIsMoving(true);
        }
        else
        {
            SetIsMoving(false);
        }
    }

    private void UpdateMove()
    {
        _leftDistance = CurSpeed * Time.deltaTime;
        while (_leftDistance > 0)
        {
            if (_pathNodeList.Count > 0)
            {
                var pathNodePos = _pathNodeList[0];
                var targetPosition = MistUnit.GridPos2LogicPos(pathNodePos);
                var toward = (targetPosition - _host.Position).normalized;
                var targetDistance = Vector2.Distance(_host.Position, targetPosition);
                if (targetDistance >= _leftDistance)
                {
                    MoveToward(toward, _leftDistance);
                    _leftDistance = 0;
                }
                else
                {
                    MoveToward(toward, targetDistance);
                    _leftDistance -= targetDistance;
                    _pathNodeList.RemoveAt(0);
                }
            }
            else
            {
                SetIsMoving(false);
                break;
            }
        }
    }

    private void MoveToward(Vector2 direct, float distance)
    {
        _host.Toward = direct;
        var isCollide = MoveCheckObstructByDistance(direct, distance);
        if (isCollide)
        {
            SetIsMoving(false);
        }
    }

    private void SetIsMoving(bool isMoving)
    {
        //从运动到静止,重置一次碰撞冷却,立即发起一次碰撞检测
        bool isDynamicToStatic = _isMoving && !isMoving;
        if (isDynamicToStatic)
        {
            _host.ClearTouchCoolDownList();
        }
        _speedFactor.TargetValue = isMoving ? 1 : 0;
        _isMoving = isMoving;
        if (isDynamicToStatic)
        {
            _onCheckTouch.Invoke(_host.UnityPosition);
        }

    }


    public override void Abort(MistMoveAbortReason reason)
    {
        base.Abort(reason);
        SetIsMoving(false);
    }
}
