using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;
using System.Linq;
using Excel;

namespace ETHotfix
{
    /// <summary>
    /// 荣誉墙排行榜/竞技场排行榜
    /// </summary>
    [UIViewModel("UniversalRankView", EnumUIType.Window)]
    public partial class UniversalRankView : UIViewModelBase
    {
        private RankInstance m_dataContext;
        public RankInstance DataContext
        {
            get => m_dataContext;
            set
            {
                //if (m_dataContext == value) return;
                //注释目的：每次打开荣誉墙后，具体的排行榜都拉最新的数据

                m_dataContext = value;
                UpdateUI();
            }
        }

        protected override void OnAwake()
        {
            RewardBtn_Target_ButtonEx.onClick.Add(OnClickReward_Target);
            RewardBtn_Range_ButtonEx.onClick.Add(OnClickReward_Range);
            Btn_Close.onClick.Add(Hide);

            EventManager.Regist(HotfixEventId.OnUniversalToggleClicked, OnToggleSelect);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.OnUniversalToggleClicked, OnToggleSelect);
        }

        private void OnToggleSelect(object selectRank_Obj)
        {
            if (selectRank_Obj is RankInstance selectRank)
            {
                DataContext = selectRank;
            }
        }

        private void OnClickReward_Range()
        {
            GameDocument.Instance.UIManager.ShowUI<UniversalRankRangeReward>().SetData(DataContext);
        }

        private void OnClickReward_Target()
        {
            GameDocument.Instance.UIManager.ShowUI<UniversalRankTargetReward>().SetData(DataContext);
        }

        public static async void Invoke(EnumRankingType rankType, bool forceUpdate = false)
        {
            var rankIns = await GameDocument.Instance.HonorWallManager.GetRankInstanceByRankDataTypeAsync(rankType, forceUpdate);
            if (rankIns != null)
            {
                GameDocument.Instance.UIManager.ShowUI<UniversalRankView>().SetData(rankIns);
            }
        }
        public void SetData(RankInstance dataContext)
        {
            DataContext = dataContext;
        }

        private void UpdateUI()
        {
            TitleText_LocalizationText.text = DataContext.RankName;

            UpdateRewardBtnUI();
            UpdateToggleController();
            UpdateRankListView();
            UpdateMyRankInfo();
            UpdateRankScollHeadText();
        }

        private void UpdateRankScollHeadText()
        {
            var rankData = DataContext.RankDataType;
            var prefix = rankData.GetRankHeadText();

            h_rankType.text = prefix;
            h_Dan.gameObject.SetActiveEx(!DataContext.PresentForPet);
            h_newTitle.gameObject.SetActiveEx(!DataContext.PresentForPet);
            h_name.text = GameDocument.Instance.StrLib[DataContext.PresentForPet ? 3 : 2016];

            switch (rankData)
            {
                case EnumRankingType.ErtArenaScoreLocal:
                    h_Dan.text = GameDocument.Instance.StrLib[1966];
                    h_newTitle.text = GameDocument.Instance.StrLib[9000];
                    h_rankType.text = GameDocument.Instance.StrLib[1967];
                    break;
                case EnumRankingType.ErtArenaGainScore:
                    h_Dan.text = GameDocument.Instance.StrLib[1965];
                    h_newTitle.text = GameDocument.Instance.StrLib[1970];
                    break;
                case EnumRankingType.ErtSpire:
                    h_Dan.text = GameDocument.Instance.StrLib[1966];
                    h_newTitle.text = GameDocument.Instance.StrLib[9000];
                    break;
                default:
                    h_Dan.text = GameDocument.Instance.StrLib[1966];
                    h_newTitle.text = GameDocument.Instance.StrLib[9000];
                    break;
            }
        }

