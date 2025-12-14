using System;
using System.Collections.Generic;
using ETModel.Proto;
using Excel;
using GPCommon;
using UnityEngine;
using Random = UnityEngine.Random;

namespace GameClass
{
    public abstract class MistVirtualServerUnitProp
    {
        public MistUnitPropTypeEnum MistUnitPropType { private set; get; }
        public long PropValue { set; get; }

        /// <summary>
        /// 属性触发回调(如：时间到)
        /// </summary>
        public Action OnTrigger;

        public void SetData(MistUnitPropTypeEnum typeEnum, long val)
        {
            MistUnitPropType = typeEnum;
            PropValue = val;

            OnInit();
        }

        protected abstract void OnInit();
        public abstract void Start();
        public abstract void Dispose();
    }

    public class MistVirtualServerUnitPropNormal : MistVirtualServerUnitProp
    {
        protected override void OnInit()
        {
            
        }

        public override void Start()
        {
            
        }

        public override void Dispose()
        {
            
        }
    }
    /// <summary>
    /// 时间特性
    /// </summary>
    public class MistVirtualServerUnitPropTimeFeature : MistVirtualServerUnitProp
    {
        private Timer lifeTimer;

        // public MistVirtualServerUnitPropLifeTimeFeature()
        // {
        // }

        protected override void OnInit()
        {
        }

        private void OnLifeTimeOver()
        {
            OnTrigger?.Invoke();
        }

        public override void Start()
        {
            lifeTimer?.TryKill();
            lifeTimer = Timer.DelayAction(PropValue, OnLifeTimeOver);
        }

        public override void Dispose()
        {
            lifeTimer?.TryKill();
        }
    }

    public class MistVirtualServerUnitNormal : MistVirtualServerUnit
    {
    }

    /// <summary>
    /// 阻挡(地刺)
    /// </summary>
    public class MistVirtualServerUnitBlockGrid : MistVirtualServerUnit
    {
        protected override void OnInit()
        {
            base.OnInit();
            StartLifeTime();
        }

        private void StartLifeTime()
        {
            var lifeTime = GetUnityProp(MistUnitPropTypeEnum.MuptLifeTime);
            if (lifeTime == null)
            {
                return;
            }

            if (lifeTime.PropValue > 0)
            {
                lifeTime.OnTrigger = OnTriggerLifeTime;
                lifeTime.Start();
            }
        }

        private void StartRebornTime()
        {
            var unityProp = GetUnityProp(MistUnitPropTypeEnum.MuptRebornTime);
            if (unityProp != null)
            {
                unityProp.OnTrigger = OnTriggerRebornTime;
                unityProp.Start();
            }
        }

        private void OnTriggerLifeTime()
        {
            MistBattleVirtualServer.Instance.SC_RemoveObj(UnitId);
            StartRebornTime();
        }

        private void OnTriggerRebornTime()
        {
            MistBattleVirtualServer.Instance.SC_AddObj(unitMetadata);
            StartLifeTime();
        }
    }

    public class MistVirtualServerUnitBox : MistVirtualServerUnit
    {
    }

    public class MistVirtualServerUnitItem : MistVirtualServerUnit
    {
    }

    public class MistVirtualServerUnitMovable : MistVirtualServerUnit
    {
        // protected override void OnChangePosition()
        // {
        //     base.OnChangePosition();
        //     
        // }
    }

    public class MistVirtualServerUnitGoblin : MistVirtualServerUnitMovable
    {
        private MistBattleVirtualServer server;

        protected override void OnInit()
        {
            server = MistBattleVirtualServer.Instance;
            
            base.OnInit();
        }

        protected override void OnCollision(long toucherUnitId)
        {
            base.OnCollision(toucherUnitId);
            var remainHp = GetUnityProp(MistUnitPropTypeEnum.MuptUnitRemainHp);
            remainHp.PropValue --;
            if (remainHp.PropValue > 0)
            {
                server.SC_PropertyChange(UnitId,MistUnitPropTypeEnum.MuptUnitRemainHp,remainHp.PropValue);
                return;
            }
            server.SC_RemoveObj(UnitId);
            var cfgId = GetUnityProp(MistUnitPropTypeEnum.MuptBoxRewardId);
            if (cfgId == null)
            {
                Debug.LogError("哥布林奖励未配");
                return;
            }
            
            int boxRewardId = (int)cfgId.PropValue;
            server.AddLootPackItemCount(boxRewardId,1,false);
        }
    }

