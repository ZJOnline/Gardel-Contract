using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using static ETHotfix.GameManager.RankActivity;
using ETHotfix.GameManager;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("BossBattleRankView", EnumUIType.Window)]
    public partial class BossBattleRankView : UIViewModelBase
    {
        private RankActivity rankActivity;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            Toggle_Reward_Toggle.onValueChanged.Add((isOn) =>
            {
                if (rankActivity != null)
                {
                   var rewardDatas= rankActivity.RankRewardList.OrderBy(s => s.RankStart).ToList(); ;
                    RewardList_LoopListView.UpdateList<RankRewardData, BossBattleRankRewardItem>(this, rewardDatas);
                }
                else
                {
                    RewardList_LoopListView.UpdateList<RankRewardData, BossBattleRankRewardItem>(this, new List<RankRewardData>());
                }
            });
        }
        protected override async void OnShow()
        {
            rankActivity = GameDocument.Instance.ActivityManager.GetRankActivityInstance(Proto.EnumRankingType.ErtActivityBossDamage);
            if (rankActivity != null)
            {
                var rankData = await rankActivity.GetRankDataList();
                SelfRankValue_Text.text = rankActivity.MyRankIndex == -1 ? GameDocument.Instance.StrLib[1068] : rankActivity.MyRankIndex.ToString();
                SelfScoreValue_Text.text = rankActivity.MyRankValue.ToKMString();
                SelfRankValue_Text.gameObject.transform.parent.gameObject.SetActive(true);
                SelfScoreValue_Text.gameObject.transform.parent.gameObject.SetActive(true);
                RankList_LoopListView.UpdateList<RankPlayerData, BossBattleRankItem>(this, rankData);
            }
            else
            {
                SelfRankValue_Text.gameObject.transform.parent.gameObject.SetActive(false);
                SelfScoreValue_Text.gameObject.transform.parent.gameObject.SetActive(false);
                RankList_LoopListView.UpdateList<RankPlayerData, BossBattleRankItem>(this, new List<RankPlayerData>());
            }
            Toggle_Rank_Toggle.isOn = true;
        }
    }


}