        private async void UpdateMyRankInfo()
        {
            rankValueDes_Self_LocalizationText.text = GameDocument.Instance.StrLib[DataContext.PresentForPet ? 4201 : 4200];

            var rankingInfo = await DataContext.GetRankingInfo();

            rankValue_Self_RankActivityPage_RankValue.SetRankValue(DataContext.RankDataType, rankingInfo.PlayerScore);
            rankIndex_Self.text = rankingInfo.PlayerRanking <= 0 ? GameDocument.Instance.StrLib[1068] : rankingInfo.PlayerRanking.ToString();

            if (DataContext.PresentForPet)
            {
                var petId = rankingInfo.PetBookId;
                var petConf = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petId];
                if (petConf != null)
                {
                    rankForPet_Self_AvatarController.SetData(null, petConf.petres);
                    rankForPet_Self_AvatarController.gameObject.SetActiveEx(true);
                }
                else
                {
                    rankForPet_Self_AvatarController.gameObject.SetActiveEx(false);
                }
            }
            else
            {
                rankForPet_Self_AvatarController.gameObject.SetActiveEx(false);
            }
        }

        private async void UpdateRewardBtnUI()
        {
            RewardBtn_Range_ButtonEx.gameObject.SetActiveEx(false);
            RewardBtn_Target_ButtonEx.gameObject.SetActiveEx(false);

            if (DataContext.RankKind == RankInstance.EnumRankKind.Stable)
                RewardRed_Target.SetPoint(RedTreeNodeName.HONORWALL_STABLEREWARD_LEAF, DataContext.RankCfgID.ToString());
            else if (DataContext.RankKind == RankInstance.EnumRankKind.Season)
                RewardRed_Target.SetPoint(RedTreeNodeName.HONORWALL_SEASONREWARD_LEAF, DataContext.RankCfgID.ToString());

            var rangeRewards = DataContext.GetRangeRewardInfo();
            if (rangeRewards.Count > 0)
                RewardBtn_Range_ButtonEx.gameObject.SetActiveEx(true);

            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfRankingEntrance) == false)
            {
                var targetRewards = await DataContext.GetTargetRewardInfo();
                if (gameObject == null) return;

                if (targetRewards.Count > 0)
                    RewardBtn_Target_ButtonEx.gameObject.SetActiveEx(true);
            }
        }

        private async void UpdateRankListView()
        {
            RankItem_1st.SetNullUI(1);
            RankItem_2nd.SetNullUI(2);
            RankItem_3rd.SetNullUI(3);

            var rankingInfo = await DataContext.GetRankingInfo();
            if (DataContext.PresentForPet)
            {
                List<PetRankingInfo> others = new List<PetRankingInfo>();
                for (int i = 0; i < rankingInfo.PetRankingInfo.Count; i++)
                {
                    var itemData = rankingInfo.PetRankingInfo[i];

                    if (i <= 2)
                    {
                        if (i == 0) RankItem_1st.SetData(itemData);
                        else if (i == 1) RankItem_2nd.SetData(itemData);
                        else if (i == 2) RankItem_3rd.SetData(itemData);
                    }
                    else
                        others.Add(itemData);
                }

                RankList_LoopListView.UpdateList<PetRankingInfo, UniversalRankView_RankItem>(this, others);
            }
            else
            {
                List<PlayerRankingInfo> others = new List<PlayerRankingInfo>();
                for (int i = 0; i < rankingInfo.RankingInfo.Count; i++)
                {
                    var itemData = rankingInfo.RankingInfo[i];

                    if (i <= 2)
                    {
                        if (i == 0) RankItem_1st.SetData(itemData);
                        else if (i == 1) RankItem_2nd.SetData(itemData);
                        else if (i == 2) RankItem_3rd.SetData(itemData);
                    }
                    else
                        others.Add(itemData);
                }

                RankList_LoopListView.UpdateList<PlayerRankingInfo, UniversalRankView_RankItem>(this, others);
            }
        }

        private void UpdateToggleController()
        {
            ToggleGroup_ToggleGroup.gameObject.SetActiveEx(false);

            if (DataContext.RankKind == RankInstance.EnumRankKind.Season)
            {
                var groupType = (EnumSeasonType)DataContext.Config.seasongroup;
                var group = GameDocument.Instance.HonorWallManager.GetRankGroupData(groupType);
                if (group != null && group.RankInstanceList.Count > 1)
                {
                    ToggleGroup_ToggleGroup.gameObject.SetActiveEx(true);
                    ToggleGroup_UIControlPool.UpdateList<RankInstance, UniversalRankView_RankToggle>(group.RankInstanceList);
                    UpdateSelectRank();
                }
            }

            var scrollRect = RankScroll.transform as RectTransform;
            scrollRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,
                ToggleGroup_ToggleGroup.gameObject.activeSelf ? 200 : 240);
        }

        private void UpdateSelectRank()
        {
            EventManager.Dispatch(HotfixEventId.OnUniversalSelectRankInstanceChanged, DataContext);
        }
    }
}
