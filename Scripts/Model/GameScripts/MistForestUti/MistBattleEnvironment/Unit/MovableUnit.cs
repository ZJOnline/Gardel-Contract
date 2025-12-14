using ETModel.Proto;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class MovableUnit : MistUnit
    {
        protected static MistBattleEnvironment s_env => MistBattleEnvironment.Instance;

        public virtual int ObstructLayerMask => 1 << MistBattleEnvironment.OBSTRUCT_LAYER;

        /// <summary> 移动速度系数 </summary>
        public float MoveSpeedFactor { get; set; }
        /// <summary> 摩擦力系数 </summary>
        public float FrictionFactor
        {
            get
            {
                return _curMoveMode == null ? 1 : _curMoveMode.FrictionFactor;
            }
            set
            {
                if (_curMoveMode != null)
                {
                    _curMoveMode.FrictionFactor = value;
                }
            }
        }
        public float MoveSpeed
        {
            get
            {
                var moveSpeed = GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptSpeed);
                moveSpeed *= MoveSpeedFactor;
                return Mathf.Clamp(moveSpeed, 0, float.MaxValue);
            }
        }

        public Vector2 Toward { get; set; }
        public bool IsMoving => _curMoveMode == null ? false : _curMoveMode.IsMoving;

        /// <summary> 指示该对象是否处于不可控制状态 </summary>
        public bool IsUnderControl =>
            IsSpringing ||
            IsBattling ||
            GetPropertyValueBool(MistUnitPropTypeEnum.MuptIsUnderControl);

        /// <summary> 指示该对象是否处于弹开状态 </summary>
        public bool IsSpringing => _curMoveMode is MistUnitMoveMode_Spring springMode && !springMode.IsFinish;

        /// <summary> 表示玩家是否处于混乱状态 </summary>
        public bool ChaosState => GetPropertyValueBool(MistUnitPropTypeEnum.MuptChaosState);

        private IMistUnitMoveMode _curMoveMode;
        private Dictionary<Type, IMistUnitMoveMode> _moveModeDic = new Dictionary<Type, IMistUnitMoveMode>();
        private RaycastHit2D[] _cacheHitResults = new RaycastHit2D[10];
        private TimeList<long> _touchCoolDownList = new TimeList<long>(1f);
        private HashSet<long> _standTouchSet = new HashSet<long>();

        public MovableUnit(NetPropertyMeta metadata)
            : base(metadata)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);
            ReactiveMoveModes();
            RefreshCurMoveMode();

            Toward = meta.Toward;
            MoveSpeedFactor = 1;
            FrictionFactor = 1;
        }

        public override void Dismiss()
        {
            base.Dismiss();

            m_lastSnapShot = default;
            MoveSpeedFactor = default;
            Toward = default;
            ClearTouchCoolDownList();

            DismissMoveModes();
        }

        private void ReactiveMoveModes()
        {
            foreach (var mode in _moveModeDic.Values)
            {
                ReactiveMoveMode(mode);
            }
        }

        private void DismissMoveModes()
        {
            foreach (var mode in _moveModeDic.Values)
            {
                mode.Dismiss();
            }
        }

        private void ReactiveMoveMode(IMistUnitMoveMode mode)
        {
            mode.Reactive(this, CheckTouch, OnMoveCheckObstruct);
        }

        protected virtual void RefreshCurMoveMode() { }

        protected T SelectMoveMode<T>() where T : IMistUnitMoveMode, new()
        {
            var type = typeof(T);
            if (_curMoveMode == null || _curMoveMode.GetType() != type)
            {
                if (!_moveModeDic.TryGetValue(type, out IMistUnitMoveMode mode))
                {
                    mode = new T();
                    _moveModeDic.Add(type, mode);
                    ReactiveMoveMode(mode);
                }
                if (_curMoveMode == null || !IsUnderControl || mode.CanSelectUnderControl)
                {
                    _curMoveMode?.Abort(MistMoveAbortReason.MoveModeChange);
                    _curMoveMode = mode;
                }
                return (T)mode;
            }
            else
            {
                return (T)_curMoveMode;
            }
        }

        public void AbortMove(MistMoveAbortReason reason)
        {
            _curMoveMode?.Abort(reason);
        }

        /// <summary>
        /// 根据朝向闪现一段距离
        /// </summary>
        /// <param name="v"></param>
        public void Blink(float distance)
        {
            SelectMoveMode<MistUnitMoveMode_Blink>().Blink(distance);
        }

        /// <summary> 根据指定方向和其实移动速度,移动一段距离 </summary>
        /// <param name="toward">弹开方向</param>
        /// <param name="startSpeed">起始移速</param>
        /// <param name="springTime">弹开过程持续时间</param>
        public void Spring(Vector2 toward, float startSpeed, float springTime)
        {
            SelectMoveMode<MistUnitMoveMode_Spring>().Spring(toward, startSpeed, springTime);
        }

        /// <summary>
        /// 通过状态快照数据设置移动方向,通常用于来自网络的玩家的移动的模拟
        /// </summary>
        /// <param name="snap"></param>
        public void SetSnapShot(UnitSnapShot snap)
        {
            if (!IsLocalUnit && !IsSpringing && UnitType != MistUnitTypeEnum.MutGoblin)
            {
                SelectMoveMode<MistUnitMoveMode_Shadow>().SetSnapShot(snap);
            }
        }

        /// <summary>
        /// 设置路径点
        /// </summary>
        public void SetMoveTarget(ProtoVector startPos, RepeatedField<ProtoVector> targetPosList)
        {
            if (IsUnderControl)
                return;
            SelectMoveMode<MistUnitMoveMode_Path>().SetMovePath(startPos, targetPosList);
        }

        /// <summary>
        /// 设置移动方向,当方向给定为0时,停止移动,通常用于本地玩家移动的控制
        /// </summary>
        /// <param name="direct"></param>
        public void SetToward(Vector2 direct)
        {
            if (MistBattleEnvironment.Instance == null || MistBattleEnvironment.Instance.LogicUpdateRemain <= 0) return;
            if (IsLocalUnit)
            {
                SelectMoveMode<MistUnitMoveMode_Direct>().SetToward(direct);
            }
        }


        public void SetTowardEveryFrame(Vector2 direct)
        {
            if (IsLocalUnit)
            {
                SelectMoveMode<MistUnitMoveMode_Direct>().SetTowardEveryFrame(direct);
            }
        }

        public void PathToByLine(Vector2 targetUnityPos)
        {
            SelectMoveMode<MistUnitMoveMode_Line>().PathTo(targetUnityPos);
        }

        public void PathToByLine(Vector2Int targetGridPos)
        {
            Vector2 targetUnityPos = MistUnit.GridPos2UnityPos(targetGridPos);
            SelectMoveMode<MistUnitMoveMode_Line>().PathTo(targetUnityPos);
        }

        public void PathToByAStar(Vector2 targetUnityPos)
        {
            if (MistBattleEnvironment.Instance.IsUnityPosWalkable(targetUnityPos))
            {
                SelectMoveMode<MistUnitMoveMode_AStar>().PathTo(targetUnityPos);

            }
            else
            {
                SelectMoveMode<MistUnitMoveMode_Line>().PathTo(targetUnityPos);
            }
        }

        public void PathToByAStar(Vector2Int targetGridPos)
        {
            SelectMoveMode<MistUnitMoveMode_AStar>().PathTo(targetGridPos);
        }

        protected override void OnUpdate()
        {
            if (_curMoveMode != null && _curMoveMode.Update())
            {
                RefreshCurMoveMode();
            }
            UpdateClearStandTouchSet();
            //不超出地图边界
            Position = new Vector2(Mathf.Clamp(Position.x, LimitXMin, LimitXMax), Mathf.Clamp(Position.y, LimitYMin, LimitYMax));
            base.OnUpdate();
        }

        public void MoveStep(Vector2 direct, float distance, bool isCheckObstruct)
        {
            if (isCheckObstruct)
            {
                UnityPosition = OnMoveCheckObstruct(direct, UnityPosition, distance).Item1;
            }
            else
            {
                Position += direct * distance;
            }
        }

        private (Vector2, bool) OnMoveCheckObstruct(Vector2 direct, Vector2 unityPosition, float distance)
        {
            if (IsLocalUnit)
            {
                return MoveCheckObstruct(direct, unityPosition, distance);
            }
            else
            {
                return MoveNoCheckObstruct(direct, unityPosition, distance);
            }
        }

        private (Vector2, bool) MoveNoCheckObstruct(Vector2 direct, Vector2 unityPosition, float distance)
        {
            unityPosition += direct * distance;
            return (unityPosition, false);
        }

        private (Vector2, bool) MoveCheckObstruct(Vector2 direct, Vector2 unityPosition, float distance)
        {
            var result1 = HoriMove(direct, unityPosition, distance);
            var result2 = VertMove(direct, result1.Item1, distance);
            return (result2.Item1, result2.Item2 || result1.Item2);
        }


        private const float BoxCastOffset = 0.05f;
        private (Vector2, bool) HoriMove(Vector2 direct, Vector2 unityPosition, float distance)
        {
            var hostUnityPosition = UnityPosition;
            var horiDirect = new Vector2(direct.x, 0);
            var horDistance = horiDirect.x * distance;
            var halfRectSizeX = RectSize.x / 2;
            var count = Physics2D.BoxCastNonAlloc(hostUnityPosition, RectSize - new Vector2(0, BoxCastOffset), 0, horiDirect, _cacheHitResults, Mathf.Abs(horDistance), ObstructLayerMask);

            for (int i = 0; i < count; i++)
            {
                var result = _cacheHitResults[i];
                var collider = result.collider;
                if (collider != null)
                {
                    //在阻挡中，挤出去
                    if (collider.OverlapPoint(hostUnityPosition))
                    {
                        if (collider.bounds.center.x > hostUnityPosition.x)
                        {
                            unityPosition.x = collider.bounds.min.x - halfRectSizeX;
                        }
                        else
                        {
                            unityPosition.x = collider.bounds.max.x + halfRectSizeX;
                        }
                        OnTouchLayer(collider.gameObject.layer);
                        return (unityPosition, true);
                    }
                    else
                    {
                        if (Mathf.Abs(result.point.y - unityPosition.y) < RectSize.y / 2f)
                        {
                            var temp = result.point - hostUnityPosition;
                            if (IsSameSign(temp.x, horiDirect.x))//只有相同方向的位置改变适应碰撞检测逻辑
                            {
                                var directX = horiDirect.x > 0 ? 1 : -1;
                                float x = result.point.x - halfRectSizeX * directX;
                                unityPosition.x = x;
                                OnTouchLayer(collider.gameObject.layer);
                                return (unityPosition, true);
                            }
                        }
                    }
                }
            }
            unityPosition.x += horDistance;
            return (unityPosition, false);
        }

        private (Vector2, bool) VertMove(Vector2 direct, Vector2 unityPosition, float distance)
        {
            var hostUnityPosition = UnityPosition;
            var vertDirect = new Vector2(0, direct.y);
            var verDistance = vertDirect.y * distance;
            var halfRectSizeY = RectSize.y / 2;
            int count = Physics2D.BoxCastNonAlloc(UnityPosition, RectSize - new Vector2(BoxCastOffset, 0), 0, vertDirect, _cacheHitResults, Mathf.Abs(verDistance), ObstructLayerMask);
            for (int i = 0; i < count; i++)
            {
                var result = _cacheHitResults[i];
                var collider = result.collider;
                if (collider != null)
                {
                    //在阻挡中，挤出去
                    if (collider.OverlapPoint(hostUnityPosition))
                    {
                        if (collider.bounds.center.y > hostUnityPosition.y)
                        {
                            unityPosition.y = collider.bounds.min.y - halfRectSizeY;
                        }
                        else
                        {
                            unityPosition.y = collider.bounds.max.y + halfRectSizeY;
                        }
                        OnTouchLayer(collider.gameObject.layer);
                        return (unityPosition, true);
                    }
                    else
                    {
                        if (Mathf.Abs(result.point.x - unityPosition.x) < RectSize.x / 2f)
                        {
                            var temp = result.point - hostUnityPosition;
                            if (IsSameSign(temp.y, vertDirect.y))//只有相同方向的位置改变适应碰撞检测逻辑
                            {
                                var directY = vertDirect.y > 0 ? 1 : -1;
                                float y = result.point.y - halfRectSizeY * directY;
                                unityPosition.y = y;
                                OnTouchLayer(collider.gameObject.layer);
                                return (unityPosition, true);
                            }
                        }
                    }
                }
            }
            unityPosition.y += verDistance;
            return (unityPosition, false);
        }

        bool IsSameSign(float num1, float num2)
        {
            return (num1 > 0 && num2 > 0) || (num1 < 0 && num2 < 0);
        }

        private void CheckTouch(Vector2 position)
        {
            if (!IsCanCheckTouch)
                return;
            //读条时没有碰撞逻辑
            if (BuffSlot.ProgressBuff != null) return;

            //与其他Actor碰撞检测
            var distance = position - UnityPosition;
            var resultCount = Physics2D.BoxCastNonAlloc(
                UnityPosition, RectSize, 0, distance.normalized, _cacheHitResults,
                distance.magnitude, 1 << MistBattleEnvironment.LAYER_MIST_ACTOR
                );
            if (resultCount > 0)
            {
                for (int i = 0; i < resultCount; i++)
                {
                    var touchTarget = s_env.GetUnitByCollider(_cacheHitResults[i].collider);
                    if (touchTarget == null) continue;

                    if (touchTarget == this)
                    {
                        continue;
                    }
                    else
                    {
                        if (IsBattling)
                            continue;

                        //下列类型在移动时不触发碰撞逻辑
                        if (CheckStandTouch(touchTarget))
                        {
                            continue;
                        }

                        if (_touchCoolDownList.IsDead(touchTarget.UnitId))
                        {
                            _touchCoolDownList.ContinueTime(touchTarget.UnitId);
                            if (!touchTarget.CanBeTouched(this)) continue;
                            AddToStandTouchList(touchTarget);
                            s_env.EventInvoker.SendTouchTarget(UnitId, touchTarget.UnitId);
                            break;
                        }
                    }
                }
            }
        }

        protected virtual bool CheckStandTouch(MistUnit touchTarget)
        {
            if (touchTarget.IsStandTouch)
            {
                if (IsMoving)
                {
                    return true;
                }
                if (IsLocalUnit && _standTouchSet.Contains(touchTarget.UnitId))
                {
                    return true;
                }
            }
            return false;
        }

        private void AddToStandTouchList(MistUnit touchTarget)
        {
            if (IsLocalUnit && touchTarget.IsStandTouch)
            {
                _standTouchSet.Add(touchTarget.UnitId);
            }
        }

        private void UpdateClearStandTouchSet()
        {
            if (IsLocalUnit && IsMoving && _standTouchSet.Count > 0)
            {
                ClearStandTouchSet();
            }
        }

        private void ClearStandTouchSet()
        {
            _standTouchSet.Clear();
        }


        protected virtual bool IsCanCheckTouch => false;

        public void ClearTouchCoolDownList()
        {
            _touchCoolDownList.Clear();
        }


        SnapShotData m_lastSnapShot;
        // 只使用一个对象,减少gc
        readonly UnitSnapShot m_recycleSnapShot = new UnitSnapShot() { Pos = new ProtoVector(), Toward = new ProtoVector() };
        /// <summary>
        /// 获得状态快照数据,如果状态快照与前一个无变化,返回null
        /// </summary>
        /// <returns></returns>
        public UnitSnapShot GetSnapShot()
        {
            SnapShotData shotData = new SnapShotData()
            {
                isMoving = IsMoving,
                towardX = Toward.x.Float2NetInt(),
                towardY = Toward.y.Float2NetInt(),
                UnitId = UnitId
            };

            if (!IsMoving)
            {
                shotData.posX = Position.x.Float2NetInt();
                shotData.posY = Position.y.Float2NetInt();
            }
            else//预测0.1秒后的位置信息
            {
                var pos = MoveCheckObstruct(Toward, Position, MoveSpeed * 0.1f * Time.deltaTime).Item1;
                shotData.posX = pos.x.Float2NetInt();
                shotData.posY = pos.y.Float2NetInt();
            }

            if (shotData == m_lastSnapShot)
                return null;
            else
                m_lastSnapShot = shotData;

            shotData.ToProto(m_recycleSnapShot);
            m_recycleSnapShot.GameDuration = (long)(MistBattleEnvironment.Instance.GameDurationTime * 1000f);
            return m_recycleSnapShot;
        }

        protected virtual void OnTouchLayer(int layer) { }

