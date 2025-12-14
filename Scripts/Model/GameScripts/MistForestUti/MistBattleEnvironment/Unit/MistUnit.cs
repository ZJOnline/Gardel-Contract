using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using System;
using UnityEngine;

namespace GameClass
{
    public class MistUnit : NetPropertyHost
    {
        public event Action<int> OnItemUsed;
        public event Action<string> OnPickedTreasureBag;
        public event Action<int, float> OnShowText;
        public event Action OnEnterBattle;
        public event Action OnExistBattle;
        public event Action OnBattlingTypeChanged;

        public enum BattleingTypeEnum
        {
            None = -1,
            Single = 0, //地图上没有战斗对象
            PVE = 1,
            PVP = 2,
        }

        public enum MistUnitPivotEnum
        {
            Center,
            Bottom,
        }

        public enum BattleSide
        {
            None,
            Center,
            Left,
            Right,
        }

        public long UnitId => GetPropertyValueLong(MistUnitPropTypeEnum.MuptUnitId);
        /// <summary>
        /// 单位类型配置
        /// </summary>
        public MistUnitTypeConfig UnitTypeConfig { private set; get; }
        /// <summary>
        /// 每种单位类型对应的配置Id
        /// </summary>
        public virtual int ConfigId => GetPropertyValueInt(MistUnitPropTypeEnum.MuptUnitConfigId);
        /// <summary>
        /// 每种类型对应的形象配置Id(MistUnitConfig)
        /// </summary>
        public int ImageId => GetPropertyValueInt(MistUnitPropTypeEnum.MuptImageId);

        public virtual bool UseNamePlate => UnitTypeConfig != null ? UnitTypeConfig.usenameplate : false;

        /// <summary>
        /// 单位形象配置
        /// </summary>
        public MistUnitImageConfig UnitImageConfig { private set; get; }
        public Vector2 AvatarScale
        {
            get
            {
                if (UnitImageConfig != null)
                {
                    return UnitImageConfig.scale.Count > 0 ? new Vector2(UnitImageConfig.scale[0], UnitImageConfig.scale[1]) : Vector2.one;
                }
                else
                {
                    return Vector2.one;
                }
            }
        }

        public virtual string ColorName
        {
            get
            {
                string name = MistBattleEnvironment.GetUnitName(UnitType, ImageId);
                if (string.IsNullOrEmpty(name))
                    return name;
                return name.Colored(UnitImageConfig.namecolor);
            }
        }


        /// <summary>
        /// 单位死亡表现配置
        /// </summary>
        public MistUnitPerform DeadPerformConfig { private set; get; }



        /// <summary>
        /// 站立不动时才触发Touch事件
        /// </summary>
        public bool IsStandTouch { private set; get; }

        /// <summary>
        /// 死亡状态是否显示
        /// </summary>
        public bool IsHideByDead;
        /// <summary>
        /// 各种类型独自控制的是否显示
        /// </summary>
        public bool IsHide;
        /// <summary>
        /// 服务端控制的是否显示
        /// </summary>
        public bool IsVisible => !GetPropertyValueBool(MistUnitPropTypeEnum.MuptInvisional);

