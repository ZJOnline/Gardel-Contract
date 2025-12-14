using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive.LiveObjectCtrl.Path
{
    public enum PathMode
    {
        AStar,
        Line,
    }

    public class LogicPathCtrl : LiveObjectCtrlBase
    {
        private bool _isPathing;
        private Fix64 _speed;

        private bool _isIgnorObstacle;
        private PathMode _pathMode;
        private FixVector3 _targetPos;

        //a star寻路
        private List<IntVector2> _pathNodeList;
        private Fix64 _distancePerFrame;
        private Fix64 _sqrDistancePerFrame;
        private Fix64 _leftDistance;


        //直线寻路
        private static Fix64 SqrLinePathGap = (Fix64)0.25;//0.5*0.5
        private static Fix64 ADJUST_DISTANCE = (Fix64)5;

        public LogicPathCtrl(LogicLiveObject logicObject) : base(logicObject)
        {
        }

        protected override void OnDispose()
        {
            _isPathing = false;
        }



        protected override void OnUpdate(Fix64 deltaTime)
        {
            if (_isPathing)
            {
                if (_pathMode == PathMode.Line)
                {
                    UpdateLinePath(deltaTime);
                }
                else
                {
                    UpdateAStarPath(deltaTime);
                }
            }
        }

        private void UpdateLinePath(Fix64 deltaTime)
        {
            var sqrDistance = FixVector3.SqrDistance(LogicLiveObject.LogicPos, _targetPos);
            if (sqrDistance <= SqrLinePathGap)
            {
                StopPath();
            }
            else
            {
                if (sqrDistance <= _sqrDistancePerFrame)
                {
                    LogicLiveObject.ChangePosSmooth(_targetPos);
                    StopPath();
                }
                else
                {
                    FixVector3 dir = (_targetPos - LogicLiveObject.LogicPos).GetNormalized();
                    LogicLiveObject.ChangePosSmooth(LogicLiveObject.LogicPos + dir * _distancePerFrame);
                }
            }
        }


        private void UpdateAStarPath(Fix64 deltaTime)
        {
            _leftDistance = _distancePerFrame;
            while (_leftDistance > Fix64.Zero)
            {
                if (_pathMode != PathMode.AStar)
                    break;
                if (_pathNodeList.Count > 0)
                {
                    var pathNodePos = _pathNodeList[0];
                    var pathNodeLogicPos = LogicLiveObject.BattleLogic.PathContext.GetLogicPosByTilePos(pathNodePos);

                    //改变转向
                    LogicLiveObject.FaceTo(pathNodeLogicPos.x);

                    //改变位置
                    var sqrDistance = FixVector3.SqrDistance(LogicLiveObject.LogicPos, pathNodeLogicPos);
                    if (sqrDistance >= _leftDistance * _leftDistance)
                    {
                        var moveDistance = (pathNodeLogicPos - LogicLiveObject.LogicPos).GetNormalized() * _leftDistance;
                        var newLogicPos = LogicLiveObject.LogicPos + moveDistance;
                        var newTilePos = LogicLiveObject.BattleLogic.PathContext.GetTilePosByLogicPos(newLogicPos);
                        //if (LogicLiveObject.BattleLogic.PathContext.IsTileWalkableExclude(newTilePos, LogicLiveObject.PathTileSize, LogicLiveObject))
                        //{
                        LogicLiveObject.ChangePosSmooth(newLogicPos);
                        _leftDistance = Fix64.Zero;
                        //}
                        //else
                        //{
                        //    StopPath();
                        //    break;
                        //}
                    }
                    else
                    {
                        //if (LogicLiveObject.BattleLogic.PathContext.IsTileWalkableExclude(pathNodePos, LogicLiveObject.PathTileSize, LogicLiveObject))
                        //{
                        LogicLiveObject.ChangePosSmooth(pathNodeLogicPos);
                        _leftDistance -= Fix64.Sqrt(sqrDistance);
                        _pathNodeList.RemoveAt(0);
                        //}
                        //else
                        //{
                        //    StopPath();
                        //    break;
                        //}
                    }
                }
                else
                {
                    IntVector2 curTilePos = LogicLiveObject.BattleLogic.PathContext.GetTilePosByLogicPos(LogicLiveObject.LogicPos);
                    IntVector2 tarTilePos = LogicLiveObject.BattleLogic.PathContext.GetTilePosByLogicPos(_targetPos);
                    if (curTilePos == tarTilePos)
                    {
                        LogicLiveObject.ChangePosSmooth(_targetPos);
                    }
                    StopPath();
                    break;
                }
            }
        }

        internal void InitPathCtrl(Fix64 speed)
        {
            SetSpeed(speed);
        }

        internal void SetSpeed(Fix64 speed)
        {
            _speed = speed;
            _distancePerFrame = _speed * GameDefine.TimePerFrame;
            _sqrDistancePerFrame = _distancePerFrame * _distancePerFrame;
        }

        internal bool PathTo(FixVector3 targetPos)
        {
            targetPos = AdjustTargetPos(targetPos);
            //当前位置已在目标点
            if (LogicLiveObject.LogicPos == targetPos)
            {
                StopPath();
                return false;
            }

            _targetPos = targetPos;
            IntVector2 curTilePos = LogicLiveObject.BattleLogic.PathContext.GetTilePosByLogicPos(LogicLiveObject.LogicPos);
            IntVector2 tarTilePos = LogicLiveObject.BattleLogic.PathContext.GetTilePosByLogicPos(targetPos);
            //当前位置和目标点在同一个格子 或者 在阻挡上， 忽略阻挡寻路
            if (curTilePos == tarTilePos || LogicLiveObject.BattleLogic.PathContext.IsInDynamicObstacle(LogicLiveObject))
            {
                IsIgnorObstacle = true;
                LogicLiveObject.FaceTo(_targetPos);
                StartPath();
                return true;
            }
            else
            {
                IsIgnorObstacle = false;
                //CustomStopWatch.PairStart("FindPath");
                //Profiler.BeginSample("FindPath");
                _pathNodeList = LogicLiveObject.BattleLogic.PathContext.FindPath(LogicLiveObject, curTilePos, tarTilePos);
                //Profiler.EndSample();
                //CustomStopWatch.PairStop("FindPath");

                //没有路径
                if (_pathNodeList == null || _pathNodeList.Count == 0)
                {
                    StopPath();
                    return false;
                }
                else
                {
                    StartPath();
                    return true;
                }
            }
        }

        private FixVector3 AdjustTargetPos(FixVector3 targetPos)
        {
            FixVector3 realTarPos;
            Fix64 offset = Fix64.Abs(targetPos.x - LogicLiveObject.LogicPosX);
            if (offset > ADJUST_DISTANCE)
            {
                realTarPos = new FixVector3(targetPos.x, Fix64.Zero, LogicLiveObject.LogicPosZ);
            }
            else
            {
                realTarPos = targetPos;
            }
            return realTarPos;
        }


        private void StartPath()
        {
            _isPathing = true;
            LogicLiveObject.CastEvent(LogicObjectEvent.StartPath);
        }

        public void StopPath()
        {
            if (_isPathing)
            {
                _isPathing = false;
                LogicLiveObject.CastEvent(LogicObjectEvent.StopPath);
            }
        }

        public bool IsPathing => _isPathing;

        public bool IsIgnorObstacle
        {
            get
            {
                return _isIgnorObstacle;
            }
            private set
            {
                _isIgnorObstacle = value;
                if (_isIgnorObstacle)
                {
                    _pathMode = PathMode.Line;
                }
                else
                {
                    _pathMode = PathMode.AStar;
                }
            }
        }
    }
}
