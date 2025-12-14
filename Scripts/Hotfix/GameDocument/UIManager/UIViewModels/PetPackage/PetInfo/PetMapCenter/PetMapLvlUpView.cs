using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("PetMapLvlUpView", EnumUIType.Window)]
    public partial class PetMapLvlUpView : UIViewModelBase
    {
        PetMapManager mapManager;
        Excel.PetCollectLvCfg currentLvlCollect;
        Excel.PetCollectLvCfg nextLvlCollect;
        const string fromat = "{0}/{1}";
        List<PropertyLvlUpdata> propertyLvls = new List<PropertyLvlUpdata>();
        protected override void OnAwake()
        {
            mapManager = GameDocument.Instance.PetMapManager;
            evolve_ButtonEx.onClick.Add(OnLvlUp);
            Btn_Close.onClick.Add(Hide);
        }

        private void OnLvlUp()
        {
            mapManager.ReqPetCollectionLvUp();
            Hide();
        }

        protected override void OnShow()
        {
            if (mapManager.CollectLvl >= mapManager.MaxLvl)
            {
                NoramlPanle.gameObject.SetActive(false);
                MaxLvlPanle.gameObject.SetActive(true);
                maxLvl.text = mapManager.MaxLvl.ToString();
                var cfg = mapManager.GetPetCollectConfigByLvl(mapManager.MaxLvl);
                maxProperties_UIControlPool.UpdateList<List<int>, PropertyItem>(cfg.offerproperty);
                return;
            }

            NoramlPanle.gameObject.SetActive(true);
            MaxLvlPanle.gameObject.SetActive(false);

            currentLvlCollect = mapManager.GetCurrentCollectConfig();
            int nextLvl = mapManager.CollectLvl + 1;
            if (currentLvlCollect.upexp < mapManager.CurExp)
            { //能够升级
                nextLvl = mapManager.TryGetLvlMaxUp(mapManager.CollectLvl);
            }
            nextLvlCollect = mapManager.GetPetCollectConfigByLvl(nextLvl);
            int currentAccumulativeExp = mapManager.GetAccumulativeExp(mapManager.CollectLvl);
            int nextAccumulativeExp = mapManager.GetAccumulativeExp(nextLvl);
            int targetExp = nextAccumulativeExp - currentAccumulativeExp;

            Value_RollNumberText.text =  targetExp.TargetColorByConCom(mapManager.CurExp);
            propertyLvls.Clear();
            foreach (var list in nextLvlCollect.offerproperty)
            {
                var currentList = currentLvlCollect.offerproperty.FirstOrDefault((s) => s[0] == list[0]);
                int currentNumber = 0;
                if (currentList != null)
                {
                    currentNumber = currentList[1];
                }
                propertyLvls.Add(new PropertyLvlUpdata() { current = currentNumber, target = list[1], type = list[0] });
            }
            allProperties_UIControlPool.UpdateList<PropertyLvlUpdata, PropertiesLvlUpItem>(propertyLvls);
            evolve_ButtonEx.interactable = targetExp <= mapManager.CurExp;
            nextlvl.text = nextLvl.ToString();
            currentLvl.text = mapManager.CollectLvl.ToString();
        }
    }
}