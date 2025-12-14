using ETModel.Proto;
using GameClass;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 路径移动（怪物、机器人）
/// </summary>
public class MistUnitMoveMode_Path : MistUnitMoveMode
{
    public Vector2 MoveTargetPos { private set; get; }
    public Vector2 MoveStartPos { private set; get; }

    private float _realMoveSpeed;
    private List<Vector2> _pathNodeList = new List<Vector2>();
    private float _leftDistance;

    public override bool CanSelectUnderControl => true;
    public override void Dismiss()
    {
        MoveTargetPos = default;
        MoveStartPos = default;

        _pathNodeList.Clear();
        base.Dismiss();
    }

    protected override bool OnUpdate()
    {
        UpdateMove();
        return false;
    }

    public override void Abort(MistMoveAbortReason reason)
    {
        _isMoving = false;
    }

    public void SetMovePath(ProtoVector startPos, RepeatedField<ProtoVector> pathList)
    {
        _isMoving = true;
        _pathNodeList.Clear();
        MoveStartPos = _host.Position;
        var firstPathNode = pathList[0];
        Vector2 startNodePosition = MistUnit.ServerPos2LogicPos(startPos);
        if (firstPathNode.X < 0 || firstPathNode.Y < 0)
        {
            MoveTargetPos = startNodePosition;
            AddPathNode(startNodePosition);
            _realMoveSpeed = _host.MoveSpeed;
        }
        else
        {
            MoveTargetPos = MistUnit.ServerPos2LogicPos(firstPathNode);
            AddPathNodes(pathList);
            float totalDistance = 0;
            for (var i = 0; i < _pathNodeList.Count; i++)
            {
                if (i == 0)
                {
                    totalDistance += Vector2.Distance(_pathNodeList[i], startNodePosition);
                }
                else
                {
                    totalDistance += Vector2.Distance(_pathNodeList[i], _pathNodeList[i - 1]);
                }

            }
            float duration = totalDistance / _host.MoveSpeed;
            float realDistance = 0;
            for (var i = 0; i < _pathNodeList.Count; i++)
            {
                if (i == 0)
                {
                    realDistance += Vector2.Distance(_pathNodeList[i], _host.Position);
                }
                else
                {
                    realDistance += Vector2.Distance(_pathNodeList[i], _pathNodeList[i - 1]);
                }

            }
            _realMoveSpeed = realDistance / duration;
        }
    }

    private void UpdateMove()
    {
        if (!_isMoving)
            return;
        _leftDistance = _realMoveSpeed * Time.deltaTime;
        while (_leftDistance > 0)
        {
            if (_pathNodeList.Count > 0)
            {
                var pathNodePos = _pathNodeList[0];
                _host.Toward = (pathNodePos - _host.Position).normalized;
                var distance = Vector2.Distance(pathNodePos, _host.Position);
                if (distance >= _leftDistance)
                {
                    SetPosition(_host.Position + _leftDistance * _host.Toward);
                    _leftDistance = 0;
                }
                else
                {
                    SetPosition(pathNodePos);
                    _leftDistance -= distance;
                    _pathNodeList.RemoveAt(0);
                }
            }
            else
            {
                _isMoving = false;
                break;
            }
        }
    }

    private void SetPosition(Vector2 pos)
    {
        _host.Position = pos;
        _onCheckTouch(pos);
    }

    private void AddPathNode(Vector2 pos)
    {
        _pathNodeList.Add(pos);
    }

    private void AddPathNodes(RepeatedField<ProtoVector> nodeList)
    {
        for (var i = 0; i < nodeList.Count; i++)
        {
            AddPathNode(MistUnit.ServerPos2LogicPos(nodeList[i]));
        }
    }
}
