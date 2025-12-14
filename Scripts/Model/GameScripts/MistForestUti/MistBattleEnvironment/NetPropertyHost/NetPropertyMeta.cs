using ETModel.Proto;
using Google.Protobuf.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameClass
{
    public class NetPropertyMeta
    {
        public MistUnitTypeEnum UnitType;
        /// <summary> 游戏业务参数集 </summary>
        public NetPropertyDict NetPropertySet;
        public RepeatedField<ComplexPropTypeEnum> ComplexKeys;
        public RepeatedField<ComplexPropertyValues> ComplexValues;
        /// <summary> 朝向 </summary>
        public Vector2 Toward;
        /// <summary> 位置 </summary>
        public Vector2 Position;
        public List<UnitBuffData> BuffInfos = new List<UnitBuffData>();

        public NetPropertyMeta(UnitMetadata meta)
        {
            Parse(meta);
        }

        public void Parse(UnitMetadata meta)
        {
            UnitType = meta.UnitType;
            if (NetPropertySet == null)
                NetPropertySet = new NetPropertyDict(meta.Properties);
            else
                NetPropertySet.Parse(meta.Properties);
            ComplexKeys = meta.ComplexKeys;
            ComplexValues = meta.ComplexValues;
            Toward = meta.SnapShotData.Toward.ToVector2();
            Position = meta.SnapShotData.Pos.ToVector2();
            BuffInfos.Clear();
            for(int i=0;i<meta.BuffData.Count;i++)
            {
                BuffInfos.Add(meta.BuffData[i]);
            }
        }

        public NetPropertyMeta(MistUnitTypeEnum type,
            params (MistUnitPropTypeEnum pType, long pValue)[] properties)
        {
            Parse(type, properties);
        }

        public void Parse(MistUnitTypeEnum type,
            params (MistUnitPropTypeEnum pType, long pValue)[] properties)
        {
            UnitType = type;
            if (NetPropertySet == null)
                NetPropertySet = new NetPropertyDict();
            else
                NetPropertySet.Clear();

            foreach (var prop in properties)
            {
                NetPropertySet.Add(prop.pType, prop.pValue);
            }
        }

        public long GetPropertyValue(MistUnitPropTypeEnum propertyType)
        {
            if (!NetPropertySet.ContainsKey(propertyType))
            {
                return default;
            }
            else
            {
                return NetPropertySet[propertyType];
            }
        }

        public bool UseDefaultValue(MistUnitPropTypeEnum propertyType)
        {
            return !NetPropertySet.ContainsKey(propertyType);
        }

        /// <summary>
        /// 将属性配置重设为默认值
        /// </summary>
        public void ResetPropertyValueToDefualt()
        {
            NetPropertySet.Clear();
        }
    }
}
