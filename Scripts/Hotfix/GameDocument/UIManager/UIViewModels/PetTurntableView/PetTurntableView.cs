using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("PetTurntableView", EnumUIType.Window)]
    public partial class PetTurntableView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Mask.Alpha = 0.7f;
            Btn_Close.onClick.Add(() => { Hide(); });

            Btn_One_ButtonEx.onClick.Add(() =>
            {
                if (ResUtil.EnoughRes((int)RewardTypeEnum.RteItem, GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[1], GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[2]))//物品不足
                {
                    GameDocument.Instance.PetTurntableManager.Drawdemondescends();
                }
                else
                {
                    OnClickBar();
                }

                // GameDocument.Instance.UIManager.ShowUI<PetTurntablePreview>().SetData(GameDocument.Instance.ActivityManager.PetTurntableActivity.DemonDescentsRandom);
            });
            Btn_Ten_ButtonEx.onClick.Add(() =>
            {
                if (ResUtil.EnoughRes((int)RewardTypeEnum.RteItem, GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[1], GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[2] * 10))//物品不足
                    GameDocument.Instance.PetTurntableManager.Drawdemondescends(true);
                else
                {
                    OnClickBar();
                }
            });

            RankToggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    RankUpdate();
            });

            IntegralToggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                    IntegralUpdate();
            });

            RewardBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetTurntablePreview>().SetData(GameDocument.Instance.ActivityManager.PetTurntableActivity.DemonDescentsRandom);

            });

        }

        protected override void OnShow()
        {
            TipsText.text = string.Format(GameDocument.Instance.StrLib[492], GameDocument.Instance.PetTurntableManager.Paramconfig.rankingneedminscore);
            RankToggle.isOn = true;
            RankUpdate();
            GameDocument.Instance.PetTurntableManager.OnRecordMessageUpdated += PetTurntableManager_OnRecordMessageUpdated;
            GameDocument.Instance.PetTurntableManager.MissionUpdate += OnMissionUpdate;


            var reward = GameDocument.Instance.ActivityManager.PetTurntableActivity.DemonDescentsRandom.Where(s => s.RewardLv > 0).OrderBy(s => s.RewardLv).Take(3).ToList();

            var list = new List<RewardView>();
            foreach (var item in reward)
            {
                list.Add(item.rewardView);
            }
            RewardShower_ActivityView_RewardShowList.SetReward(list);

            Time_RemainTimeCounter.StartCount(GameDocument.Instance.ActivityManager.PetTurntableActivity.GetStateRelativeTimeSpan());

            OnMissionUpdate();


            OneconsumeBar_ConsumeBar.Show();
            OneconsumeBar_ConsumeBar.SetCfgInfo(GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem);
            TenconsumeBar_ConsumeBar.Show();
            TenconsumeBar_ConsumeBar.SetItemInfo(GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[1], GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[2] * 10);

            CurrencyBar.Show();
            CurrencyBar.SetType((MoneyType)GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[0], OnClickBar, GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem[1]);

            PetTurntableManager_OnRecordMessageUpdated();

            if (GameDocument.Instance.ActivityManager.PetTurntableActivity.GrandPrize != null && GameDocument.Instance.ActivityManager.PetTurntableActivity.GrandPrize.Type == RewardTypeEnum.RtePetFragment)
            {
                var config = GameDocument.Instance.PetViewManager.PetDebrisFindById(GameDocument.Instance.ActivityManager.PetTurntableActivity.GrandPrize.Id);
                if (config != null)
                {
                    petIcon_RawImage.ShowUIModel(config.petid);

                    var petConfig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(config.petid);
                    if (petConfig != null)
                    {
                        Name_Text.text = GameDocument.Instance.StrLib[petConfig.petname];
                    }

                }
            }

        }

        private void OnClickBar()
        {

            GameDocument.Instance.UIManager.ShowUI<GetWayView>().SetData(new RewardView(GameDocument.Instance.PetTurntableManager.Paramconfig.drawuseitem), GameDocument.Instance.PetTurntableManager.DailyMissionInfos);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetTurntableManager.OnRecordMessageUpdated -= PetTurntableManager_OnRecordMessageUpdated;
            GameDocument.Instance.PetTurntableManager.MissionUpdate -= OnMissionUpdate;
            //GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.PETTURNTABLEONE_LEAF);
            //GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.PETTURNTABLETEN_LEAF);
            GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.PETTURNTABLENEW_LEAF);
        }

        private void OnMissionUpdate()
        {
            IntegralValue_LocalizationText.text = GameDocument.Instance.ActivityManager.PetTurntableActivity.MyRankValue.ToString();
        }

        private void PetTurntableManager_OnRecordMessageUpdated()
        {
            var records = GameDocument.Instance.PetTurntableManager.GetBingoRecord();
            RecordScrollView_LoopListView.UpdateList<PetTurntableRecord, PetTurntableViewRecord>(this, records);
        }

        private void RankUpdate()
        {
            MyRankValue.text = GameDocument.Instance.ActivityManager.PetTurntableActivity.MyRankIndex == -1 ? GameDocument.Instance.StrLib[1068] : GameDocument.Instance.ActivityManager.PetTurntableActivity.MyRankIndex.ToString();
            RankScrollView_LoopListView.UpdateList<RankRewardData, PetTurntableViewRankItem>(this, GameDocument.Instance.ActivityManager.PetTurntableActivity.RankRewardDatas);
        }

        private async void IntegralUpdate()
        {
            List<RankActivity.RankPlayerData> rankList = await GameDocument.Instance.ActivityManager.PetTurntableActivity.GetRankDataList();
            IntegralScrollView_LoopListView.UpdateList<RankActivity.RankPlayerData, PetTurntableViewIntegralItem>(this, rankList);

        }
    }
}
