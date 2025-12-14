using Cinemachine;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameCore.Layer;
using GameCore.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class UnitViewer : MonoBehaviour
    {
        private static readonly string LAYERROOT_NAME = "[LayerRoot]";
        public static GameObject BattlingFlagTemplate;
        public static GameObject DebugMovePositionTemplate;
        public static Camera WatchCamera { get; set; }
        public static CinemachineVirtualCamera VirtualCamera { get; set; }

        public MistUnit DataContext { get; set; }
        public Transform VisualRoot;
        protected Transform LayerRoot;
        protected Transform Root;
        public AlphaGroup AlphaGroup { get; private set; }
        protected Collider2D Collider { get; set; }
        public Collider2D ObstacleNode { get; private set; }
        private GameObject _trailEffect;

        private bool _canLocalPlayerSee;
        TweenerCore<Vector3, Vector3, VectorOptions> m_battleAnima;
        protected Vector3 VisualRootOffset => Vector3.zero;

        private Action<Buff> BuffSlot_OnBuffAddAction;
        private Action<Buff> OnBuffUpdatedAction;
        private Action<Buff> BuffSlot_OnBuffRemoveAction;
        private Action<int, float> BuffSlot_OnTriggerEffectAction;
        private Action DataContext_OnBattlingTypeChangedAction;

        #region UNITY_EDITOR
        public long UnitIdForEditor;
        private string GameobjectName
        {
            get
            {
                switch (DataContext)
                {
                    case PlayerUnit playerUnit:
                        return $"{DataContext.UnitType}_{playerUnit.PlayerId}";
                    case PosUnit posUnit:
                        return $"{DataContext.UnitType}_{posUnit.OwnerType}";
                    case MonsterUnit monsterUnit:
                        return $"{DataContext.UnitType}_{monsterUnit.MonsterFightCfgId}_{DataContext.ImageId}";
                    case TreasureBoxUnit treasureBoxUnit:
                        return $"{DataContext.UnitType}_{treasureBoxUnit.BoxRewardId}_{DataContext.ImageId}";
                    case CommonBoxUnit boxUnit:
                        return $"{DataContext.UnitType}_{boxUnit.SubBoxType}_{DataContext.ConfigId}_{DataContext.ImageId}";
                    case MistClientUnit clientUnit:
                        return $"{DataContext.UnitType}_{(MistClientUnitTypeEnum)DataContext.ConfigId}_{DataContext.ImageId}";
                }
                return $"{DataContext.UnitType}_{DataContext.ConfigId}_{DataContext.ImageId}";
            }
        }
        #endregion

        private bool Disposed { get; set; }
        protected virtual void OnDispose() { }
        public virtual async ETTask WaitRemove() { }
        protected virtual void OnUpdate() { }

        protected virtual bool needUpdateWhenLocalPlayerCantSee => false;
        protected virtual bool enableColliderWhenLocalPlayerCantSee => false;

        private void Awake()
        {
            Root = transform;
            BuffSlot_OnBuffAddAction = BuffSlot_OnBuffAdd;
            BuffSlot_OnTriggerEffectAction = BuffSlot_OnTriggerEffect;
            OnBuffUpdatedAction = OnBuffUpdated;
            BuffSlot_OnBuffRemoveAction = BuffSlot_OnBuffRemove;
            DataContext_OnBattlingTypeChangedAction = DataContext_OnBattlingTypeChanged;
        }

        protected virtual void OnDestroy()
        {
            Dispose();
            DataContext = null;
            ObstacleNode = null;
        }

        public virtual void Init(MistUnit dataContext)
        {
            Disposed = false;
            DataContext = dataContext;
            if (DataContext != null)
            {
                #region UNITY_EDITOR
                UnitIdForEditor = DataContext.UnitId;
                name = GameobjectName;
                #endregion

                DataContext.LinkViewer = this;
                Root.localPosition = DataContext.UnityPosition;
                DataContext.OnPropertyChangedEvent += OnPropertyChange;
                DataContext.OnEnterBattle += OnEnterBattle;
                DataContext.BuffSlot.OnBuffAdded += BuffSlot_OnBuffAddAction;
                DataContext.BuffSlot.OnTriggerEffect += BuffSlot_OnTriggerEffectAction;
                DataContext.BuffSlot.OnBuffUpdated += OnBuffUpdatedAction;
                DataContext.BuffSlot.OnBuffRemove += BuffSlot_OnBuffRemoveAction;
                DataContext.OnBattlingTypeChanged += DataContext_OnBattlingTypeChangedAction;

                var allBuff = DataContext.BuffSlot.GetAllBuff();
                for (int i = 0; i < allBuff.Count; i++)
                {
                    OnBuffUpdated(allBuff[i]);
                }

                DataContext.IsHideByDead = DataContext.LifeState == LifeStateEnum.LseDead && (DataContext.DeadPerformConfig == null || DataContext.DeadPerformConfig.hidetime >= 0);
            }
            if (AlphaGroup == null)
                AlphaGroup = VisualRoot.gameObject.AddComponent<AlphaGroup>();

            UpdateView();
            UpdateLayer();
            InitCollider();
            AddColliderToDic();
            InitObstacle();
            UpdateVisual();
            ShowTrailEffect(DataContext.TrailEffectId);
        }

        public void Dispose()
        {
            if (Disposed)
                return;
            Disposed = true;
            RemoveColliderFromDic();
            OnDispose();
            if (DataContext != null)
            {
                DataContext.OnPropertyChangedEvent -= OnPropertyChange;
                DataContext.OnEnterBattle -= OnEnterBattle;
                DataContext.BuffSlot.OnBuffAdded -= BuffSlot_OnBuffAddAction;
                DataContext.BuffSlot.OnBuffUpdated -= OnBuffUpdatedAction;
                DataContext.BuffSlot.OnBuffRemove -= BuffSlot_OnBuffRemoveAction;
                DataContext.BuffSlot.OnTriggerEffect -= BuffSlot_OnTriggerEffectAction;
                DataContext.OnBattlingTypeChanged -= DataContext_OnBattlingTypeChangedAction;
                TriggerShowDynamicBtn(false);
            }

            foreach (var effect in buffEffectDict.Values)
                Destroy(effect.gameObject);
            buffEffectDict.Clear();
            RemoveTrailEffect();
        }


        void Update()
        {
            if (Disposed) return;

            if (UpdateVisual() || needUpdateWhenLocalPlayerCantSee)
            {
                UpdateView();
                OnUpdate();
            }
        }

        private bool UpdateVisual()
        {
            bool canLocalPlayerSee = DataContext.CanLocalPlayerSee;
            VisualRoot.localScale = canLocalPlayerSee ? Vector3.one : Vector3.zero;
            Collider.enabled = canLocalPlayerSee || enableColliderWhenLocalPlayerCantSee;
            if (_canLocalPlayerSee != canLocalPlayerSee)
            {
                _canLocalPlayerSee = canLocalPlayerSee;
                if (!_canLocalPlayerSee)
                    TriggerShowDynamicBtn(false);
            }
            return canLocalPlayerSee;
        }

        private void UpdateLayer()
        {
            if (LayerRoot == null)
            {
                LayerRoot = new GameObject(LAYERROOT_NAME).transform;
                LayerRoot.SetParent(Root);
                VisualRoot.SetParent(LayerRoot);
            }
            LayerRoot.localScale = DataContext.AvatarScale;

            int desireLayer = 0;
            switch (DataContext.UnitType)
            {
                case ETModel.Proto.MistUnitTypeEnum.MutMagicCycle:
                    desireLayer = 1;
                    break;
                case ETModel.Proto.MistUnitTypeEnum.MutMonster:
                case ETModel.Proto.MistUnitTypeEnum.MutGhost:
                    desireLayer = 4;
                    break;
                case ETModel.Proto.MistUnitTypeEnum.MutPlayer:
                    if (DataContext.IsLocalUnit)
                        desireLayer = 10;
                    else
                        desireLayer = 5;
                    break;
                default:
                    desireLayer = 3; break;
            }
            LayerRoot.localPosition = new Vector3(0, 0, -desireLayer);
            VisualRoot.localPosition = Vector3.zero;
        }

        protected virtual void InitCollider()
        {
            RefreshCollider();
            Collider.offset = DataContext.Pivot == MistUnit.MistUnitPivotEnum.Bottom ? new Vector3(0, DataContext.Height / 2f) : Vector3.zero;
        }


        private void RefreshCollider()
        {
            if (Collider != null)
            {
                if (Collider.GetType() != GetColliderType())
                {
                    RemoveColliderFromDic();
                    Destroy(Collider);
                    Collider = null;
                }
            }
            if (Collider == null)
            {
                Collider = gameObject.AddComponent(GetColliderType()) as Collider2D;
                AddColliderToDic();
            }
            RefreshColliderSize();
        }

        private Type GetColliderType()
        {
            if (DataContext.ColliderRadius > 0)
                return typeof(CircleCollider2D);
            else
                return typeof(BoxCollider2D);
        }

        private void RefreshColliderSize()
        {
            if (Collider is BoxCollider2D boxCollider2D)
            {
                boxCollider2D.size = new Vector2(DataContext.ColliderWidth, DataContext.ColliderHeight) - new Vector2(0.2f, 0.2f);
            }
            else if (Collider is CircleCollider2D circleCollider2D)
            {
                circleCollider2D.radius = DataContext.ColliderRadius;
            }
        }

        private void AddColliderToDic()
        {
            if (Collider != null)
            {
                Collider.gameObject.layer = MistBattleEnvironment.LAYER_MIST_ACTOR;
                MistBattleEnvironment.Instance.UnitSystem.AddCollider(Collider, DataContext);
            }
        }

        protected void RemoveColliderFromDic()
        {
            if (Collider != null && MistBattleEnvironment.Instance != null)
            {
                MistBattleEnvironment.Instance.UnitSystem.RemoveCollider(Collider);
            }
        }

        private void UpdateView()
        {
            if (DataContext != null)
            {
                Root.localPosition = new Vector3(DataContext.UnityPosition.x, DataContext.UnityPosition.y, 0);
                AlphaGroup.Alpha = (DataContext.IsVisible && DataContext.GrassGroup == 0) ? 1 : 0.5f;
            }
        }

        private void InitObstacle()
        {
            float obstacleWidth = DataContext.ObstacleWidth;
            float obstacleHeight = DataContext.ObstacleHeight;
            bool isObstruct = obstacleWidth > 0 && obstacleHeight > 0;
            if (isObstruct)
            {
                if (ObstacleNode == null)
                {
                    var go = GameObjectUtil.AddChild(VisualRoot.gameObject);
                    GameLayer.SetLayer(go, MistBattleEnvironment.OBSTRUCT_LAYER);
                    ObstacleNode = go.AddComponent<BoxCollider2D>();
                }
                ObstacleNode.gameObject.SetActive(true);
                ObstacleNode.transform.localScale = new Vector3(obstacleWidth, obstacleHeight);
            }
            else
            {
                if (ObstacleNode != null)
                {
                    ObstacleNode.gameObject.SetActive(false);
                }
            }
        }

        private void OnPropertyChange(MistUnitPropTypeEnum propType, long oldValue, long newValue)
        {
            switch (propType)
            {
                case MistUnitPropTypeEnum.MuptVolunmWidth:
                case MistUnitPropTypeEnum.MuptVolunmHeight:
                case MistUnitPropTypeEnum.MuptVolunmRadius:
                    RefreshCollider();
                    break;
                case MistUnitPropTypeEnum.MuptLifeState:
                    if (DataContext.LifeState == LifeStateEnum.LseDead)
                    {
                        DoDeadPerform();
                    }
                    else
                    {
                        DataContext.IsHideByDead = false;
                    }
                    break;
                case MistUnitPropTypeEnum.MuptMoveEffectId:
                    ShowTrailEffect((int)newValue);
                    break;
            }
        }

        private void OnEnterBattle()
        {
            if (DataContext is MovableUnit movableUnit)
            {
                movableUnit.AbortMove(MistMoveAbortReason.None);
                movableUnit.AutoSay(100);
            }
            RunBattleAnima();
        }

        void RunBattleAnima()
        {
            if (m_battleAnima != null)
            {
                m_battleAnima.Kill();
                m_battleAnima = null;
            }

            if (DataContext != null)
            {
                m_battleAnima = DOTween.To(
                    () => (Vector3)DataContext.UnityPosition,
                    (value) => DataContext.UnityPosition = value,
                    (Vector3)DataContext.BattlePosition,
                    0.5f).OnComplete(() => { m_battleAnima = null; });
            }
        }

        private void DataContext_OnBattlingTypeChanged()
        {
            if (DataContext != null)
            {
                switch (DataContext.BattlingType)
                {
                    case MistUnit.BattleingTypeEnum.Single:
                        AudioPlayer.PlaySFX.Invoke(58, false); break;
                    case MistUnit.BattleingTypeEnum.PVE:
                        AudioPlayer.PlaySFX.Invoke(59, false); break;
                    case MistUnit.BattleingTypeEnum.PVP:
                        AudioPlayer.PlaySFX.Invoke(60, false); break;
                }
            }
        }

        private Dictionary<int, GameObject> buffEffectDict = new Dictionary<int, GameObject>();
        protected virtual void BuffSlot_OnBuffRemove(Buff buff)
        {
            if (buffEffectDict.TryGetValue(buff.BuffId, out GameObject effect))
            {
                buffEffectDict.Remove(buff.BuffId);
                Debug.Log($"移除Buff特效 {buff.BuffId}");
                MistBattleEnvironment.Instance.ReleaseEffect(effect);
            }
        }

        private async void BuffSlot_OnTriggerEffect(int effectId, float duration = 0)
        {
            var effectObj = MistBattleEnvironment.Instance.GetEffect(effectId);
            if (effectObj == null) return;
            effectObj.SetActive(false);
            effectObj.SetActive(true);
            effectObj.transform.parent = VisualRoot;
            effectObj.transform.localPosition = new Vector3(0, 0, -3f);
            effectObj.transform.localScale = Vector3.one;
            await (duration == 0 ? 3f : duration);
            ReleaseEffect(effectObj);
        }

        protected virtual async void BuffSlot_OnBuffAdd(Buff buff)
        {
            AudioPlayer.PlaySFX(buff.BuffConfig.showsound, false);

            var go = MistBattleEnvironment.Instance.GetBuffShowEffect(buff);
            if (go == null) return;

            go.SetActive(false);
            go.SetActive(true);
            go.transform.parent = VisualRoot;
            go.transform.localPosition = new Vector3(0, 0, -3f);
            go.transform.localScale = Vector3.one;
            await 2f;
            ReleaseEffect(go);
        }

        private async void PlayTempEffect(string effectName, float duration = 0)
        {
            var go = MistBattleEnvironment.MistEffectGetter(effectName);
            if (go == null)
                return;
            go.SetActive(false);
            go.SetActive(true);
            go.transform.parent = VisualRoot;
            go.transform.localPosition = new Vector3(0, 0, -3f);
            go.transform.localScale = Vector3.one;
            await (duration > 0 ? duration : 2f);
            ReleaseEffect(go);
        }

        protected GameObject CreateEffect(string effectName)
        {
            var go = MistBattleEnvironment.MistEffectGetter.Invoke(effectName);
            var trans = go.transform;
            trans.SetParent(VisualRoot);
            trans.localScale = Vector3.one;
            trans.localPosition = Vector3.zero;
            trans.localEulerAngles = Vector3.zero;
            return go;
        }

        protected void ReleaseEffect(GameObject go)
        {
            if (MistBattleEnvironment.Instance != null)
            {
                MistBattleEnvironment.EffectReleaser(go);
            }
            else
            {
                Destroy(go);
            }
        }

        private void OnBuffUpdated(Buff buff)
        {
            if (!buffEffectDict.TryGetValue(buff.BuffId, out GameObject effect))
            {
                GameObject buffEffect = MistBattleEnvironment.Instance.GetBuffEffect(buff);
                if (buffEffect != null)
                {
                    buffEffect.transform.parent = VisualRoot;
                    buffEffect.transform.localPosition = new Vector3(0, 0, -3f);
                    buffEffect.transform.localScale = Vector3.one;
                    buffEffectDict.Add(buff.BuffId, buffEffect);
                }
            }
        }

        protected virtual void PlayAnimation(string animationName) { }

        #region 死亡表现
        private async void DoDeadPerform()
        {
            var deadPerformConfig = DataContext.DeadPerformConfig;
            if (deadPerformConfig == null)
            {
                DataContext.IsHideByDead = true;
            }
            else
            {
                PlayDeadAnimation(deadPerformConfig);
                PlayDeadEffect(deadPerformConfig);
                if (deadPerformConfig.hidetime >= 0)
                {
                    await deadPerformConfig.hidetime;
                    if (DataContext != null)
                    {
                        DataContext.IsHideByDead = true;
                    }
                }
            }
        }

        protected async void PlayDeadAnimation(MistUnitPerform performConfig)
        {
            if (!string.IsNullOrEmpty(performConfig.animationname))
            {
                await performConfig.animationtime;
                PlayAnimation(performConfig.animationname);
            }
        }

        protected async void PlayDeadEffect(MistUnitPerform performConfig)
        {
            if (!string.IsNullOrEmpty(performConfig.effectname))
            {
                await performConfig.effecttime;
                PlayTempEffect(performConfig.effectname, performConfig.effectduration);
            }
        }
        #endregion


        #region 动态按钮
        protected virtual void OnTriggerEnter2D(UnityEngine.Collider2D collision)
        {
            TriggerShowDynamicBtn(true);
        }

        protected virtual void OnTriggerExit2D(UnityEngine.Collider2D collision)
        {
            TriggerShowDynamicBtn(false);
        }

        void TriggerShowDynamicBtn(bool isShow)
        {
            if (DataContext.CanTriggerDynamicBtn)
                DataContext.IsShowDynamicBtn = isShow;
        }
        #endregion

        #region 拖尾特效
        private void ShowTrailEffect(int mistMoveEffectId)
        {
            RemoveTrailEffect();
            if (mistMoveEffectId > 0)
            {
                var config = LogicConfigManager.Instance.GetExcelData<MistMoveEffectConfig>()["id"][mistMoveEffectId];
                _trailEffect = CreateEffect(config.sceneeffect);
            }
        }

        private void RemoveTrailEffect()
        {
            if (_trailEffect != null)
            {
                ReleaseEffect(_trailEffect);
                _trailEffect = null;
            }
        }
        #endregion

        #region UNITY_EDITOR
        [ContextMenu("打印属性")]
        public void PrintProperty()
        {
            if (DataContext != null && MistBattleEnvironment.Instance != null)
            {
                MistBattleEnvironment.Instance.UnitSystem.PrintUnitProperties(DataContext.UnitId);
            }
        }
        #endregion
    }
}
