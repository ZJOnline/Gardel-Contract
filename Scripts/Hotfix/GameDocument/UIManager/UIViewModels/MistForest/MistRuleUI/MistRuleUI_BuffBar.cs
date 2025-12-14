using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using BattlePlayerInfo = GameClass.BattlePlayerInfo;
using GPCommon;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_BuffBar : UIControllerBase,IMistRuleUI
    {
        [UIFieldInit("BuffItem")]
        public GameObject BuffItemTemplate;

        private List<MistRuleUI_BuffBarItem> m_buffItemList = new List<MistRuleUI_BuffBarItem>();

        protected override void OnShow()
        {
            BuffItemTemplate.SetActive(false);


            EventManager.Regist(EventId.OnMistLocalPlayerBuffChanged, UpdateBuff);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistLocalPlayerBuffChanged, UpdateBuff);
        }

        public void UpdateBuff(object localPlayer_obj)
        {
            foreach (var buffItemUI in m_buffItemList)
                buffItemUI.SetData(0);

            if (localPlayer_obj is PlayerUnit localPlayer)
            {
                int i = 0;
                foreach (var buffData in localPlayer.BuffSlot.GetAllBuff())
                {
                    if (i >= m_buffItemList.Count)
                    {
                        var go = GameObject.Instantiate(BuffItemTemplate, BuffItemTemplate.transform.parent);
                        var item = AddMissingController<MistRuleUI_BuffBarItem>(go);
                        m_buffItemList.Add(item);
                    }

                    if (!buffData.ShowInBuffBar) continue;

                    m_buffItemList[i].SetData(buffData.BuffId);
                    i++;
                }
            }
        }

        public void Refresh()
        {
            var env = GameDocument.Instance.MistBattleManager.MistEnv;
            if (env != null && env.LocalPlayer != null)
                UpdateBuff(env.LocalPlayer);
        }
    }
}
