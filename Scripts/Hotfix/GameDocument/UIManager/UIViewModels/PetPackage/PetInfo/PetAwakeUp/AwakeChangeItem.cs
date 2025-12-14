using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public partial class AwakeChangeItem : UIControllerBase, IUIPool<AwakeChangeData>
    {
        [UIFieldInit("typeName")]
        public GameClass.UI.LocalizationText typeName;
        [UIFieldInit("icon")]
        public UnityEngine.UI.Image icon;
        [UIFieldInit("layout")]
        public UnityEngine.UI.VerticalLayoutGroup layout_VerticalLayoutGroup;
        [UIFieldInit("layout")]
        public ETHotfix.UIControlPool layout_UIControlPool;

        List<AwakenAllPropertys_PropertyData> list = new List<AwakenAllPropertys_PropertyData>();


        public void PoolSetData(AwakeChangeData data)
        {
            list.Clear();
            list.Add(new AwakenAllPropertys_PropertyData() { AwakeLvl = data.AwakeLvl, Type = AwakenAllPropertysType.BaseProperty, Number =data.BaseProperty });
            if (data.FixAddtion > 0) {
                list.Add(new AwakenAllPropertys_PropertyData() { AwakeLvl = data.AwakeLvl, Type = AwakenAllPropertysType.AwakenProperty, Number = data.FixAddtion });
            }
            if (data.PercentageAddtion > 0) {
                list.Add(new AwakenAllPropertys_PropertyData() { AwakeLvl = data.AwakeLvl, Type = AwakenAllPropertysType.AwakenPercenttage, Number = data.PercentageAddtion });
            }
            var config = PropertyUtil.GetPropertyConfig((int)data.AwakeType);
            typeName.text = GameDocument.Instance.StrLib[config.name];
            icon.SetSprite(config.icon);
            layout_UIControlPool.UpdateList<AwakenAllPropertys_PropertyData, AwakenAllPropertys_PropertyItem>(list);
        }
    }
    public struct AwakeChangeData
    {
        /// <summary>
        /// 觉醒等级
        /// </summary>
        public int AwakeLvl;
        /// <summary>
        /// 固定值加成
        /// </summary>
        public int FixAddtion;
        /// <summary>
        /// 千分比加成
        /// </summary>
        public int PercentageAddtion;
        /// <summary>
        /// 觉醒类型
        /// </summary>
        public int AwakeType;
        /// <summary>
        /// 基础属性
        /// </summary>
        public int BaseProperty;
        /// <summary>
        /// 总阶数
        /// </summary>
        public int UpLvl;


    }
}