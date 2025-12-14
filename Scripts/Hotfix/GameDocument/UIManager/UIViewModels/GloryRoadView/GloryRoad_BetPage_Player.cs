using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using Excel;

namespace ETHotfix
{
    public class GloryRoad_BetPage_Player : UIControllerBase
    {
        [UIFieldInit("BetrateTxt")]
        public Text BetrateTxt;
        [UIFieldInit("AvatarController")]
        public AvatarController avatarC;
        [UIFieldInit("RoleNewTitleItem")]
        public RoleNewTitleItem TitleController;
        [UIFieldInit("NameTxt")]
        public Text NameTxt;
        [UIFieldInit("betThisBtn")]
        public Button betThisBtn;
        [UIFieldInit("consumeBar")]
        public ConsumeBar consumeBar;
        [UIFieldInit("Support")]
        public GameObject Support;
        [UIFieldInit("lookTeam")]
        public Button lookTeamBtn;
        [UIFieldInit("hasData")]
        public GameObject hasDataNode;
        [UIFieldInit("noData")]
        public GameObject noDataNode;
        [UIFieldInit("recordBtn")]
        public ButtonEx recordBtn_ButtonEx;

        public GloryBettingManul.BettingOption DataContext { get; private set; }

        protected override void OnAwake()
        {
            betThisBtn.onClick.Add(OnClickBetting);
            avatarC.OnClick += AvatarC_OnClick;
            lookTeamBtn.onClick.Add(OnClickLookTeam);
            recordBtn_ButtonEx.onClick.Add(OnClickRecord);
            lookTeamBtn.gameObject.SetActive(!RecordDifferencesSetting.EnableRecord);
            recordBtn_ButtonEx.gameObject.SetActive(RecordDifferencesSetting.EnableRecord);
        }

        private void OnClickRecord()//打开录像列表
        {
            GameDocument.Instance.UIManager.ShowUI<GloryRoadBattleRecordsView>().SetData(DataContext.PlayerId);
        }

        private int GetSubNodeId()
        {
            var manager = GameDocument.Instance.GloryRoadManager;
            var matchId = manager.BettingManul.CurrentBetting.MatchNodeId;
            if (manager.TreeDic.ContainsKey(matchId))
            {
                var leftNode = manager.TreeDic[matchId].LeftTree;
                if (DataContext.PlayerId == manager.GetNodePlayerInfoByNodeId(leftNode.Data).PlayerIdx)
                {
                    return leftNode.Data;
                }
                else
                {
                    var rightNode = manager.TreeDic[matchId].RightTree;
                    if (DataContext.PlayerId == manager.GetNodePlayerInfoByNodeId(rightNode.Data).PlayerIdx)
                    {
                        return rightNode.Data;
                    }
                }
            }

            return default;
        }

        private void OnClickLookTeam()
        {
            var manager = GameDocument.Instance.GloryRoadManager;

            var subNodeId = GetSubNodeId();
            if (subNodeId == 0) return;


            if (manager.NodeMessageDic.ContainsKey(subNodeId))
            {
                string title = null;
                var nodeMessage = manager.NodeMessageDic[subNodeId];
                if (nodeMessage.Win == 0)
                { //最新阵容
                    title = GameDocument.Instance.StrLib[9235];
                }
                else
                { //历史阵容
                    title = GameDocument.Instance.StrLib[9234];
                }
                manager.ReqClaimGloryRoadNodeTeamRecord(subNodeId, (s) => GameDocument.Instance.UIManager.ShowUI<MainLinePassTeam>().SetData(s, title)); ;
            }
        }

