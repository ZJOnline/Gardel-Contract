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
using System.Text;

namespace ETHotfix
{ /// <summary>
  /// 符文强化
  /// </summary>
    [UIViewModel("RuneBriefView", EnumUIType.Window)]
    public partial class RuneBriefView : UIViewModelBase, IUIUpdator
    {
        List<RuneNumberProperty> propertyItems = new List<RuneNumberProperty>();
        private RuneManager manager;
        private StrLib strLib;
        private string names;
        private Rune runeInfo;
        Dictionary<int, long> propertys = new Dictionary<int, long>();
        private int popupFrame;
        public List<int> sortProperties;
        public Dictionary<int, int> sortPropertiesIndexDic = new Dictionary<int, int>();
        StringBuilder stringBuilder = new StringBuilder();
        const string triggerColorCode = "#07A807";//触发套装属性
        const string nottriggerColorCode = "#6f6f6f";//没有触发套装属性
        protected override void OnAwake()
        {
            sortProperties = GameDocument.Instance.GameConfig.runeallproperies;
            manager = GameDocument.Instance.RuneManager;
            strLib = GameDocument.Instance.StrLib;
            Mask.EnableRaycast = false;
            Mask.Visible = false;
            for (int i = 0; i < sortProperties.Count; i++)
            {
                GameObject go = PropertyParent.transform.AddInsChild(RuneNumberProperty_RuneNumberProperty.gameObject);
                RuneNumberProperty item = AddMissingController<RuneNumberProperty>(go);
                item.gameObject.transform.SetParent(PropertyParent.transform);
                propertyItems.Add(item);
                sortPropertiesIndexDic.Add(sortProperties[i], i);
            }
        }

        public void LoadPackageRuneInfo(ETHotfix.Proto.Rune rune, List<Proto.Rune> runeSave = null)
        {
            PropertyInit();

            popupFrame = Time.frameCount;
            basePropertys_UIControlPool.UpdateList<RunePropertieyEntity, PropertyItem>(rune.RuneBaseProperty.Property.ToList());
            names = PetTools.GetPropertyNameByType(rune.RuneBaseProperty.Property[0].PropertyType);
            lv.text = rune.GetRuneLvlStrWithMax();
            var runeProperty = manager.PetRuneBaseFindId(rune.RuneBookId);
            if (runeProperty != null)
            {
                runeName.text = strLib[runeProperty.runename];
                QualityItem.SetInfo(new RewardView(RewardTypeEnum.RteRune, rune.RuneBookId, 1));
            }
            RuneData(rune, runeSave);
        }


        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    Hide();
                }
            }
        }


        /// <summary>
        /// 给界面赋值
        /// </summary>
        /// <param name="rune"></param>
        private void RuneData(ETHotfix.Proto.Rune rune, List<Proto.Rune> runeSave)
        {
            SetRuneInfo(rune);
            int suitCount = 0;
            if (runeSave != null)
            {
                for (int i = 0; i < runeSave.Count; i++)
                {
                    if (manager.PetRuneBaseFindId(runeSave[i].RuneBookId).runesuit == manager.PetRuneBaseFindId(rune.RuneBookId).runesuit && runeSave[i].Id != rune.Id)
                    {
                        suitCount++;
                    }
                }
            }
            SetSuitInfo(rune, suitCount);
        }
        private void SetRuneInfo(ETHotfix.Proto.Rune rune)
        {
            runeInfo = rune;
            SetRuneLvl(rune);
            propertys.Clear();
            RunePropertieyEntity propertyEntity = null;
            if (rune.RuneExProperty != null)
            {
                for (int i = 0; i < rune.RuneExProperty.Property.Count; i++)
                {
                    propertyEntity = rune.RuneExProperty.Property[i];
                    if (!propertys.ContainsKey(propertyEntity.PropertyType))
                    {
                        propertys[propertyEntity.PropertyType] = 0;
                    }
                    propertys[propertyEntity.PropertyType] += propertyEntity.PropertyValue;
                }
            }
            foreach (var it in propertys)
            {
                names = PetTools.GetPropertyNameByType(it.Key);
                if (sortPropertiesIndexDic.ContainsKey(it.Key))
                {
                    int index = sortPropertiesIndexDic[it.Key];
                    propertyItems[index].SetSimpleValue(it.Key, it.Value);
                }
                else
                {
                    Debug.LogError($"not find {names}");
                    continue;
                }
            }
            EquipPetItem_EquipPetItem.SetPetIdx(rune.RunePet);
        }
        public void SetRuneLvl(Rune rune)
        {
            intensifyLv.text = rune.GetRuneLvlUpStr();
            //if (rune.RuneLvl >= maxNewProLvl)
            //{
            //    lv.text = $"{rune.RuneLvl - maxNewProLvl}/{GameDocument.Instance.GameConfig.petrunemaxlvl - maxNewProLvl}";
            //}
            //else
            {
                lv.text = rune.GetRuneLvlStrWithMax();
            }
        }
        public void SetSuitInfo(Rune rune, int suitNumber)
        {
            PetRuneProperties runeCfg = manager.PetRuneBaseFindId(rune.RuneBookId);
            PetRuneSuitProperties petRuneSuitProperties = manager.PetRuneSuitById(runeCfg.runesuit);
            int suitSum = suitNumber + 1;
            suitName.text = $"{strLib[914]}:   {strLib[petRuneSuitProperties.suitname]} ({suitSum}/4)";
            stringBuilder.Clear();
            var buffIds = GameDocument.Instance.RuneManager.GetRuneBuffid(runeCfg.runesuit);
            for (int i = 0; i < buffIds.Count; i++)
            {
                List<int> list = buffIds[i];
                BuffDisplayCfg buffDisplay = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"][list[1]];
                var str = string.Format(GameDocument.Instance.StrLib[1611], list[0], buffDisplay.GetBuffDesc());
                string colorCode = triggerColorCode;
                if (suitSum >= list[0])
                {
                    colorCode = triggerColorCode;
                }
                else
                {
                    colorCode = nottriggerColorCode;
                }
                str = str.SetColorByForamt(colorCode);
                stringBuilder.AppendLine(str);
            }
            content.text = stringBuilder.ToString();
        }

        private void PropertyInit()
        {
            basePropertys_UIControlPool.UpdateList<List<int>, PropertyItem>(null);
            for (int i = 0; i < propertyItems.Count; i++)
            {
                //propertyItems[i].SetSimpleValue((int)sortProperties[i], 0);
                propertyItems[i].Hide();
            }
        }

    }
}