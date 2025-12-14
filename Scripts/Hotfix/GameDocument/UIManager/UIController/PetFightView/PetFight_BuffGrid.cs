using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix.GameManager;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_BuffGrid : UIControllerBase
    {
        [UIFieldInit("BuffItem")]
        public GameObject BuffItemTemplate;

        private Dictionary<int, PetFight_BuffItem> runtimeBuffItems = new Dictionary<int, PetFight_BuffItem>();

        public CampEnum Camp { get; private set; }

        public void SetData(CampEnum camp)
        {
            BuffItemTemplate.SetActive(false);

            Camp = camp;
            foreach (var item in runtimeBuffItems.Values)
                GameObject.Destroy(item.gameObject);
            runtimeBuffItems.Clear();

            GameDocument.Instance.FightManager.DisplayBuffDic.TryGetValue(camp, out Dictionary<int, int> rawData);

            if (rawData != null)
            {
                foreach (var buffInfo in rawData)
                {
                    UpdateBuffItemUI(buffInfo.Key, buffInfo.Value);
                }
            }

            EventManager.Regist(EventId.UpdateOrAddBuffDisplay, UpdateBuffItem);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.UpdateOrAddBuffDisplay, UpdateBuffItem);
        }

        private void UpdateBuffItemUI(int buffId, int buffCount)
        {
            PetFight_BuffItem itemUI = null;
            if (!runtimeBuffItems.ContainsKey(buffId))
            {
                var go = GameObject.Instantiate(BuffItemTemplate, gameObject.transform) as GameObject;
                itemUI = AddMissingController<PetFight_BuffItem>(go);
                runtimeBuffItems.Add(buffId, itemUI);
            }
            else
            {
                itemUI = runtimeBuffItems[buffId];
            }

            itemUI.SetBuff(buffId, buffCount);
        }

        private void UpdateBuffItem(object camp_o, object buffId_o, object buffCount_o)
        {
            if (camp_o is CampEnum camp)
            {
                if (camp == Camp)
                {
                    UpdateBuffItemUI((int)buffId_o, (int)buffCount_o);
                }
            }
        }
    }
}