        private void AvatarC_OnClick()
        {
            if (GameDocument.Instance.PlayerManager.PlayerId == DataContext.PlayerId)
            {
                var view = GameDocument.Instance.UIManager.ShowUI<RoleInfo>();
            }
            else
            {
                GameDocument.Instance.PlayerManager.QueryPlayerInfo(DataContext.PlayerId, (baseInfo) =>
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                    view.SetInfo(baseInfo);
                });
            }
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.OnGloryRoadOddChanged, OnOddChanged);
            EventManager.Regist(HotfixEventId.OnGloryRoadSupportPlayerChanged, OnSupportPlayerChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnGloryRoadOddChanged, OnOddChanged);
            EventManager.UnRegist(HotfixEventId.OnGloryRoadSupportPlayerChanged, OnSupportPlayerChanged);
        }

        private void OnSupportPlayerChanged()
        {
            UpdateBetBtnState();
        }

        private void OnOddChanged()
        {
            UpdateOddUI(DataContext);
        }

        private void OnClickBetting()
        {
            if (conf != null)
            {
                if (ResUtil.TryUseResNotShowTip(conf.gloryroadquizconsume))
                {
                    if (GameDocument.Instance.GloryRoadManager.NodePlayerDic.ContainsKey(DataContext.PlayerId))
                    {
                        var nodePlayer = GameDocument.Instance.GloryRoadManager.NodePlayerDic[DataContext.PlayerId];
                        GameDocument.Instance.UIManager.ShowUI<GloryRoadBetMessageBox>().SetInfo(nodePlayer, conf.gloryroadquizconsume, () =>
                        {
                            GameDocument.Instance.GloryRoadManager.BettingManul.CurrentBetting.BeginBet(DataContext);
                        });
                    }

                }
            }
        }
        PlayerLevelConfig conf;
        public void SetData(GloryBettingManul.BettingOption bettingOption)
        {
            DataContext = bettingOption;

            if (DataContext == null)
            {
                hasDataNode.SetActiveEx(false);
                noDataNode.SetActiveEx(true);
            }
            else
            {
                hasDataNode.SetActiveEx(true);
                noDataNode.SetActiveEx(false);

                UpdateOddUI(bettingOption);
                UpdatePlayerUI(bettingOption);
                UpdateBetBtnState();

                conf = GameDocument.Instance.ExcelLoader.GetExcelData<PlayerLevelConfig>()["level"][GameDocument.Instance.PlayerManager.PlayerLv];
                consumeBar.SetRewardView(new RewardView(conf.gloryroadquizconsume), true, true);
            }
        }

        private void UpdateBetBtnState()
        {
            if (DataContext == null)
                return;
            var currentBetting = GameDocument.Instance.GloryRoadManager.BettingManul.CurrentBetting;
            if (currentBetting == null) return;

            betThisBtn.interactable = currentBetting.EnableBet;

            if (currentBetting.SelectOption != null)
            {
                betThisBtn.gameObject.SetActiveEx(false);
                consumeBar.gameObject.SetActiveEx(false);

                Support.SetActiveEx(DataContext.PlayerId == currentBetting.SelectOption.PlayerId);
            }
            else
            {
                betThisBtn.gameObject.SetActiveEx(true);
                consumeBar.gameObject.SetActiveEx(true);
                Support.SetActiveEx(false);
            }
        }

        private void UpdatePlayerUI(GloryBettingManul.BettingOption bettingOption)
        {
            if (bettingOption == null)
                return;
            var playerInfo = GameDocument.Instance.GloryRoadManager.GetPlayerInfoByPlayerId(bettingOption.PlayerId);
            if (playerInfo != null)
            {
                avatarC.SetData(playerInfo.AvatarBorder, playerInfo.Avatar, playerInfo.AvatarBorderRank);
                TitleController.SetTitleId(playerInfo.NewTitleId);
                NameTxt.text = playerInfo.Name;
                if (RecordDifferencesSetting.EnableRecord)
                {
                    var records = GameDocument.Instance.GloryRoadManager.GetGloryBattleRecords(bettingOption.PlayerId);
                    recordBtn_ButtonEx.gameObject.SetActive(records.Count > 0);
                }
            }
        }

        private void UpdateOddUI(GloryBettingManul.BettingOption bettingOption)
        {
            if (bettingOption == null)
                return;
            var odds = (int)(bettingOption.Odds * 1000);
            BetrateTxt.text = string.Format(GameDocument.Instance.StrLib[9262], odds.KiloPerToFloatFormatString());
        }
    }
}
