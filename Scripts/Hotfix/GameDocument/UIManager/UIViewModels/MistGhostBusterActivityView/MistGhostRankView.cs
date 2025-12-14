using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETModel.Proto;
using Excel;
using System.Collections.Generic;
using ETHotfix.GameManager.MistRule;

namespace ETHotfix
{
    [UIViewModel("MistGhostRankView", EnumUIType.Window)]
    public partial class MistGhostRankView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                Hide();
            });
        }

        public void SetData(EnumMistRuleKind enumMistRuleKind)
        {
            //RankScrollView_LoopListView.UpdateList<RankRewardData, MistGhostRankRewardItem>(this, GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.RewardConfigs);
            //IntegralScrollView_LoopListView.UpdateList<BossRankData, MistGhostRankItem>(this, GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GhostBusterRankDatas);
            List<IRankRewardData> rankRewardDatas = new List<IRankRewardData>();
            List<IRankData> rankDatas = new List<IRankData>();
            switch (enumMistRuleKind)
            {

                case EnumMistRuleKind.EmrkCommon:
                    TitleName.text = GameDocument.Instance.StrLib[610];
                    TitleName2_LocalizationText.text = GameDocument.Instance.StrLib[610];
                    head_score_LocalizationText.text = GameDocument.Instance.StrLib[1349];
                    foreach (var item in GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.GetBossRankReward())
                    {
                        if (item.Count == 3)
                        {
                            var rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][item[2]];
                            if (rewardConfig != null)
                            {
                                rankRewardDatas.Add(new RankRewardDataUI() { RankStart = item[0], RankEnd = item[1], RewardList = rewardConfig.showreward });
                            }
                        }
                    }
                    rankDatas = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BossRankDatas;
                    SelfHarm.gameObject.SetActive(true);
                    SelfScore_ContentSizeFitter.gameObject.SetActive(false);
                    long harm = 0;
                    var rank = -1;
                    if (GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SelfBossRankData!=null)
                    {
                        harm = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SelfBossRankData.Score;
                        rank = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SelfBossRankData.Rank;
                    }
                    Harm_Text.text = harm.ToKMString();
                    Rank_Text.text = rank != -1 ? rank.ToString() : GameDocument.Instance.StrLib[1068];

                    break;
                case EnumMistRuleKind.EmrkMaze:
                    break;
                case EnumMistRuleKind.EmrkGhostBuster:
                    SelfScore_ContentSizeFitter.gameObject.SetActive(true);
                    long score = 0;
                    var rank2 = -1;
                    if (GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords!=null)
                    {
                        rank2 = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords.RankIndex;
                        score = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.MyBestRecords.Score;
                    }
                    Rank_Text.text = rank2 != -1 ? rank2.ToString() : GameDocument.Instance.StrLib[1068];
                    Score_Text.text = score.ToString();
                    SelfHarm.gameObject.SetActive(false);
                    TitleName.text = GameDocument.Instance.StrLib[4229];
                    TitleName2_LocalizationText.text = GameDocument.Instance.StrLib[4229];
                    head_score_LocalizationText.text = GameDocument.Instance.StrLib[4226];
                    foreach (var item in GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.RewardConfigs)
                    {
                        var rewardConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.RewardConfig>()["rewardid"][item.rewardid];
                        if (rewardConfig != null)
                        {
                            rankRewardDatas.Add(new RankRewardDataUI() { RankStart = item.rank, RankEnd = item.rank, RewardList = rewardConfig.showreward });
                        }
                    }
                    foreach (var item in GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GhostBusterRankDatas)
                    {
                        rankDatas.Add(new RankDataUI() { Name = item.PlayerInfo.Name, PlayerIdx = item.PlayerInfo.Id, Rank = item.Rank, Score = item.Score, NewTitle = item.PlayerInfo.NewTitleId });
                    }
                    break;
                case EnumMistRuleKind.EmrkNewbee:
                    break;
                default:
                    break;
            }
            RankScrollView_LoopListView.UpdateList<IRankRewardData, MistGhostRankRewardItem>(this, rankRewardDatas);
            IntegralScrollView_LoopListView.UpdateList<IRankData, MistGhostRankItem>(this, rankDatas);
        }
    }

    public class RankRewardDataUI : IRankRewardData
    {
        public List<List<int>> RewardList { get; set; }
        public int RankStart { get; set; }
        public int RankEnd { get; set; }
    }
    public class RankDataUI : IRankData
    {
        public string PlayerIdx { get; set; }
        public int Rank { get; set; }
        public string Name { get; set; }
        public long Score { get; set; }
        public int NewTitle { get; set; }
    }
}
