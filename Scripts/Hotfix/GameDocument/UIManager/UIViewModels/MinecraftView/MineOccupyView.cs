using ETHotfix.PetUtils;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("MineOccupyView", EnumUIType.Window)]
    public partial class MineOccupyView : UIViewModelBase
    {
        public Mine DataContext { get; private set; }
        private TeamNumEnum CurrentSelectTeamIdx;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(OnClickClose);
            Challenge_ButtonEx.onClick.Add(OnChallengeButtonClick);
            Btn_BattlePreparation_ButtonEx.onClick.Add(OnClickPrepare);
            TeamSelect.OnClickItem += TeamSelect_OnClickItem;
        }

        protected override void OnShow()
        {
            UpdateSkillIconUI(GameDocument.Instance.PrepareWarManager);
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
        }

        private void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            UpdateSkillIconUI(GameDocument.Instance.PrepareWarManager);
            UpdateTeamConfigRegion();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;
        }

        private void UpdateSkillIconUI(PrepareWarManager prepareManager)
        {
            var teamInfo = prepareManager.MiningAreaTeamInfos[prepareManager.UsedMineTeamIndex];
            SkillBtnGroup.SetData(TeamTypeEnum.TteMine, BattleSubTypeEnum.BsteMineFight);
        }

        private void OnClickSkillItem(PrepareWarSkillItem obj)
        {
            if (obj.SkillId == 0)
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(Proto.BattleSubTypeEnum.BsteMineFight, Proto.TeamTypeEnum.TteMine);
            }
        }

        private void OnClickPrepare()
        {
            GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(Proto.BattleSubTypeEnum.BsteMineFight, Proto.TeamTypeEnum.TteMine);
        }

        private void TeamSelect_OnClickItem(DropBtnItem sender)
        {
            var currentTeam = GameDocument.Instance.MinecraftManager.GetIdleTeams()[sender.Index];
            CurrentSelectTeamIdx = currentTeam.TeamNum;
            GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex = currentTeam.TeamIdx;
            UpdateSkillIconUI(GameDocument.Instance.PrepareWarManager);
        }

        private async void OnChallengeButtonClick()
        {
            var manager = GameDocument.Instance.MinecraftManager;
            var outReward = DataContext.RewardOptions[0];

            var state = manager.CheckRewardIsLimited(outReward);
            if (state != 0)
            {
                string content = GameDocument.Instance.StrLib[state == 2 ? 3614 : 3989];
                if (!GameDocument.Instance.PlayerManager.VipLimited)
                {
                    content += $"\n{GameDocument.Instance.StrLib[3615]}";
                }
                MessageBox.Invoke(GameDocument.Instance.StrLib[333],
                    content,
                    MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                    async (flag) =>
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        await manager.OccupyMine(DataContext, CurrentSelectTeamIdx);
                        Hide();
                    }
                });
            }
            else
            {
                await manager.OccupyMine(DataContext, CurrentSelectTeamIdx);
                Hide();
            }

        }

        public void SetupData(Mine mineObj)
        {
            DataContext = mineObj;
            MineObject.SetData(mineObj);
            MineBorder.SetSprite(MineObject.GetMineQualityBorder(mineObj.Quality));

            if (!mineObj.IsSelfOwned)
            {
                Challenge_ButtonEx.gameObject.SetActive(true);
                if (DataContext.State == EnumMineState.EmsInitial)
                {
                    ChallengeText.text = GameDocument.Instance.StrLib[2321];
                }
                else if (DataContext.State == EnumMineState.EmsProducting)
                {
                    ChallengeText.text = GameDocument.Instance.StrLib[2106];
                }
            }
            else
            {
                Challenge_ButtonEx.gameObject.SetActive(false);
            }
            //标题显示矿脉等级和ID
            TitleText_LocalizationText.text = MineObject.GetMineName(mineObj);

            UpdateEnemyPet();
            UpdateMineReward();
            UpdateTeamConfigRegion();
        }

        private void UpdateTeamConfigRegion()
        {
            if (DataContext.IsSelfOwned)
            {
                Btn_BattlePreparation_ButtonEx.interactable = false;
                SkillBtnGroup.Interactable = false;
                List<string> options = new List<string>();
                var teams = GameDocument.Instance.MinecraftManager.GetAllMineTeams();

                foreach (var team in teams)
                {
                    if (team.MineId == DataContext.ID)
                    {
                        options.Add(team.TeamName);

                        GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex = team.TeamIdx;
                        UpdateSkillIconUI(GameDocument.Instance.PrepareWarManager);
                    }
                }

                TeamSelect.InitStr(options, 0, false, UIControllerBase.AssetList.DropBtnItemReady, false);
            }
            else
            {
                Btn_BattlePreparation_ButtonEx.interactable = true;
                SkillBtnGroup.Interactable = true;
                List<string> options = new List<string>();
                var idleTeams = GameDocument.Instance.MinecraftManager.GetIdleTeams();

                if (idleTeams.Count == 0) return;

                //默认第一个为选中队伍
                CurrentSelectTeamIdx = idleTeams[0].TeamNum;
                GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex = idleTeams[0].TeamIdx;
                UpdateSkillIconUI(GameDocument.Instance.PrepareWarManager);

                foreach (var team in idleTeams)
                {
                    options.Add(team.TeamName);
                }

                TeamSelect.InitStr(options, 0, false, UIControllerBase.AssetList.DropBtnItemReady, false);
            }

        }

        private void UpdateMineReward()
        {
            if (!DataContext.IsSelfOwned && DataContext.State == EnumMineState.EmsInitial)
            {
                ProductionTxt.text = GameDocument.Instance.StrLib[2105];
            }
            else
            {
                ProductionTxt.text = GameDocument.Instance.StrLib[2105];
            }

            List<MineOccupyView_RewardItem.DataContext> list = new List<MineOccupyView_RewardItem.DataContext>();
            foreach (var reward in DataContext.RewardOptions)
            {
                list.Add(new MineOccupyView_RewardItem.DataContext { mineQuality = DataContext.Quality, reward = reward });
            }
            RewardScroll_LoopListView.UpdateList<MineOccupyView_RewardItem.DataContext, MineOccupyView_RewardItem>(this, list);
        }

        private async void UpdateEnemyPet()
        {
            EnemyScroll_ScrollRect.gameObject.SetActive(false);
            MineTimeTxt_Text.gameObject.SetActive(false);
            if (!DataContext.IsSelfOwned && DataContext.State == EnumMineState.EmsProducting)
            {
                EmeyTitleTxt.text = GameDocument.Instance.StrLib[2297];
                var petList = await DataContext.GetStandPetList();
                long ability = 0;
                foreach (var pet in petList) ability += pet.Ability.ToRealAbilityNumber();
                ability = (int)(ability);
                PowerValue_Text.text = ability.ToString();
                EnemyScroll_LoopListView.UpdateList<PetItemData, ReadyFightViewPetItem>(this, petList);
                EnemyScroll_ScrollRect.gameObject.SetActive(true);
            }
            else if (!DataContext.IsSelfOwned && DataContext.State == EnumMineState.EmsInitial)
            {
                EmeyTitleTxt.text = GameDocument.Instance.StrLib[2295];
                MineTimeTxt_Text.gameObject.SetActive(true);
                var ts = new TimeSpan(0, 0, (int)DataContext.ExploitTotalTime);

                MineTimeTxt_Text.text = string.Format(GameDocument.Instance.StrLib[2598], ts.TotalSeconds);
            }
            else if (DataContext.IsSelfOwned)
            {
                EmeyTitleTxt.text = GameDocument.Instance.StrLib[2298];
                var petList = await DataContext.GetStandPetList();
                long ability = 0;
                foreach (var pet in petList) ability += pet.Ability;
                ability = (int)(ability.ToRealAbilityNumber());
                PowerValue_Text.text = ability.ToString();
                EnemyScroll_LoopListView.UpdateList<PetItemData, ReadyFightViewPetItem>(this, petList);
                EnemyScroll_ScrollRect.gameObject.SetActive(true);
            }
        }

        private void OnClickClose()
        {
            Hide();
        }
    }
}
