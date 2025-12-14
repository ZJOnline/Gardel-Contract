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
    [UIViewModel("CrazyDuelOtherTeamListView", EnumUIType.Window)]
    public partial class CrazyDuelOtherTeamListView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            BattleButton_ButtonEx.onClick.Add(() =>
            {
                if (crazyDuelTeam != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteCrazyDuel, TeamTypeEnum.TteCrazyDuel, () =>
                    {
                        GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteCrazyDuel, false, PlayerIdx, crazyDuelTeam.Floor.ToString());
                    });
                }
            });
        }

        protected override void OnShow()
        {

        }
        private string PlayerIdx;
        private CrazyDuelTeam crazyDuelTeam;
        public void SetData(string idx, List<CrazyDuelTeam> crazyDuelTeams)
        {
            PlayerIdx = idx;
            crazyDuelTeams = crazyDuelTeams.OrderBy(s => s.Floor).ToList();
             //var indexItem = crazyDuelTeams.FirstOrDefault(s => s.CanDuel == true);
            CrazyDuelTeam indexItem = null;
            for (int i = 0; i < LT01.Count; i++)
            {
                if (i < crazyDuelTeams.Count)
                {
                    LT01[i].SetData(crazyDuelTeams[i], indexItem != null ? indexItem.Floor : 1, BattleClick);
                }
                else
                {
                    LT01[i].SetData(null, indexItem != null ? indexItem.Floor : 1, BattleClick);
                }
            }
        }

        private CrazyDuelOtherTeamDetailItem preItem;
        private void BattleClick(CrazyDuelOtherTeamDetailItem crazyDuelTeamItem)
        {
           // BattleButton_ButtonEx.interactable = crazyDuelTeamItem.curData != null && crazyDuelTeamItem.curData.CanDuel;
            if (crazyDuelTeamItem.curData != null)
            {
                this.crazyDuelTeam = crazyDuelTeamItem.curData;
                BattlePower_Text.text = crazyDuelTeamItem.curData.Ability.ToKMString();
                //Num.text = crazyDuelTeamItem.curData.DuelCount.ToString();
                //WinRate.text = $"{(int)(crazyDuelTeamItem.curData.SuccessRate * 100)}%";
                //List<IPetDisplay> pets = new List<IPetDisplay>();
                //for (int i = 0; i < crazyDuelTeamItem.curData.CfgId.count; i++)
                //{
                //    pets.Add(new PetDisplay(crazyDuelTeamItem.curData.CfgId[i], crazyDuelTeam.PetLevel[i],crazyDuelTeamItem.curData.Rarity[i]));
                //}
                //PetNodeGrid_UIControlPool.UpdateList<IPetDisplay, CommPetItem>(pets);
                //BuffGrid_UIControlPool.UpdateList<int, CrazyDuelBuffItem>(crazyDuelTeamItem.curData.TeamBuff);

                //TeamType.gameObject.SetActive(crazyDuelTeam.TeamType != 0);
                //var tip = (crazyDuelTeam.TeamType == 1 ? 83023 : (crazyDuelTeam.TeamType == 2 ? 83022 : 0));
                //TeamTypeText_LocalizationText.text = GameDocument.Instance.StrLib[tip];

                if (preItem != null)
                {
                    preItem.isSelect(false);
                }
                preItem = crazyDuelTeamItem;
                if (preItem != null)
                {
                    preItem.isSelect(true);
                }
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3003]);
            }
        }

    }
}
