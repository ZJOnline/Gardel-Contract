using ETModel;
using ETModel.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public sealed class PlayerUnit : MovableUnit
    {
        private static readonly float TAKEBAG_CD = 0.1f;

        public override bool IsLocalUnit => IsLocalPlayer;
        public long PlayerId => GetPropertyValueLong(MistUnitPropTypeEnum.MuptPlayerId);
        public bool EnableUseItem => !IsUnderControl && !IsInSafeRegion;
        public bool IsRobotPlayer => GetPropertyValueBool(MistUnitPropTypeEnum.MuptIsRobotPlayer);
        public long TheCallerId => GetPropertyValueLong(MistUnitPropTypeEnum.MuptTeamInvokerId);
        /// <summary> 资源袋吸收范围 </summary>
        public float BagIntakeRadius => GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptBagIntakeRadius);
        public MistAttackModeEnum AttackMode => (MistAttackModeEnum)GetPropertyValueInt(MistUnitPropTypeEnum.MuptPlayerAttackMode);
        public bool CanExitSafeRegion => !GetPropertyValueBool(MistUnitPropTypeEnum.MuptIsPunishing) && !GetPropertyValueBool(MistUnitPropTypeEnum.MuptReadStateFlag);
        public bool IsLocalPlayer
        {
            get
            {
                return MistBattleEnvironment.Instance == null ?
                  false :
                  MistBattleEnvironment.Instance.LocalPlayerId == this.PlayerId;
            }
        }

        private bool m_isInSafeRegion;
        public bool IsInSafeRegion
        {
            get { return m_isInSafeRegion; }
            private set
            {
                if (m_isInSafeRegion == value) return;
                m_isInSafeRegion = value;
                EventManager.Dispatch(EventId.OnMistUnitSafeRegionStateChanged, UnitId);
            }
        }

        public bool CanSummonEvil => JewelryCount >= GameVipSeting.Mist_CallBossSummonnum;

        /// <summary> 指示该对象是否是本机玩家的敌人(非同阵营) </summary>
        public bool IsEnemy
        {
            get
            {
                if (MistBattleEnvironment.Instance != null && MistBattleEnvironment.Instance.LocalPlayer != null)
                {
                    return MistBattleEnvironment.Instance.LocalPlayer.Group != Group;
                }

                return false;
            }
        }


        /// <summary> 指示该玩家是否处于等待Boss降临阶段 </summary>
        public bool IsBossWaiting { get { return BuffSlot.HasBuff(MistBuffId.BOSS_KEY); } }
        /// <summary> 该玩家等待Boss降临阶段倒计时 </summary>
        public float BossWaitingRemainTime
        {
            get
            {
                if (IsBossWaiting)
                {
                    return BuffSlot.GetBuff(MistBuffId.BOSS_KEY).CurrentLife;
                }

                return default;
            }
        }
        /// <summary> 该玩家等待Boss降临阶段倒计时百分比 </summary>
        public float BossWaitingRemainTimePer
        {
            get
            {
                if (IsBossWaiting)
                {
                    return BuffSlot.GetBuff(MistBuffId.BOSS_KEY).LifePer;
                }

                return default;
            }
        }

        /// <summary>
        /// 是否被通缉
        /// </summary>
        public bool BeWanted { get { return BuffSlot.HasBuff(MistBuffId.BE_WANTED); } }
        /// <summary> 该玩家通缉倒计时 </summary>
        public float BeWantedRemainTime
        {
            get
            {
                if (BeWanted)
                {
                    return BuffSlot.GetBuff(MistBuffId.BE_WANTED).CurrentLife;
                }

                return default;
            }
        }
        /// <summary> 该玩家通缉倒计时百分比 </summary>
        public float BeWantedRemainTimePer
        {
            get
            {
                if (BeWanted)
                {
                    return BuffSlot.GetBuff(MistBuffId.BE_WANTED).LifePer;
                }

                return default;
            }
        }

        public override int ObstructLayerMask
        {
            get
            {
                var obstructLayerMask = base.ObstructLayerMask;
                if (IsBossWaiting || (AttackMode == MistAttackModeEnum.EameAttack && !EnableCancelAttack))
                    obstructLayerMask |= (1 << MistBattleEnvironment.SAFEREGION_LAYER);
                if (!CanExitSafeRegion)
                    obstructLayerMask |= (1 << MistBattleEnvironment.SAFEREGION_CAGE_LAYER);
                return obstructLayerMask;
            }
        }


        /// <summary> 道具背包 </summary>
        public PlayerItemBag ItemBag { get; private set; }

        /// <summary> 战争迷雾范围 </summary>
        public float LightRange => MistBattleEnvironment.MistLightRange * LightRangeFactor;
        /// <summary> 战争迷雾范围系数 </summary>
        public float LightRangeFactor => GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptLightRangeFactor);

        /// <summary> 玩家能进入的最大层数 </summary>
        public int UnLockedLevel => GetPropertyValueInt(MistUnitPropTypeEnum.MuptPermitLevel);

        /// <summary> 迷宫玩法玩家当前层数 </summary>
        public int MazeLevel => GetPropertyValueInt(MistUnitPropTypeEnum.MuptMazeAreaLevel);
        /// <summary> 玩家身上宝珠数量 </summary>
        public int JewelryCount => GetPropertyValueInt(MistUnitPropTypeEnum.MuptJewelryCount);
        /// <summary> 隐藏魔物id </summary>
        public int HiddenEvilId => GetPropertyValueInt(MistUnitPropTypeEnum.MuptHiddenEvilId);
        /// <summary> 隐藏魔物过期时间 </summary>
        public long HiddenEvilExpireTime => GetPropertyValueLong(MistUnitPropTypeEnum.MuptHiddenEvilExpireTime);
        public long OpeningAreaBoxId => GetPropertyValueLong(MistUnitPropTypeEnum.MuptOpeningAreaBoxId);
        public int LavaBadgeCount => GetPropertyValueInt(MistUnitPropTypeEnum.MuptLavaBadgeCount);
        public int OpenedFateDoorIndex => GetPropertyValueInt(MistUnitPropTypeEnum.MuptFateDoorIndex);
        public bool WaitingDeadState => GetPropertyValueBool(MistUnitPropTypeEnum.MuptWaitingDeadState);
        public bool IsWaitingComfirmSwitchMap { get; set; }
        /// <summary> 指示玩家是否可以从对决模式中切换到其他模式 </summary>
        public bool EnableCancelAttack
        {
            get
            {
                var serverTime = MistBattleEnvironment.ServerTimeGetter.Invoke();
                var timestamp = GetPropertyValueLong(MistUnitPropTypeEnum.MuptChangeAttackModeExpire);
                var cancelTime = MonoCommonTools.SecTimestampToDateTimeMono(timestamp);

                return serverTime >= cancelTime;
            }
        }

        /// <summary> 获取取消对决模式CD时间(秒) </summary>
        public int RemainCancelAttackCD
        {
            get
            {
                var serverTime = MistBattleEnvironment.ServerTimeGetter.Invoke();
                var timestamp = GetPropertyValueLong(MistUnitPropTypeEnum.MuptChangeAttackModeExpire);
                var cancelTime = MonoCommonTools.SecTimestampToDateTimeMono(timestamp);

                return (int)(cancelTime - serverTime).TotalSeconds;
            }
        }


        public PlayerUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);

            ItemBag = new PlayerItemBag(this);
            InitInSafeRegion();
        }

        public override void Dismiss()
        {
            base.Dismiss();

            IsInSafeRegion = false;
            m_currentCells = null;
            _cacheTouchedBag.Clear();
            ItemBag = null;
            IsWaitingComfirmSwitchMap = false;
            InCobWeb = false;
            InCobWebStateChanged = null;
        }

        protected override void OnUpdate()
        {
            base.OnUpdate();

            _checkInSafeRegion();
            _checkTouchCell();
            _checkTreasureBag();
            UpdateCobState();
        }

        protected override void RefreshCurMoveMode()
        {
            if (IsLocalUnit)
            {
                switch (MistBattleEnvironment.MoveControlType)
                {
                    case MistMoveControlEnum.MovePad:
                        SelectMoveMode<MistUnitMoveMode_Direct>();
                        break;
                    case MistMoveControlEnum.MouseLine:
                        SelectMoveMode<MistUnitMoveMode_Line>();
                        break;
                    case MistMoveControlEnum.MouseAStar:
                        SelectMoveMode<MistUnitMoveMode_AStar>();
                        break;
                }
            }
        }

        protected override bool IsCanCheckTouch => IsLocalUnit;

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (IsSpringing)
                return false;
            if (toucher is PlayerUnit player && player.IsLocalPlayer)
            {
                if (player.AttackMode != MistAttackModeEnum.EamePeace)
                    return true;
            }

            return false;
        }

        protected override void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            base.OnPropertyChanged(changeProperty, oldValue, newValue);

            if (IsLocalPlayer)
            {
                switch (changeProperty)
                {
                    case MistUnitPropTypeEnum.MuptPlayerAttackMode:
                        EventManager.Dispatch(EventId.OnMistLocalPlayerAttackModeChanged);
                        break;
                    case MistUnitPropTypeEnum.MuptTeamInvokerId:
                        EventManager.Dispatch(EventId.OnMistLocalPlayerBeCalling);
                        break;
                    case MistUnitPropTypeEnum.MuptMazeAreaLevel:
                        EventManager.Dispatch(EventId.OnMistMazeLeveChanged);
                        break;
                    case MistUnitPropTypeEnum.MuptHiddenEvilId:
                        EventManager.Dispatch(EventId.HiddenEvilIdChange);
                        break;
                    case MistUnitPropTypeEnum.MuptHiddenEvilExpireTime:
                        EventManager.Dispatch(EventId.HiddenEvilExpireTimeChange);
                        break;
                    case MistUnitPropTypeEnum.MuptFateDoorIndex:
                        EventManager.Dispatch(EventId.LocalPlayerFateDoorIndexChange);
                        break;
                    case MistUnitPropTypeEnum.MuptWaitingDeadState:
                        EventManager.Dispatch(EventId.OnMistLocalPlayerWaitingDeadState);
                        break;
                    default:
                        break;
                }
            }
        }


        protected override void OnTouchLayer(int layer)
        {
            if (layer == MistBattleEnvironment.SAFEREGION_LAYER)
            {
                if (IsBossWaiting)
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedEnterSafeRegion_WaitBoss);
                else if (AttackMode == MistAttackModeEnum.EameAttack)
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedEnterSafeRegion_InAttackMode);
            }
            else if (layer == MistBattleEnvironment.SAFEREGION_CAGE_LAYER)
            {
                if (GetPropertyValueBool(MistUnitPropTypeEnum.MuptIsPunishing))
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedExitSafeRegion_Penalty);
                }
                else if (GetPropertyValueBool(MistUnitPropTypeEnum.MuptReadStateFlag))
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedExitSafeRegion_ActivityNotStart);
                }
            }
        }

        private bool isInCobLastFrame;
        public bool InCobWeb { get; internal set; }
        public event Action InCobWebStateChanged;
        private void UpdateCobState()
        {
            if (InCobWeb != isInCobLastFrame)
            {
                isInCobLastFrame = InCobWeb;
                InCobWebStateChanged?.Invoke();
            }
            else
            {
                isInCobLastFrame = InCobWeb;
            }
        }

        private void InitInSafeRegion()
        {
            if (!IsLocalPlayer)
                return;
            m_isInSafeRegion = GetInSafeRegion();
        }

        private void _checkInSafeRegion()
        {
            if (!IsLocalPlayer)
                return;
            IsInSafeRegion = GetInSafeRegion();
        }

        private bool GetInSafeRegion()
        {
            var safeRegion = MistBattleEnvironment.Instance.SafeRegion;
            bool isIn =
                Position.x >= safeRegion[0].x &&
                Position.y >= safeRegion[0].y &&
                Position.x <= safeRegion[1].x &&
                Position.y <= safeRegion[1].y;
            return isIn;
        }

        private HashSet<CellObject> m_currentCells;
        private void _checkTouchCell()
        {
            if (MistBattleEnvironment.Instance == null)
            {
                m_currentCells = null;
                return;
            }

            Vector2Int pos = LogicPos2GridPos(Position);
            var targetCells = MistBattleEnvironment.Instance.GetCellByPos(pos);
            if (targetCells == m_currentCells) return;

            if (m_currentCells != null)
            {
                foreach (var currentCell in m_currentCells)
                {
                    if (targetCells == null || !targetCells.Contains(currentCell))
                    {
                        currentCell.OnExist(this);
                    }
                }
            }
            if (targetCells != null)
            {
                foreach (var targetCell in targetCells)
                {
                    if (m_currentCells == null || !m_currentCells.Contains(targetCell))
                    {
                        targetCell.OnEnter(this);
                    }
                }
            }
            m_currentCells = targetCells;
        }


        float takeBagCooldown = TAKEBAG_CD;
        Collider2D[] _cacheHits = new Collider2D[10];
        List<long> _cacheTouchedBag = new List<long>();
        private void _checkTreasureBag()
        {
            takeBagCooldown -= Time.deltaTime;
            if (takeBagCooldown > 0) return;

            _cacheTouchedBag.Clear();
            int hitCount = Physics2D.OverlapCircleNonAlloc(UnityPosition, BagIntakeRadius, _cacheHits, 1 << MistBattleEnvironment.LAYER_MIST_BAG);
            for (int i = 0; i < hitCount; i++)
            {
                var collider = _cacheHits[i];
                var touchTarget = s_env.GetUnitByCollider(collider);
                if (touchTarget == null) continue;
                if (IsBattling) continue;
                if (touchTarget is TreasureBagUnit bag)
                {
                    if (!touchTarget.CanBeTouched(this)) continue;

                    _cacheTouchedBag.Add(bag.UnitId);
                }
            }
            if (_cacheTouchedBag.Count > 0)
                s_env.EventInvoker.SendAbsorbTreasureBag(UnitId, _cacheTouchedBag);

            takeBagCooldown = TAKEBAG_CD;
        }


        public void RaiseItemChanged()
        {
            if (IsLocalPlayer)
                EventManager.Dispatch(EventId.OnMistLocalPlayerItemChanged);
        }

        public void SendEmoji(int emojiId)
        {
            if (MistBattleEnvironment.Instance != null)
                MistBattleEnvironment.Instance.EventInvoker.SendEmoji(UnitId, emojiId);

            if (IsLocalUnit)
                ShowText(emojiId);
        }


        /// <summary>
        /// 管理玩家类型单位的道具槽位
        /// </summary>
        public class PlayerItemBag
        {
            /// <summary> 道具槽位[索引,道具ID] </summary>
            public Dictionary<int, int> ItemSlots = new Dictionary<int, int>();

            /// <summary> 指示玩家附近可打开的商店 </summary>
            public ShopCell OpenableShop { get; set; }

            public PlayerUnit Host { get; }
            public bool IsFull { get; private set; }

            public PlayerItemBag(PlayerUnit Host)
            {
                this.Host = Host;
            }

            /// <summary> 使用道具 </summary>
            /// <param name="itemIndex"></param>
            public void UseItem(int itemIndex)
            {
                if (Host.IsUnderControl) return;

                if (Host.IsInSafeRegion)
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedUseItemInSafeRegion);
                    return;
                }

                if (ItemSlots.TryGetValue(itemIndex, out int itemId))
                {
                    if (itemId == 0) return;

                    if (MistBattleEnvironment.Instance != null)
                        MistBattleEnvironment.Instance.EventInvoker.CastItemSkill(Host.UnitId, itemIndex);
                }
            }

            public int PeekItem(int itemSlot)
            {
                if (ItemSlots.TryGetValue(itemSlot, out int value))
                {
                    return value;
                }

                return 0;
            }

            public void ClearAll()
            {
                ItemSlots.Clear();
                IsFull = false;
            }

            public void ChangeItem(int itemIndex, int itemId, bool playSound)
            {
                var beforeType = ItemSlots.ContainsKey(itemIndex) ? ItemSlots[itemIndex] : 0;

                ItemSlots[itemIndex] = itemId;
                if (playSound)
                {
                    if (beforeType == 0 && itemId != 0)
                    {
                        AudioPlayer.PlaySFX(57, false);
                    }
                }


                UpdateFullState();
            }

            void UpdateFullState()
            {
                IsFull = true;
                for (int i = 0; i < 4; i++)
                {
                    if (PeekItem(i) == 0)
                    {
                        IsFull = false; return;
                    }
                }
            }
        }
    }
}