    public class MistVirtualServerUnitGuardMonster : MistVirtualServerUnitMovable
    {
        private MistBattleVirtualServer server;
        
        private List<ProtoVector> paths = new List<ProtoVector>();
        private Timer movePathTimer;

        private bool issync = false;
        private bool isInitSync = true;
        private GuardMonsterUnit _guardMonsterUnit;
        private GuardMonsterUnit guardMonsterUnit
        {
            get
            {
                if (_guardMonsterUnit == null)
                {
                    _guardMonsterUnit = server.Env.GetUnitById(UnitId) as GuardMonsterUnit;
                }
                return _guardMonsterUnit;                
            }
        }
        
        protected override void OnInit()
        {
            server = MistBattleVirtualServer.Instance;
            
            base.OnInit();
            var propList = GetTriggerProp(MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_POSITION);
            if (propList == null)
            {
                return;
            }

            foreach (var prop in propList)
            {
                for (int i = 1; i < prop.Count; i+=2)
                {
                    paths.Add(new ProtoVector() {X = prop[i], Y = prop[i+1]});
                }
            }

            if (paths.Count == 0)
            {
                return;
            }
            movePathTimer = Timer.EndlessRepeat(0.633f,OnUpdateMovePath);
        }

        private void OnUpdateMovePath()
        {
            if (guardMonsterUnit == null)
            {
                return;
            }

            if (isInitSync)
            {
                server.SC_MovePath(UnitId, paths[0], paths);
                isInitSync = false;
                return;
            }
            
            var lastPos = paths[paths.Count-1];
            var curGridPos = MistUnit.LogicPos2GridPos(guardMonsterUnit.Position);
            var lastGridPos = MistUnit.ServerPos2GridPos(lastPos); 
            if ( curGridPos == lastGridPos )
            {
                server.SC_MovePath(UnitId, lastPos, paths);
            }
            
            Debug.Log("curpos:" + guardMonsterUnit.Position);
            // movePathTimer?.TryKill();
        }

        protected override void OnCollision(long toucherUnitId)
        {
            // base.OnCollision(toucherUnitId);
            var playerUnit = server.Env.GetUnitById(toucherUnitId) as PlayerUnit;
            var oSpeed = playerUnit.GetProperties()[MistUnitPropTypeEnum.MuptSpeed];
            server.SC_PropertyChange(toucherUnitId,MistUnitPropTypeEnum.MuptIsBornProtected,1);
            server.SC_PropertyChange(toucherUnitId,MistUnitPropTypeEnum.MuptSpeed,0);
            server.SC_PropertyChange(UnitId,MistUnitPropTypeEnum.MuptGuardMonsterArrestingFlag,1);
            server.BuffMgr.AddBuff(toucherUnitId,MistVirtualServerConstDefine.BUFF_ID_PLAYER_ARREST,null, () =>
            {
                server.SC_PropertyChange(toucherUnitId,MistUnitPropTypeEnum.MuptSpeed,oSpeed);
                server.SC_PropertyChange(UnitId,MistUnitPropTypeEnum.MuptGuardMonsterArrestingFlag,0);
                server.SC_PropertyChange(toucherUnitId,MistUnitPropTypeEnum.MuptIsBornProtected,0);
                TriggerProp(MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_TOUCH_COLLISION);
            });
        }

        public override void Dispose()
        {
            base.Dispose();
            movePathTimer?.TryKill();
            movePathTimer = null;
        }
    }
    
    public class MistVirtualServerUnitPlayer : MistVirtualServerUnitMovable
    {
        private MistBattleEnvironment env;
        private MistBattleVirtualServer server;

        private PlayerUnit _playerUnit;
        private PlayerUnit playerUnit
        {
            get
            {
                if (_playerUnit == null)
                {
                    _playerUnit = env.GetUnitById(UnitId) as PlayerUnit;
                }
                return _playerUnit;
            }
        }

        protected override void OnInit()
        {
            server = MistBattleVirtualServer.Instance;
            env = server.Env;
            //初始必须在OnInit之前
            base.OnInit();
        }

