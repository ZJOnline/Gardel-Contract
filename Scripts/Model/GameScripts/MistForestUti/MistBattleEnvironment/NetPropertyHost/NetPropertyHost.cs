using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using ETModel.Proto;
using Assets.Scripts.Model.GameScripts;
using Excel;
using Google.Protobuf.Collections;

namespace GameClass
{
    public class NetPropertyHost : IPoolableObject<NetPropertyMeta>
    {
        public static readonly Type TYPE_INT = typeof(int);
        public static readonly Type TYPE_LONG = typeof(long);
        public static readonly Type TYPE_BOOLEAN = typeof(bool);
        public static readonly Type TYPE_FLOAT = typeof(float);
        public static readonly Type TYPE_VECTOR2 = typeof(Vector2);

        public MistUnitTypeEnum UnitType { get; private set; }

        private Dictionary<MistUnitPropTypeEnum, long> m_propertyDict = new Dictionary<MistUnitPropTypeEnum, long>();
        private Dictionary<ComplexPropTypeEnum, List<long>> m_complexPropertyDict = new Dictionary<ComplexPropTypeEnum, List<long>>();

        public event Action<MistUnitPropTypeEnum, long, long> OnPropertyChangedEvent;
        public event Action OnComplexPropertyChangedEvent;

        public NetPropertyHost(NetPropertyMeta metaData)
        {
            Reactive(metaData);
        }

        public virtual void Reactive(NetPropertyMeta meta)
        {
            if (meta != null) _init(meta);
        }

        public virtual void Dismiss()
        {
            m_propertyDict.Clear();
            m_complexPropertyDict.Clear();
            OnPropertyChangedEvent = null;
            OnComplexPropertyChangedEvent = null;
            UnitType = default;
        }

        public virtual void RefreshData(NetPropertyMeta metaData)
        {
            FillMetaData(metaData);
        }

        public virtual void FillMetaData(NetPropertyMeta metaData)
        {
            _init(metaData);
        }

        public void _init(NetPropertyMeta metaData)
        {
            m_propertyDict.Clear();
            _initNetProperty(metaData.NetPropertySet);
            InitComplextProperty(metaData.ComplexKeys, metaData.ComplexValues);
            UnitType = metaData.UnitType;
        }

        void _initNetProperty(NetPropertyDict registPropertyList)
        {
            foreach (var item in registPropertyList)
            {
                _addProperty(item.Key, item.Value);
            }
        }

        void _addProperty(MistUnitPropTypeEnum propertyId, long value)
        {
            m_propertyDict[propertyId] = value;
        }

        public Dictionary<MistUnitPropTypeEnum, long> GetProperties()
        {
            return m_propertyDict;
        }

        public static int GetPropertyInt(long propertyValue)
        {
            return (int)propertyValue;
        }

        public static long GetPropertyLong(long propertyValue)
        {
            return propertyValue;
        }

        public static bool GetPropertyBool(long propertyValue)
        {
            return propertyValue == 0 ? false : true;
        }

        public static float GetPropertyFloat(long propertyValue)
        {
            return propertyValue.NetLong2Float();
        }

        public static Vector2 GetPropertyVector2(long propertyValue)
        {
            var temp = NetPropertyTools.GetHighLow(propertyValue);
            int height = temp[0];
            int low = temp[1];

            return new Vector2(height.NetInt2Flaot(), low.NetInt2Flaot());
        }

        protected int GetPropertyValueInt(MistUnitPropTypeEnum propertyID)
        {
            if (m_propertyDict.TryGetValue(propertyID, out long value))
            {
                return GetPropertyInt(value);
            }
            else
            {
                return default;
            }
        }

        protected long GetPropertyValueLong(MistUnitPropTypeEnum propertyID)
        {
            if (m_propertyDict.TryGetValue(propertyID, out long value))
            {
                return GetPropertyLong(value);
            }
            else
            {
                return default;
            }
        }

        protected bool GetPropertyValueBool(MistUnitPropTypeEnum propertyID)
        {
            if (m_propertyDict.TryGetValue(propertyID, out long value))
            {
                return GetPropertyBool(value);
            }
            else
            {
                return default;
            }
        }

        protected float GetPropertyValueFlaot(MistUnitPropTypeEnum propertyID)
        {
            if (m_propertyDict.TryGetValue(propertyID, out long value))
            {
                return GetPropertyFloat(value);
            }
            else
            {
                return default;
            }
        }

        protected Vector2 GetPropertyValueVector2(MistUnitPropTypeEnum propertyID)
        {
            if (m_propertyDict.TryGetValue(propertyID, out long value))
            {
                return GetPropertyVector2(value);
            }
            else
            {
                return default;
            }
        }

        /// <summary>
        /// 改变数值，并触发PropertyChange事件回调
        /// </summary>
        /// <param name="id"></param>
        /// <param name="value"></param>
        public void SetPropertyValue(MistUnitPropTypeEnum id, long value)
        {
            long oldValue = 0;
            if (m_propertyDict.ContainsKey(id)) oldValue = m_propertyDict[id];
            m_propertyDict[id] = value;
            OnPropertyChanged(id, oldValue, value);
        }

        protected virtual void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            OnPropertyChangedEvent?.Invoke(changeProperty, oldValue, newValue);
        }



        #region Complext Property
        private void InitComplextProperty(RepeatedField<ComplexPropTypeEnum> keys, RepeatedField<ComplexPropertyValues> values)
        {
            for (var i = 0; i < keys.Count; i++)
            {
                m_complexPropertyDict.Add(keys[i], values[i].Values.ToList());
            }
        }

        public void UpdateComplexProperty(EnumUpdateComplexPropType updateType, RepeatedField<ComplexPropTypeEnum> keys, RepeatedField<ComplexPropertyValues> values)
        {
            for (var i = 0; i < keys.Count; i++)
            {
                UpdateComplexProperty(updateType, keys[i], values[i].Values);
            }
        }

        public void UpdateComplexProperty(EnumUpdateComplexPropType updateType, ComplexPropTypeEnum propType, RepeatedField<long> updateValues)
        {
            if (updateValues == null)
                return;
            var updateList = updateValues.ToList();
            switch (updateType)
            {
                case EnumUpdateComplexPropType.EucptAll:
                    m_complexPropertyDict[propType] = updateList;
                    break;
                case EnumUpdateComplexPropType.EucptAdd:
                    {
                        if (m_complexPropertyDict.TryGetValue(propType, out List<long> valueList))
                        {
                            valueList.AddRange(updateList);
                        }
                        else
                        {
                            m_complexPropertyDict[propType] = updateList;
                        }
                    }
                    break;
                case EnumUpdateComplexPropType.EucptRemove:
                    {
                        if (m_complexPropertyDict.TryGetValue(propType, out List<long> valueList))
                        {
                            foreach (var value in updateValues)
                            {
                                valueList.Remove(value);
                            }
                        }
                    }
                    break;
            }
            OnComplexPropertyChangedEvent?.Invoke();
        }

        public bool HasComplexPropertyValue(ComplexPropTypeEnum propType, long value)
        {
            if (m_complexPropertyDict.TryGetValue(propType, out List<long> valueList))
            {
                return valueList.Contains(value);
            }
            return false;
        }

        public List<long> GetCompolexPropertyValue(ComplexPropTypeEnum propType)
        {
            if (m_complexPropertyDict.TryGetValue(propType, out List<long> value))
            {
                return value;
            }
            return null;
        }
        #endregion
    }
}