#if DEBUG_MISTBATTLE
        public Vector2 MoveStartPos => (_curMoveMode is MistUnitMoveMode_Path path) ? path.MoveStartPos : default;
        public Vector2 MoveTargetPos => (_curMoveMode is MistUnitMoveMode_Path path) ? path.MoveTargetPos : default;
#endif
        struct SnapShotData
        {
            public int posX;
            public int posY;
            public int towardX;
            public int towardY;
            public long UnitId;
            public bool isMoving;

            internal void ToProto(UnitSnapShot snap)
            {
                snap.IsMoving = isMoving;
                snap.Pos.X = posX;
                snap.Pos.Y = posY;
                snap.Toward.X = towardX;
                snap.Toward.Y = towardY;
                snap.UnitId = UnitId;
            }

            public static bool operator ==(SnapShotData left, SnapShotData right)
            {
                if (left.posX != right.posX ||
                    left.posY != right.posY ||
                    left.towardX != right.towardX ||
                    left.UnitId != right.UnitId ||
                    left.isMoving != right.isMoving
                    )
                {
                    return false;
                }
                return true;
            }

            public static bool operator !=(SnapShotData left, SnapShotData right)
            {
                return !(left == right);
            }

            public override bool Equals(object obj)
            {
                if (obj is SnapShotData objSnap)
                    return this == objSnap;

                return false;
            }

            public override int GetHashCode()
            {
                return base.GetHashCode();
            }
        }
    }
}
