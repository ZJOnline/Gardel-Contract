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
    [UIViewModel("CrazyDuelOtherChallengeView", EnumUIType.Window)]
    public partial class CrazyDuelOtherChallengeView : UIViewModelBase
    {
        private SC_QueryCrazyDuelPlayerDetail sC_QueryCrazy;
        protected override void OnAwake()
        {
            Btn_giveup_ButtonEx.gameObject.SetActive(false);    //刷新屏蔽了(不能放弃挑战)
            //Btn_giveup_ButtonEx.onClick.Add( async () =>
            //{
            //    if (sC_QueryCrazy!=null)
            //    {
            //        var ret = await GameDocument.Instance.CrazyDuelManager.RefreshOneTeam(sC_QueryCrazy.PlayerIdx);
            //        GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = null;
            //        Hide();

            //    }
            //});
            BackBtn.onClick.Add(() =>
            {
                GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = null;
                Hide();
            });
        }
        protected override async void OnShow()
        {
           
        }

        public void SetData(SC_QueryCrazyDuelPlayerDetail sC_QueryCrazyDuelPlayerDetail)
        {
            sC_QueryCrazy = sC_QueryCrazyDuelPlayerDetail;
            Name_Text.text = sC_QueryCrazy.PlayerName;
            Integral.text = sC_QueryCrazy.Score.ToString();
            AvatarController.SetData(sC_QueryCrazy.AvatarBorderId, sC_QueryCrazy.Header, 0);
            BattlePower_Text.text = sC_QueryCrazy.Ability.ToKMString();
            BattleCount.text = sC_QueryCrazy.DuelCount.ToString();
            Rate.text = $"{(int)(sC_QueryCrazy.SuccessRate * 100)}%";
            var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(sC_QueryCrazy.HonorLv);
            if (cfg != null)
            {
                honorIcon.SetSprite(cfg.icon);
            }
            List<IBasePet> petDisplays = new List<IBasePet>();

            foreach (var item in sC_QueryCrazy.ShowPet)
            {
                petDisplays.Add(new PetDisplay(item.PetId, item.PetLv, item.Rarity));
            }
            Grid_UIControlPool.UpdateList<IBasePet, CommPetItem>(petDisplays);
            //var indexItem = sC_QueryCrazy.Teams.FirstOrDefault(s => s.CanDuel == true);
            //var curFloor = indexItem != null ? indexItem.Floor : 10000;

            List<CrazyDuelChallengInfo> infos = new List<CrazyDuelChallengInfo>();
            foreach (var item in sC_QueryCrazy.Teams)
            {
                //infos.Add(new CrazyDuelChallengInfo() { bufflist = item.TeamBuff.ToList(), Ability = item.Ability, BattleFloor = curFloor, Floor = item.Floor });
                infos.Add(new CrazyDuelChallengInfo() { bufflist = item.Buff.ToList().FindAll(s => s != 0), Ability = sC_QueryCrazy.Ability, BattleFloor = sC_QueryCrazy.CurBattleFloor, Floor = item.Floor });
            }
            infos= infos.OrderBy(s => s.Floor).ToList();
            LoopListScrollView_LoopListView.UpdateList<CrazyDuelChallengInfo, CrazyDuelOtherChallengeViewTeamItem>(this, infos,(item)=> 
            {
                item.clickAction = ClickBattle;
            });
            TextChoose.text = $"【{GameDocument.Instance.StrLib[4525]}】";
            TextChoose.gameObject.SetActive(GameDocument.Instance.CrazyDuelManager.IsChoosePlayer(sC_QueryCrazy.PlayerIdx));
        }

        private void ClickBattle(CrazyDuelOtherChallengeViewTeamItem item)
        {
            if(sC_QueryCrazy != null)
            {
                if(GameDocument.Instance.CrazyDuelManager.IsChoosePlayer(sC_QueryCrazy.PlayerIdx))
                {
                    GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = sC_QueryCrazy;
                    GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteCrazyDuel, false, sC_QueryCrazy.PlayerIdx, item.crazyDuel.Floor.ToString());
                }
                else if(GameDocument.Instance.CrazyDuelManager.ChoosePlayerCount >= 5)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[4529]/*"当前已选择5名玩家挑战，无法选择其他玩家，请下周重新选择。"*/);
                }
                else
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[4526]/*"是否选择挑战该玩家，选择后不可更换挑战(已选择:{0}/5)"*/, GameDocument.Instance.CrazyDuelManager.ChoosePlayerCount),
                        MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (state) =>
                        {
                            if(state == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = sC_QueryCrazy;
                                GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteCrazyDuel, false, sC_QueryCrazy.PlayerIdx, item.crazyDuel.Floor.ToString());
                            }
                        });
                }
            }
            //GameDocument.Instance.CrazyDuelManager.sC_QueryCrazyDuelPlayer = sC_QueryCrazy;
            //if (sC_QueryCrazy != null)
            //    GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteCrazyDuel, false, sC_QueryCrazy.PlayerIdx, item.crazyDuel.Floor.ToString());
        }

        protected override void OnHide()
        {
          
        }
    }

    public class CrazyDuelChallengInfo
    {
        public List<int> bufflist;
        public long Ability;
        public int Floor;
        public int BattleFloor;
    }
}
