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
{
    [UIViewModel("RuneInformationTip", EnumUIType.Window)]
    public partial class RuneInformationTip : UIViewModelBase
    {
        public override bool Topmonst => true;
        RuneManager manager;
        private PetRuneProperties runeInfo;
        List<RuneExPropertyData> runeLockDatas = new List<RuneExPropertyData>();
        private StrLib strLib;

        const string triggerColorCode = "#07A807";//触发套装属性
        const string nottriggerColorCode = "#6f6f6f";//没有触发套装属性
        StringBuilder stringBuilder = new StringBuilder();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            strLib = GameDocument.Instance.StrLib;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void SetInfo(int bookId)
        {
            int realLvl = 1;
            var runeProperty = manager.PetRuneBaseFindId(bookId);
            if (runeProperty != null)
            {
                PetRuneExp petRuneExp = manager.GetPetRuneExpCfg(runeProperty.runetype, runeProperty.runerarity, 1);
                basePropertys_UIControlPool.UpdateList<List<int>, PropertyItem>(petRuneExp.baseproperties);
                runeName.text = GameDocument.Instance.StrLib[runeProperty.runename].SetPetNameByQuality(runeProperty.runerarity);
                PetRarity petRarity = runeProperty.runerarity.GetRarityInfo();
                QualityItem.SetInfo(new RewardView(RewardTypeEnum.RteRune, bookId,1));
            }
            RuneData(runeProperty, realLvl);
        }
        /// <summary>
        /// 给界面赋值
        /// </summary>
        /// <param name="rune"></param>
        private void RuneData(PetRuneProperties rune, int realLvl)
        {
            SetRuneInfo(rune, realLvl);
            int suitCount = 0;
            SetSuitInfo(rune, suitCount);
            // number.text = rune.RuneLvl.ToString();
        }
        private void SetRuneInfo(PetRuneProperties rune, int realLvl)
        {
            this.runeInfo = rune;
            SetRuneLvl(rune);
        }
        public void SetRuneLvl(PetRuneProperties rune)
        {
            intensifyLv_LocalizationText.text = strLib[1097];
            lv.text = RuneUtils.GetRuneLvlStrWithMax(rune.runeid,1);
        }
        public void SetSuitInfo(PetRuneProperties runeCfg, int suitNumber)
        {
            PetRuneSuitProperties petRuneSuitProperties = manager.PetRuneSuitById(runeCfg.runesuit);
            int suitSum = suitNumber + 1;
            suitName.text = $"{strLib[914]}:   {strLib[petRuneSuitProperties.suitname]}";

            stringBuilder.Clear();
            var buffIds = manager.GetRuneBuffid(runeCfg.runesuit);
            for (int i = 0; i < buffIds.Count; i++)
            {
                List<int> list = buffIds[i];
                BuffDisplayCfg buffDisplay = GameDocument.Instance.ExcelLoader.GetExcelData<BuffDisplayCfg>()["id"][list[1]];
                var str = string.Format(GameDocument.Instance.StrLib[1611], list[0], buffDisplay.GetBuffDesc());
                //string colorCode = triggerColorCode;
                //if (suitSum >= list[0])
                //{
                //    colorCode = triggerColorCode;
                //}
                //else
                //{
                //    colorCode = nottriggerColorCode;
                //}
                //str = str.SetColorByForamt(colorCode);
                stringBuilder.AppendLine(str);
            }
            content.text = stringBuilder.ToString();
        }
    }
}