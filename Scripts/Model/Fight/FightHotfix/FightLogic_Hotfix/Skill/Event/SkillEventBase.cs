using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Skill.SkillEvent
{
    public class SkillEventBase : IDeserializeJson
    {
        /// <summary>
        /// 技能配置
        /// </summary>
        private SkillInfo skillInfo = null;

        /// <summary>
        /// 父事件
        /// </summary>
        private SkillEventBase parent = null;

        /// <summary>
        /// 事件层级
        /// </summary>
        private int layerIndex = 0;


        /// <summary>
        /// SkillEvent类型
        /// </summary>
        public SKILL_EVENT_TYPE eventType = SKILL_EVENT_TYPE.Action;

        /// <summary>
        /// 触发时间
        /// </summary>
        public float time = 0.0f;

        /// <summary>
        /// 执行次数
        /// </summary>
        public int times = 1;

        /// <summary>
        /// 执行间隔
        /// </summary>
        public float interval = 0.0f;

        /// <summary>
        /// 子节点
        /// </summary>
        public List<SkillEventBase> children = new List<SkillEventBase>();


        public virtual void FromJsonNode(JsonData json)
        {
            eventType = (SKILL_EVENT_TYPE)((int)json["eventType"]);
            time = json["time"].toFloat();
            times = json["times"].toInt();
            interval = json["interval"].toFloat();

            children.Clear();
            var list = json["children"];
            for (int i = 0; i < list.Count; i++)
            {
                var child = InstanceSkillEvent(list[i]);
                child.SetSkillInfo(skillInfo);
                child.SetParent(this);
                child.FromJsonNode(list[i]);
                children.Add(child);
            }
        }

        public void SetSkillInfo(SkillInfo value)
        {
            skillInfo = value;
        }

        public SkillInfo GetSkillInfo()
        {
            return skillInfo;
        }

        public void SetParent(SkillEventBase value)
        {
            parent = value;
            RefreshLayerIndex();
        }

        public SkillEventBase GetParent()
        {
            return parent;
        }

        public int GetLayerIndex()
        {
            return layerIndex;
        }

        protected void RefreshLayerIndex()
        {
            layerIndex = parent.GetLayerIndex() + 1;
            foreach (var child in children)
            {
                child.RefreshLayerIndex();
            }
        }

        public void Delete()
        {
            if (parent != null)
            {
                parent.RemoveChild(this);
            }
            parent = null;
            skillInfo = null;
            ClearChild();
        }

        public void CreateChild()
        {
            SkillEventBase skillEvent = InstanceSkillEvent(SKILL_EVENT_TYPE.Action);
            skillEvent.SetParent(this);
            skillEvent.SetSkillInfo(skillInfo);
            AddChild(skillEvent);
        }

        public void Copy()
        {
            var jsonStr = JsonMapper.ToJson(this);
            var jsonData = JsonMapper.ToObject(jsonStr);
            var copySkillEvent = SkillEventBase.InstanceSkillEvent(eventType);
            copySkillEvent.FromJsonNode(jsonData);

            var index = parent.children.IndexOf(this);
            parent.InsertChild(index, copySkillEvent);
            copySkillEvent.SetParent(parent);
            copySkillEvent.SetSkillInfo(skillInfo);
        }

        public void LeftMove()
        {
            int i = parent.children.IndexOf(this);
            if (i > 0)
            {
                parent.RemoveChild(this);
                parent.InsertChild(i - 1, this);
            }
        }

        public void RightMove()
        {
            int i = parent.children.IndexOf(this);
            if (i < parent.children.Count - 1)
            {
                parent.RemoveChild(this);
                parent.InsertChild(i + 1, this);
            }
        }

        public void MoveUp()
        {
            if (parent.parent != null)
            {
                int i = parent.parent.children.IndexOf(parent);
                parent.RemoveChild(this);
                parent.parent.InsertChild(i + 1, this);
                SetParent(parent.parent);
            }
        }

        public void MoveDown()
        {
            int i = parent.children.IndexOf(this);
            if (i - 1 >= 0)
            {
                SkillEventBase skillEvent = parent.children[i - 1];
                parent.RemoveChild(this);
                skillEvent.AddChild(this);
                SetParent(skillEvent);
            }
        }

        public void Replace(SkillEventBase source, SkillEventBase target)
        {
            var index = children.IndexOf(source);
            if (index >= 0)
            {
                RemoveChildAt(index);
            }
            InsertChild(index > 0 ? index : 0, target);
        }

        protected virtual void AddChild(SkillEventBase skillEvent)
        {
            children.Add(skillEvent);
        }

        protected virtual void RemoveChild(SkillEventBase skillEvent)
        {
            children.Remove(skillEvent);
        }

        protected virtual void RemoveChildAt(int index)
        {
            children.RemoveAt(index);
        }

        protected virtual void InsertChild(int index, SkillEventBase skillEvent)
        {
            children.Insert(index, skillEvent);
        }

        protected virtual void ClearChild()
        {
            children.Clear();
        }


        public static SkillEventBase InstanceSkillEvent(SKILL_EVENT_TYPE eventType)
        {
            SkillEventBase skillEvent = null;
            switch (eventType)
            {
                case SKILL_EVENT_TYPE.State:
                    skillEvent = new SkillEventState();
                    break;
                case SKILL_EVENT_TYPE.Random:
                    skillEvent = new SkillEventRandom();
                    break;
                case SKILL_EVENT_TYPE.End:
                    skillEvent = new SkillEventEnd();
                    break;
                case SKILL_EVENT_TYPE.Action:
                    skillEvent = new SkillEventAction();
                    break;
                case SKILL_EVENT_TYPE.FX:
                    skillEvent = new SkillEventFx();
                    break;
                case SKILL_EVENT_TYPE.AOE:
                    skillEvent = new SkillEventAOE();
                    break;
                case SKILL_EVENT_TYPE.Bullet:
                    skillEvent = new SkillEventBullet();
                    break;
                case SKILL_EVENT_TYPE.HitSelf:
                    skillEvent = new SkillEventHitSelf();
                    break;
                case SKILL_EVENT_TYPE.Visible:
                    skillEvent = new SkillEventVisible();
                    break;
                case SKILL_EVENT_TYPE.ChangePos:
                    skillEvent = new SkillEventChangePos();
                    break;
                case SKILL_EVENT_TYPE.FixRush:
                    skillEvent = new SkillEventFixRush();
                    break;
                case SKILL_EVENT_TYPE.CameraShake:
                    skillEvent = new SkillEventCameraShake();
                    break;
                case SKILL_EVENT_TYPE.Throw:
                    skillEvent = new SkillEventThrow();
                    break;
                case SKILL_EVENT_TYPE.Move:
                    skillEvent = new SkillEventMove();
                    break;
                case SKILL_EVENT_TYPE.MagicCircle:
                    skillEvent = new SkillEventMagicCircle();
                    break;
                case SKILL_EVENT_TYPE.Chain:
                    skillEvent = new SkillEventChain();
                    break;
                case SKILL_EVENT_TYPE.Summon:
                    skillEvent = new SkillEventSummon();
                    break;
                case SKILL_EVENT_TYPE.Audio:
                    skillEvent = new SkillEventAudio();
                    break;
                case SKILL_EVENT_TYPE.Flutter:
                    skillEvent = new SkillEventFlutter();
                    break;
                case SKILL_EVENT_TYPE.RushTarget:
                    skillEvent = new SkillEventRushTarget();
                    break;
                case SKILL_EVENT_TYPE.ToAndFroTarget:
                    skillEvent = new SkillEventToAndFroTarget();
                    break;
            }
            skillEvent.eventType = eventType;
            return skillEvent;
        }

        public static SkillEventBase InstanceSkillEvent(JsonData json)
        {
            var type = (SKILL_EVENT_TYPE)((int)json["eventType"]);
            var instance = InstanceSkillEvent(type);
            return instance;
        }
    }
}