        protected override void OnChangePosition()
        {
            base.OnChangePosition();
            if (playerUnit == null) return;
            List<int> removeBuffList = new List<int>();
            
            foreach (var buff in playerUnit.BuffSlot.GetAllBuff())
            {
                if (buff.IsProgressBuff)
                {
                    removeBuffList.Add(buff.BuffId);
                }
            }

            foreach (var buffId in removeBuffList)
            {
                server.BuffMgr.StopBuff(buffId);
            }
            
            CheckGrassGroup();
        }

        private void CheckGrassGroup()
        {
            var cells = MistBattleEnvironment.Instance.GetCellByPos(Position);
            GrassCell inGrassCell = null;
            if (cells != null)
            {
                foreach (var cell in cells)
                {
                    if (cell is GrassCell grassCell)
                    {
                        inGrassCell = grassCell;
                        break;
                    }
                }
            }

            if (inGrassCell != null)
            {
                EnterGrass(inGrassCell);
            }
            else if(playerUnit.GrassGroup > 0)
            {
                LeaveGrass();
            }
        }

        private void EnterGrass(GrassCell grassCell)
        {
            if (!playerUnit.GetProperties().TryGetValue(MistUnitPropTypeEnum.MuptGrassGroup, out long grassId))
            {
                Debug.Log("草丛 id=" + grassCell.GrassId);
                MistBattleVirtualServer.Instance.SC_PropertyChange(-1,MistUnitPropTypeEnum.MuptGrassGroup,grassCell.GrassId);
                return;
            }            
            if (grassId != grassCell.GrassId)
            {
                Debug.Log("草丛 id=" + grassCell.GrassId);
                MistBattleVirtualServer.Instance.SC_PropertyChange(-1,MistUnitPropTypeEnum.MuptGrassGroup,grassCell.GrassId);
            }
        }

        private void LeaveGrass()
        {
            MistBattleVirtualServer.Instance.SC_PropertyChange(-1,MistUnitPropTypeEnum.MuptGrassGroup,0);
        }
    }

    /// <summary>
    /// 单元基类
    /// </summary>
    public abstract class MistVirtualServerUnit
    {
        protected UnitMetadata unitMetadata;
        private Dictionary<MistUnitPropTypeEnum, MistVirtualServerUnitProp> unitProps;
        public Vector2Int Position;
        private ProtoVector serverPosition;
        public long UnitId => unitMetadata.SnapShotData.UnitId;
        protected MistVirtualMapConfig unitCfg;

        /// <summary>
        /// 触发数据结构
        /// {triggerid:[[901,9],[901,9]]}
        /// </summary>
        private Dictionary<int, List<List<int>>> triggerProps;
        public virtual void SetData(UnitMetadata metadata, bool isInit = true)
        {
            unitMetadata = metadata;
            OnInit();
            if (!isInit)
            {
                MistBattleVirtualServer.Instance.SC_AddObj(unitMetadata);
            }
        }

        protected virtual void OnInit()
        {
            unitProps = new Dictionary<MistUnitPropTypeEnum, MistVirtualServerUnitProp>();
            // triggerProps = new Dictionary<int, List<List<int>>>();
            
            serverPosition = new ProtoVector() {X = 0, Y = 0};
            for (int i = 0; i < unitMetadata.Properties.Keys.count; i++)
            {
                var type = unitMetadata.Properties.Keys[i];
                var val = unitMetadata.Properties.Values[i];
                var unitProp = CreateUnitProp(type, val);
                if (unitProp != null)
                {
                    unitProps.Add(type, unitProp);
                }
            }

            unitCfg = MistBattleVirtualServer.Instance.GetMapCfg(UnitId);
            
            foreach (var trigger in unitCfg.triggerprop)
            {
                AddTrggerProp(trigger);
            }            
            SetSnapshot(unitMetadata.SnapShotData);
        }