        /// <summary>
        /// 是否在小地图显示
        /// </summary>
        public virtual bool IsShowInMiniMap => GetPropertyValueBool(MistUnitPropTypeEnum.MuptIsShowInMiniMap);
        public int ScheduleType => GetPropertyValueInt(MistUnitPropTypeEnum.MuptMistScheduleType);
        public virtual bool IsLocalUnit => false;
        public virtual MistUnitPivotEnum Pivot => UnitImageConfig == null ? MistUnitPivotEnum.Center : (MistUnitPivotEnum)UnitImageConfig.pivot;
        public float Width => Mathf.Max(GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptUnitWidth), 1);
        public float Height => Mathf.Max(GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptUnitHeight), 1);
        public float ColliderWidth
        {
            get
            {
                float colliderWidth = GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptVolunmWidth);
                return colliderWidth > 0 ? colliderWidth : Width;
            }
        }
        public float ColliderHeight
        {
            get
            {
                float colliderHeight = GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptVolunmHeight);
                return colliderHeight > 0 ? colliderHeight : Height;
            }
        }
        public float ObstacleWidth => GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptObstacleWidth);
        public float ObstacleHeight => GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptObstacleHeight);
        public float ColliderRadius => GetPropertyValueFlaot(MistUnitPropTypeEnum.MuptVolunmRadius);
        /// <summary 碰撞判定体积(正方形), </summary>
        public readonly Vector2 RectSize = Vector2.one * 0.8f;
        public bool IsRemoved => MistBattleEnvironment.Instance == null || MistBattleEnvironment.Instance.UnitSystem.IsRemoved(this);
        public bool IsAcitivityBoss => this is ActivityBossUnit;
        /// <summary 所在草丛编号 </summary>
        public int GrassGroup => GetPropertyValueInt(MistUnitPropTypeEnum.MuptGrassGroup);
        /// <summary> 所属阵营编号 </summary>
        public int Group => GetPropertyValueInt(MistUnitPropTypeEnum.MuptGroup);
        /// <summary> 是否具有真实视域 </summary>
        public bool TrueSight => GetPropertyValueBool(MistUnitPropTypeEnum.MuptTrueSightEffect);
        public LifeStateEnum LifeState => (LifeStateEnum)GetPropertyValueInt(MistUnitPropTypeEnum.MuptLifeState);
        public int LifeTime => GetPropertyValueInt(MistUnitPropTypeEnum.MuptLifeTime);
        public int RebornTime => GetPropertyValueInt(MistUnitPropTypeEnum.MuptRebornTime);
        public long DeadTimeStamp => GetPropertyValueLong(MistUnitPropTypeEnum.MuptDeadTimeStamp);
        public bool IsShowLifeTimerBar => !GetPropertyValueBool(MistUnitPropTypeEnum.MuptNotShowLifeTimerBar);
        public bool IsProtected => GetPropertyValueBool(MistUnitPropTypeEnum.MuptIsBornProtected);
        /// <summary> 指示战斗位置 </summary>
        private Vector2 BattlingPos => GetPropertyValueVector2(MistUnitPropTypeEnum.MuptBattlingPos);
        /// <summary> 指示战斗目标单位 </summary>
        public long BattlingTargetId => (long)GetPropertyValueLong(MistUnitPropTypeEnum.MuptBattlingTargetId);
        public MistUnit BattlingTarget { get; private set; }
        public BattleSide BattlingSide { get; private set; }
        /// <summary> 指示是否处于战斗状态 </summary>
        public bool IsBattling { get; private set; }
        public bool IsShareReward => GetPropertyValueBool(MistUnitPropTypeEnum.MuptIsShareReward);
        public int NeedStamina => GetPropertyValueInt(MistUnitPropTypeEnum.MuptOpenBoxNeedStamina);
        /// <summary> 仇恨状态 </summary>mi
        public EnumMistWolfState EnmityState => (EnumMistWolfState)GetPropertyValueInt(MistUnitPropTypeEnum.MuptEnmityState);
        public float RemainHpRate => RemainHp / (float)MaxHp;
        public int MaxHp => GetPropertyValueInt(MistUnitPropTypeEnum.MuptUnitMaxHp);
        public int RemainHp => GetPropertyValueInt(MistUnitPropTypeEnum.MuptUnitRemainHp);
        public int NewbieTaskId => GetPropertyValueInt(MistUnitPropTypeEnum.MuptNewbieTaskId);
        public bool IsGuideTaskUnit => NewbieTaskId > 0;
        public int TrailEffectId => GetPropertyValueInt(MistUnitPropTypeEnum.MuptMoveEffectId);

        private BattleingTypeEnum m_battlelingType;
        public BattleingTypeEnum BattlingType
        {
            get { return m_battlelingType; }
            set
            {
                if (m_battlelingType == value) return;
                m_battlelingType = value;

                OnBattlingTypeChanged?.Invoke();
            }
        }

        /// <summary>
        /// 小地图坐标
        /// </summary>
        public Vector2 MiniMapPosition
        {
            get
            {
                int complexBornPosCfgId = GetPropertyValueInt(MistUnitPropTypeEnum.MuptComplexBornPosCfgId);
                if (complexBornPosCfgId > 0)
                {
                    var config = LogicConfigManager.Instance.GetExcelData<MistComboBornPosConfig>()["id"][complexBornPosCfgId];
                    if (config != null)
                    {
                        if (config.centerpos.Count > 1)
                        {
                            Vector2 position = new Vector2(config.centerpos[0], config.centerpos[1]);
                            return LogicPos2UnityPos(position);
                        }
                        else
                        {
                            Log.Error("策划大大，MistComboBornPosConfig配置的centerpos不正确");
                        }
                    }
                }
                return UnityPosition;
            }
        }

        public Vector2 BattlePosition
        {
            get
            {
                if (IsBattling) //战斗状态下的位置特殊处理
                {
                    var pos = GridPos2UnityPos(new Vector2Int((int)BattlingPos.x, (int)BattlingPos.y));
                    if (BattlingType != BattleingTypeEnum.Single)
                    {
                        if (BattlingSide == BattleSide.Left)
                            pos.x -= 0.5f;
                        else
                            pos.x += 0.5f;
                    }
                    return pos;

                }
                else
                    return Position;
            }
        }


        /// <summary> 逻辑坐标位置 </summary>
        public Vector2 Position { get; set; }
        /// <summary> 基于Unity坐标系的位置 </summary>
        public Vector2 UnityPosition
        {
            get
            {
                return LogicPos2UnityPos(Position);
            }
            set
            {
                Position = UnityPos2LogicPos(value);
                if (IsLocalUnit)
                    EventManager.Dispatch(EventId.OnMistLocalPlayerPositionChanged);
            }
        }


        public virtual bool CanLocalPlayerSee
        {
            get
            {
                if (!canLocalPlayerSee)
                    return false;
                if (IsHide)
                    return false;
                if (MistBattleEnvironment.Instance == null || MistBattleEnvironment.Instance.LocalPlayer == null)
                    return false;
                if (LifeState == LifeStateEnum.LseDead && IsHideByDead)
                    return false;

                if (Group == MistBattleEnvironment.Instance.LocalPlayer.Group)
                    return true;
                if (MistBattleEnvironment.Instance.LocalPlayer.TrueSight)
                    return true;

                if (!IsVisible)
                    return false;
                if (GrassGroup != 0 && GrassGroup != MistBattleEnvironment.Instance.LocalPlayer.GrassGroup)
                    return false;

                return true;
            }
            set { canLocalPlayerSee = value; }
        }

        public virtual bool CanLocalPlayerSeeHud => CanLocalPlayerSee;

        public BuffSlot BuffSlot { get; private set; }

        /// <summary>
        /// 缓存的Viewer
        /// </summary>
        public UnitViewer LinkViewer { get; set; }


        private MistUnitTypeConfig _unitTypeConfig;
        private bool canLocalPlayerSee;

        public MistUnit(NetPropertyMeta meta)
            : base(meta)
        {

        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);
            IsHide = false;
            _isHudVisible = false;
            _isShowDynamicBtn = false;

            UnitTypeConfig = LogicConfigManager.Instance.GetExcelData<MistUnitTypeConfig>()["unittype"][(int)UnitType];
            if (UnitTypeConfig == null)
            {
                Debug.LogError($"策划大哥, 迷雾森林单位未配置MistUnitTypeConfig, UnitType:{UnitType}");
            }
            IsStandTouch = UnitTypeConfig != null ? UnitTypeConfig.isstandtouch : false;
            UnitImageConfig = MistBattleEnvironment.GetUnitImageConfig(UnitType, ImageId);
            if (UnitImageConfig != null)
                DeadPerformConfig = LogicConfigManager.Instance.GetExcelData<MistUnitPerform>()["id"][UnitImageConfig.deadperformid];
            CanTriggerDynamicBtn = GetCanTriggerDynamicBtn();

            Position = GridPos2LogicPos(LogicPos2GridPos(meta.Position));

            InitBuffSlot(meta);
            InitAutoSay();
            UpdateFightState();
        }

        public override void Dismiss()
        {
            base.Dismiss();
            DisposeAutoSayWord();
            OnShowText = null;
            LinkViewer = null;
            BuffSlot.ClearData();
            canLocalPlayerSee = false;
            IsBattling = false;
            m_battlelingType = BattleingTypeEnum.None;
            BattlingSide = BattleSide.None;

            OnBattlingTypeChanged = null;
            OnEnterBattle = null;
            OnExistBattle = null;
            Position = Vector2.zero;
        }

        public void Update()
        {
            BuffSlot.Update();
            OnUpdate();
            UpdateHudVisible();
            UpdateAutoSayWord();
        }

        protected virtual void OnUpdate() { }

        bool IsMistBattleEnvironmentReady() { return MistBattleEnvironment.Instance != null; }

        private void InitBuffSlot(NetPropertyMeta meta)
        {
            if (BuffSlot == null)
                BuffSlot = new BuffSlot(this);
            if (meta.BuffInfos.Count > 0)
            {
                foreach (var buffData in meta.BuffInfos)
                    BuffSlot.UpdateBuff(buffData);
            }
            else if (this is PlayerUnit player && player.IsLocalPlayer)
                EventManager.Dispatch(EventId.OnMistLocalPlayerBuffChanged, player);
        }

        private void InitAutoSay()
        {
            if (UnitImageConfig != null && UnitImageConfig.mistunitwordid > 0)
            {
                AutoSay(UnitImageConfig.mistunitwordid);
                return;
            }
            if (UnitTypeConfig != null)
            {
                AutoSay(UnitTypeConfig.mistunitwordid);
            }
        }

        private async void UpdateFightState()
        {
            long battlingTargetId = BattlingTargetId;
            IsBattling = battlingTargetId != 0;

            if (!IsMistBattleEnvironmentReady())
                await Awaiters.Until(IsMistBattleEnvironmentReady);

            if (battlingTargetId == -1)
            {
                BattlingType = BattleingTypeEnum.Single;
                BattlingSide = BattleSide.Center;
            }
            else if (battlingTargetId > 0)
            {
                BattlingTarget = MistBattleEnvironment.Instance.GetUnitById(battlingTargetId);
                if (BattlingTarget == null)
                {
                    BattlingType = BattleingTypeEnum.Single;
                    BattlingSide = BattleSide.Center;
                }
                else
                {
                    if (BattlingTarget is PlayerUnit && this is PlayerUnit)
                    {
                        BattlingType = BattleingTypeEnum.PVP;
                    }
                    else
                    {
                        BattlingType = BattleingTypeEnum.PVE;
                    }

                    if (BattlingTarget.BattlingSide == BattleSide.None)
                    {
                        BattlingSide = Position.x <= BattlingTarget.Position.x ? BattleSide.Left : BattleSide.Right;
                    }
                    else
                    {
                        BattlingSide = BattlingTarget.BattlingSide == BattleSide.Left ? BattleSide.Right : BattleSide.Left;
                    }
                }
            }
            else
            {
                BattlingType = BattleingTypeEnum.None;
                BattlingSide = BattleSide.None;
            }
        }

        protected override void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            base.OnPropertyChanged(changeProperty, oldValue, newValue);

            switch (changeProperty)
            {
                case MistUnitPropTypeEnum.MuptBattlingTargetId:
                    UpdateFightState();
                    if (newValue != 0 && oldValue == 0)//进入战斗
                    {
                        OnEnterBattle?.Invoke();
                    }
                    else if (newValue == 0 && oldValue != 0)//离开战斗
                    {
                        OnExistBattle?.Invoke();
                    }
                    break;
            }
        }


        private bool _isHudVisible;
        private void UpdateHudVisible()
        {
            if (UseNamePlate)
            {
                bool canLocalPlayerSeeHud = CanLocalPlayerSeeHud;
                if (_isHudVisible != canLocalPlayerSeeHud)
                {
                    _isHudVisible = canLocalPlayerSeeHud;
                    EventManager.Dispatch(EventId.OnMistHudVisibleChange, this, _isHudVisible);
                }
            }
        }

        public bool CanBeTouched(MovableUnit toucher)
        {
            if (UnitTypeConfig == null)
                return true;
            if (!UnitTypeConfig.canbetouched)
                return false;
            if (IsProtected || toucher.IsProtected)
                return false;
            if (CheckStaminaLack(toucher))
                return false;
            return OnCanBeTouched(toucher) && !CheckTouchMaskEachOther(toucher);
        }

        private bool CheckStaminaLack(MovableUnit toucher)
        {
            int needStamina = NeedStamina;
            bool isStaminaLack = toucher.IsLocalUnit && UnitTypeConfig.isshowstamina && needStamina > 0 && needStamina > MistBattleEnvironment.Instance.LocalPlayerStamina;
            if (isStaminaLack)
                MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.StaminaNotEnough);
            return isStaminaLack;
        }

        public bool CheckTouchMaskEachOther(MistUnit target)
        {
            return CheckTouchMask(target) || target.CheckTouchMask(this);
        }
        /// <summary>
        /// 碰撞过滤
        /// </summary>
        /// <param name="target"></param>
        /// <returns>true表示不能碰撞</returns>
        private bool CheckTouchMask(MistUnit target)
        {
            return (GetPropertyValueLong(MistUnitPropTypeEnum.MuptTouchMask) & ((int)target.UnitType + 1)) > 0;
        }

        protected virtual bool OnCanBeTouched(MovableUnit toucher)
        {
            if (LifeState == LifeStateEnum.LseDead)
                return false;
            if (toucher.IsLocalUnit)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void ShowText(int emojiId, float duration = 3)
        {
            OnShowText?.Invoke(emojiId, duration);
            if (this is PlayerUnit player && !IsLocalUnit)
            {
                EventManager.Dispatch(EventId.OnMistPlayerSayWord, player.PlayerId, emojiId);
            }
        }

        /// <summary>
        /// 判断当前对象是否处于其他对象的可视范围内(同阵营总是返回True)
        /// </summary>
        /// <param name="seeker"></param>
        /// <returns></returns>
        public bool IsInMistRegion(MistUnit seeker, float mistRadiu)
        {
            if (seeker is PlayerUnit playerUnit)//只有Player对象拥有视野
            {
                if (playerUnit.Group == Group)//同阵营直接可见
                    return true;

                var regionCenter = playerUnit.UnityPosition;
                var selfPos = UnityPosition;
                var distance = Vector2.Distance(regionCenter, selfPos);
                return distance < mistRadiu;
            }

            return false;
        }

        public void RaiseItemUsed(int itemId)
        {
            OnItemUsed?.Invoke(itemId);
        }

        public void RaiseGetTreasure(string effect)
        {
            OnPickedTreasureBag?.Invoke(effect);
        }

        #region 动态按钮
        private bool _isShowDynamicBtn;
        public virtual bool IsShowDynamicBtn
        {
            set
            {
                _isShowDynamicBtn = value;
                RefreshShowDynamicBtn();
            }
            get
            {
                return _isShowDynamicBtn;
            }
        }
        protected virtual void RefreshShowDynamicBtn()
        {
            EventManager.Dispatch(EventId.OnMistShowDynamicBtn, IsShowDynamicBtn, MistDynamicBtnType.Unit, UnitType, this);
        }

        public bool CanTriggerDynamicBtn { private set; get; }
        protected virtual bool GetCanTriggerDynamicBtn()
        {
            return MistDynamicBtnSystem.CanTriggerDynamicBtn(MistDynamicBtnType.Unit, (int)UnitType);
        }
        #endregion

        #region Auto Say Word
        private MistUnitAutoSayWord _autoSayWord;

        public void AutoSay(int wordId)
        {
            if (wordId > 0)
            {
                if (_autoSayWord == null)
                {
                    _autoSayWord = new MistUnitAutoSayWord();
                }
                _autoSayWord.SetData(this, wordId);
            }
            else
            {
                _autoSayWord?.SetData(this, 0);
            }
        }

        private void DisposeAutoSayWord()
        {
            _autoSayWord?.Dispose();
            _autoSayWord = null;
        }

        private void UpdateAutoSayWord()
        {
            _autoSayWord?.Update();
        }
        #endregion


        #region Static
        public static Vector2 HalfMapSize { get; set; }
        public static float LimitXMin { get; set; }
        public static float LimitXMax { get; set; }
        public static float LimitYMin { get; set; }
        public static float LimitYMax { get; set; }
        public static float HalfGridSize = 0.5f;
        public static Vector2 GridPos2LogicPos(Vector2Int gridPos)
        {
            return new Vector2(gridPos.x + HalfGridSize, gridPos.y + HalfGridSize);
        }

        public static Vector2Int LogicPos2GridPos(Vector2 logicPos)
        {
            return Vector2Int.FloorToInt(logicPos);
        }

        public static Vector2 LogicPos2UnityPos(Vector2 logicPos)
        {
            return logicPos - HalfMapSize;
        }

        public static Vector2 UnityPos2LogicPos(Vector2 unityPos)
        {
            return unityPos + HalfMapSize;
        }

        public static Vector2 GridPos2UnityPos(Vector2Int gridPos)
        {
            Vector2 logicPos = GridPos2LogicPos(gridPos);
            Vector2 unityPos = LogicPos2UnityPos(logicPos);
            return unityPos;
        }

        public static Vector2Int UnityPos2GridPos(Vector2 unityPos)
        {
            Vector2 logicPos = UnityPos2LogicPos(unityPos);
            Vector2Int gridPos = LogicPos2GridPos(logicPos);
            return gridPos;
        }

        public static Vector2Int ServerPos2GridPos(ProtoVector serverPos)
        {
            return Vector2Int.FloorToInt(serverPos.ToVector2());
        }

        public static Vector2 ServerPos2LogicPos(ProtoVector serverPos)
        {
            Vector2Int gridPos = ServerPos2GridPos(serverPos);
            Vector2 logicPos = GridPos2LogicPos(gridPos);
            return logicPos;
        }
        #endregion
    }
}
