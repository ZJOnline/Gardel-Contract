using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ShuraArenaDifficultyView", EnumUIType.Window)]
    public partial class ShuraArenaDifficultyView : UIViewModelBase
    {
        ShuraArenaManager manager => GameDocument.Instance.ShuraArenaManager;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Button_Easy_ButtonEx.onClick.Add(OnClick_Easy);
            Button_Normal_ButtonEx.onClick.Add(OnClick_Normal);
            Button_Difficulty_ButtonEx.onClick.Add(OnClick_Difficulty);
        }

        protected override void OnShow()
        {
        }

        private void OnClick_Easy()
        {
            OnChallenge("1");
        }

        private void OnClick_Normal()
        {
            OnChallenge("2");
        }

        private void OnClick_Difficulty()
        {
            OnChallenge("3");
        }

        private void OnChallenge(string diff)
        {
            //if (manager.BossTimes == 0)
            //{
            //    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1871023]);
            //    return;
            //}
            if (GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneMagic] == null || GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneMagic].PetMap.FirstOrDefault(s => s != null && s.PetIdx != null) == null)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9311], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        //是否使用主线编队
                        var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                        view.SetEnterType(BattleSubTypeEnum.BsteMagicthron, TeamTypeEnum.TteMagicThron);
                        view.UseMainLineBestTeam();
                    }
                });
            }
            else
            {
                var view = GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>();
                view.SetData(BattleSubTypeEnum.BsteMagicthron, manager.PanelData.FightMakeId, manager.PanelData.PlayerArea.ToString(), diff);
                view.SetProvokeShown(true);
                //GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(BattleSubTypeEnum.BsteMagicthron, currentData.Boss.FightMakeId, "1", currentData.Boss.FightMakeId.ToString());
            }
            Hide();
        }
    }
}
