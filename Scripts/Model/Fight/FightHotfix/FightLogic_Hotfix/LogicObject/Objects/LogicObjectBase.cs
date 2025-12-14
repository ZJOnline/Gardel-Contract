using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    /// <summary>
    /// 所有逻辑单位基类
    /// </summary>
    public partial class LogicObjectBase
    {
        public delegate void ObjectEvent(LogicObjectBase objectBase, LogicObjectEvent evt, params object[] param);

        protected BattleLogic _battleLogic = null;
        private bool _isVisible = true;
        protected bool _isDispose = false;

        private bool _isSkillFreeze;
        internal virtual bool IsSkillFreeze
        {
            get { return _isSkillFreeze; }
            set
            {
                if (_isSkillFreeze != value)
                {
                    _isSkillFreeze = value;
                    CastEvent(LogicObjectEvent.SkillFreezeChange, value);
                }
            }
        }

        public LogicObjectBase(LogicObjectType objectType)
        {
            LogicObjectType = objectType;
        }


        internal virtual void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
        {
            _battleLogic = battleLogic;
            Gid = battleLogic.NextId;
            OnReset();
            Camp = logicData.camp;
            _battleLogic.AddObjectToUpdateList(this);
        }

        protected virtual void OnReset()
        {
            _isDispose = false;
        }

        public virtual void OnDispose()
        {
            _isDispose = true;
            _battleLogic.AddObjectToRecycleList(this);
        }

        /// <summary>
        /// 移除不销毁数据，切换场景时统一销毁
        /// </summary>
        public virtual void OnRemove()
        {
            _battleLogic.AddObjectToRemoveList(this);
        }

        internal void Update(Fix64 deltaTime)
        {
            if (!IsSkillFreeze)
            {
                OnUpdate(deltaTime);
            }
        }

        protected virtual void OnUpdate(Fix64 deltaTime) { }


        public void CastEvent(LogicObjectEvent evt, params object[] param)
        {
            EvtObjectEvent?.Invoke(this, evt, param);
        }

        #region 显示
        public void SetVisible(bool isVisible)
        {
            if (_isVisible != isVisible)
            {
                _isVisible = isVisible;
                CastEvent(LogicObjectEvent.ChangeVisible);
            }
        }

        public bool IsVisible => _isVisible;
        #endregion


        public ObjectEvent EvtObjectEvent = null;
        public long Gid { get; private set; }
        public LogicObjectType LogicObjectType { get; private set; }
        public CampEnum Camp { get; set; }
        public FaceDir Forward { get; private set; }
        public bool IsDispose => _isDispose;

        public BattleLogic BattleLogic => _battleLogic;
    }
}
