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

namespace ETHotfix
{
    [UIViewModel("PatrolReadyView", EnumUIType.Window)]
    public partial class PatrolReadyView : UIViewModelBase
    {
        PatrolManager manager;
        string greenForamt = "#17AF1B";
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PatrolManager;
            ReadyFightControl.HideAction = OnHideIt;
            Btn_BattlePreparation_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>().SetData(BattleSubTypeEnum.BstePatrol);
        }

        public void OnHideIt()
        {
            Hide();
        }

        public void SetData(PatrolMapEnum patrolType, int FightMakeId, params string[] paramList)
        {
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterDifficulty>()["id"][Mathf.Max(1, GameDocument.Instance.MainLineManager.LastOperationt)];
            ReadyFightControl.SetData(BattleSubTypeEnum.BstePatrol, FightMakeId, paramList);
            greedValue.text = string.Format(GameDocument.Instance.StrLib[984], ("+" + manager.PatrolConfig.irritategreed).SetColorByForamt(greenForamt));
            List<List<int>> rewardList = null;
            if (patrolType == PatrolMapEnum.Boss)
            {
                rewardList = config.patrolfixedbossreward;
            }
            else if (patrolType == PatrolMapEnum.Bastard)
            {
                rewardList = config.patrolfixedbastardreward;
            }
            List<RewardView> rewards = new List<RewardView>();
            if (rewardList != null)
            {
                foreach (var it in rewardList)
                {
                    var rewardView = new RewardView(it);
                    rewards.Add(rewardView);
                }
                for (int i = 0; i < CommItem.Count; i++)
                {
                    CommItem[i].gameObject.SetActive(i < rewards.Count);
                    if (i < rewards.Count)
                    {
                        CommItem[i].SetRewardView(rewards[i]);
                    }
                }
            }
        }
    }
}