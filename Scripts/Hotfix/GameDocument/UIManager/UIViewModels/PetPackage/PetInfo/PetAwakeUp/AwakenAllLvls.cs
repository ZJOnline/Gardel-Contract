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
    /// <summary>
    /// 查看觉醒的所有总阶数等级情况
    /// </summary>
    [UIViewModel("AwakenAllLvls", EnumUIType.Window)]
    public partial class AwakenAllLvls : UIViewModelBase
    {
        const string greenColor = "#16ff16";
        const string whiteColor = "#ffffff";
        PetViewManager manager;
        List<AwakeLvlData> awakeLvlDatas = new List<AwakeLvlData>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
        }
        protected override void OnShow()
        {
            ScrollView.verticalNormalizedPosition = 0;
            layout_UIControlPool.UpdateList<AwakeLvlData, AwakeLvlItem>(awakeLvlDatas);
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(PetInfo petInfo)
        {
            awakeLvlDatas.Clear();
            foreach (var it in manager.PetAwakenLogic.PetAwakeUpProperties)
            {
                if (it.Key.z == 0)
                    continue;
                if (it.Key.x == ((int)PetProperty.AllMainProp) && it.Key.y == petInfo.PetConfig.propertymodel)
                {
                    int upLvl = it.Key.z;
                    string propertyName = string.Format(GameDocument.Instance.StrLib[1690], upLvl);
                    string str = string.Empty;
                    foreach (var s in it.Value.addpercentage)
                    {
                        if (!string.IsNullOrEmpty(str))
                        {
                            str += ",";//逗号分隔
                        }
                        if (s[0] >= PropertyTool.MinExtendPropety)
                        {
                            str += GameDocument.Instance.StrLib[PropertyUtil.GetPropertyConfig(s[0]).name] + ColorStringUtil.JiaHao + s[1].GetKPrecentValue() + ColorStringUtil.BaiFenHao;
                        }
                        else
                        {
                            str += GameDocument.Instance.StrLib[PropertyUtil.GetPropertyConfig(s[0]).name] + ColorStringUtil.JiaHao + s[1];
                        }
                    }
                    bool isLock = petInfo.UpLvl < upLvl;
                    if (!isLock)
                    {
                        propertyName = propertyName.SetColorByForamt(greenColor);
                        str = str.SetColorByForamt(greenColor);
                    }
                    else
                    {
                        propertyName = propertyName.SetColorByForamt(whiteColor);
                        str = str.SetColorByForamt(whiteColor);
                    }
                    awakeLvlDatas.Add(new AwakeLvlData() { isLock = isLock, nameStr = propertyName, numberString = str });
                }
            }
            layout_UIControlPool.UpdateList<AwakeLvlData, AwakeLvlItem>(awakeLvlDatas);
        }
    }
}