        private void AddTrggerProp(List<int> prop)
        {
            if (prop == null)
            {
                return;
            }
            if (triggerProps == null)
            {
                triggerProps = new Dictionary<int, List<List<int>>>();
            }

            List<List<int>> propList;
            if (!triggerProps.TryGetValue(prop[0], out propList))
            {
                propList = new List<List<int>>();
                triggerProps.Add(prop[0],propList);
            }
            propList.Add(prop);
        }
        /// <summary>
        /// 触碰处理
        /// </summary>
        public virtual void Collision(long toucherUnitId)
        {
            // MistBattleVirtualServer.Instance.SC_RemoveObj(UnitId);

            OnCollision(toucherUnitId);
        }
        protected void SetPositionByProVec(ProtoVector pv)
        {
            // var curpos = MistUnit.ServerPos2GridPos(pv);
            // if (curpos.x != Position.x || curpos.y != Position.y)
            // {
            //     serverPosition = new ProtoVector(){X = pv.X,Y = pv.Y};
            //     Position = curpos;//MistUnit.ServerPos2GridPos(pv);
            //     OnChangePosition();                
            // }
            if (pv.X != serverPosition.X || pv.Y != serverPosition.Y)
            {
                serverPosition = new ProtoVector(){X = pv.X,Y = pv.Y};
                Position = MistUnit.ServerPos2GridPos(pv);
                OnChangePosition();
            }
        }

        public virtual void SetSnapshot(UnitSnapShot snapshot)
        {
            SetPositionByProVec(snapshot.Pos);
        }

        /// <summary>
        /// 坐标改变
        /// </summary>
        protected virtual void OnChangePosition()
        {
        }

        protected virtual void OnCollision(long toucherUnitId)
        {
            if (unitCfg == null || unitCfg.triggerprop.Count == 0)
            {
                return;
            }

            TriggerProp(MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_TOUCH_COLLISION);
        }

        /// <summary>
        /// 移除场景单元对象
        /// </summary>
        public virtual void RemoveSelf()
        {
            MistBattleVirtualServer.Instance.SC_RemoveObj(UnitId);
            OnTriggerPassAway();
            Dispose();
        }

        /// <summary>
        /// 通关触发
        /// </summary>
        public virtual void OnTriggerPassAway()
        {
            if (unitCfg == null || unitCfg.triggerprop.Count == 0)
            {
                return;
            }

            TriggerProp(MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_PASS_ADD);
            TriggerProp(MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_PASS_REMOVE);
        }

        protected MistVirtualServerUnitProp GetUnityProp(MistUnitPropTypeEnum typeEnum)
        {
            unitProps.TryGetValue(typeEnum, out MistVirtualServerUnitProp unitProp);
            return unitProp;
        }

        protected List<List<int>> GetTriggerProp(int triggerId)
        {
            triggerProps.TryGetValue(triggerId, out List<List<int>> propList);
            return propList;
        }
        protected void TriggerProp(int triggerId)
        {
            if (!triggerProps.TryGetValue(triggerId, out List<List<int>> propList))
            {
                return;
            }

            foreach (var prop in propList)
            {
                TriggerProp(prop);
            }
        }
        protected void TriggerProp(List<int> trigger)
        {
            switch (trigger[0])
            {
                case MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_PASS_ADD:
                    MistBattleVirtualServer.Instance.UnitMgr.Create(trigger[1]);
                    break;
                case MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_PASS_REMOVE:
                    MistBattleVirtualServer.Instance.UnitMgr.RemoveUnit(trigger[1]);
                    break;
                case MistVirtualServerConstDefine.UNIT_TRIGGER_PROP_TOUCH_COLLISION:
                    MistBattleVirtualServer.Instance.SC_ChangePos(trigger[1],trigger[2],trigger[3],trigger[4]);
                    break;
                default:
                    Debug.LogError("触发不支持类型 " + trigger[1]);
                    break;
            }
        }

        private MistVirtualServerUnitProp CreateUnitProp(MistUnitPropTypeEnum typeEnum, long propVal)
        {
            MistVirtualServerUnitProp ret = null;
            switch (typeEnum)
            {
                case MistUnitPropTypeEnum.MuptLifeTime:
                case MistUnitPropTypeEnum.MuptRebornTime:
                    ret = new MistVirtualServerUnitPropTimeFeature();
                    break;
                default:
                    ret = new MistVirtualServerUnitPropNormal();
                    break;
            }

            if (ret != null)
            {
                ret.SetData(typeEnum, propVal);
            }

            return ret;
        }

        public virtual void Dispose()
        {
            if (unitProps != null)
            {
                foreach (var unitProp in unitProps)
                {
                    unitProp.Value.Dispose();
                }
            }
        }
    }
}