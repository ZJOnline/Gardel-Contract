using ETModel.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WarTileTriggers
{
    [Serializable]
    public class WarTileTrigger
    {
        [SerializeField]
        public TheWarCellPropertyEnum ListenType;
        [SerializeField]
        public List<Condition> ConditionList;
        /// <summary> 过度效果 </summary>
        public List<TriggerAction> ExcessiveActions;
        /// <summary> 最终效果 </summary>
        public List<TriggerAction> FinalActions;
        private Coroutine actionExecuting;

        [NonSerialized]
        public TriggerManager HostManager;
        /// <summary>运行时产生的特效,key:sourceGo,value:instanceGo </summary>
        public HashSet<GameObject> RuntimeEffects { get; private set; } = new HashSet<GameObject>();

        private bool m_isActived;

        [Serializable]
        public enum LogicEnum
        {
            /// <summary> == </summary>
            [EnumLabel("等于")]
            Equal,
            /// <summary> > </summary>
            [EnumLabel("大于")]
            Greater_Than,
            /// <summary> >= </summary>
            [EnumLabel("大于等于")]
            GreaterOrEqual_Than,
            /// <summary> < </summary>
            [EnumLabel("大于等于")]
            Less_Than,
            /// <summary> <= </summary>
            [EnumLabel("小于等于")]
            LessOrEqual_Than
        }

        /// <summary> 判断条件并执行 </summary>
        public void DetermineAndExecute(long newValue, bool skipExcessive)
        {
            var determined = Determine(newValue);

            if (determined && !m_isActived)
            {
                BeginExecuteAction(skipExcessive);
                m_isActived = true;
            }
            else if (!determined && m_isActived)
            {
                CancelActionIfExecuting();
            }
        }

        /// <summary> 判断条件是否满足 </summary>
        bool Determine(long value)
        {
            if (ConditionList == null) return false;

            foreach (var condition in ConditionList)
            {
                if (!condition.Determine(value)) return false;
            }

            return true;
        }

        void BeginExecuteAction(bool skipExcessive)
        {
            if (TheWarMapController.Instance == null) return;

            actionExecuting = TheWarMapController.Instance.StartCoroutine(ExecuteAction(skipExcessive));
        }

        public void CancelActionIfExecuting()
        {
            m_isActived = false;
            RecoverTriggerAction();
            if (TheWarMapController.Instance == null) return;
            if (actionExecuting == null) return;

            TheWarMapController.Instance.StopCoroutine(actionExecuting);
            actionExecuting = null;
        }

        /// <summary> 还原触发器对WarTile做出的所有改变 </summary>
        public void RecoverTriggerAction()
        {
            foreach (var effectGo in RuntimeEffects)
                TheWarMapController.Instance?.EffectManager?.ReleaseEffect(effectGo);

            RuntimeEffects.Clear();
        }

        IEnumerator ExecuteAction(bool skipExcessive)
        {
            if (!skipExcessive && ExcessiveActions != null)
            {
                foreach (var action in ExcessiveActions)
                {
                    var itor = action.StartAction(this);
                    while (itor.MoveNext()) yield return itor.Current;
                }
            }
            if (FinalActions != null)
            {
                foreach (var action in FinalActions)
                {
                    var itor = action.StartAction(this);
                    while (itor.MoveNext()) yield return itor.Current;
                }
            }

            actionExecuting = null;
        }

        [Serializable]
        public class Condition
        {
            public long ConditionValue;
            public LogicEnum Logic;

            public bool Determine(long value)
            {
                switch (Logic)
                {
                    case LogicEnum.Equal: return value == ConditionValue;
                    case LogicEnum.GreaterOrEqual_Than: return value >= ConditionValue;
                    case LogicEnum.Greater_Than: return value > ConditionValue;
                    case LogicEnum.LessOrEqual_Than: return value <= ConditionValue;
                    case LogicEnum.Less_Than: return value < ConditionValue;
                    default: return false;
                }
            }

#if UNITY_EDITOR
            public object ConvertRawConditionValue(Type targetType)
            {
                if (targetType == TilePropertyAttribute.BoolType)
                {
                    return ConditionValue == 0 ? false : true;
                }
                else if (targetType == TilePropertyAttribute.FloatType)
                {
                    return ConditionValue.NetLong2Float();
                }
                else if (targetType == TilePropertyAttribute.IntType)
                {
                    return (int)ConditionValue;
                }
                else if (targetType == TilePropertyAttribute.LongType)
                {
                    return (long)ConditionValue;
                }
                else if (targetType == TilePropertyAttribute.Vector2IntType)
                {
                    return ConditionValue.ToVector2Int();
                }
                else if (targetType.IsEnum)
                {
                    return (int)ConditionValue;
                }

                return default;
            }

            public void SetConditionValue(object res, Type targetType)
            {
                if (targetType == TilePropertyAttribute.BoolType)
                {
                    var value = (bool)res;
                    ConditionValue = value ? 1 : 0;
                }
                else if (targetType == TilePropertyAttribute.FloatType)
                {
                    var value = (float)res;
                    ConditionValue = (long)(value * 1000);
                }
                else if (targetType == TilePropertyAttribute.IntType)
                {
                    var value = (int)res;
                    ConditionValue = value;
                }
                else if (targetType == TilePropertyAttribute.LongType)
                {
                    var value = (long)res;
                    ConditionValue = value;
                }
                else if (targetType.IsEnum)
                {
                    var value = (int)res;
                    ConditionValue = value;
                }
            }
#endif
        }
    }
}
