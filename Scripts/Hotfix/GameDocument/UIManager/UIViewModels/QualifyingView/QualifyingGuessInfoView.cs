using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("QualifyingGuessInfoView", EnumUIType.Window)]
    public partial class QualifyingGuessInfoView : UIViewModelBase
    {

        private MatchArenaLTOneInfo matchArenaLTOne;
        private int IsGuess;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Btn_Guess_ButtonEx.onClick.Add(() =>
            {
                if (matchArenaLTOne != null)
                {
                    GameDocument.Instance.MatchArenaLTManager.ReqMatchArenaLTGuess(matchArenaLTOne.LeitaiId, IsGuess,()=> 
                    {
                        matchArenaLTOne.IsGuess = IsGuess;
                        GuessInfo();
                    });
                }

            });

            LeftToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                IsGuess = 1;
            });
            RightToggle_Toggle.onValueChanged.Add((isOn) =>
            { IsGuess = 2; });
        }


        protected override void OnShow()
        {


        }

        public void SetData(SC_MatchArenaLTGuessInfo info, MatchArenaLTOneInfo TMatchArenaLTOne)
        {
            matchArenaLTOne = TMatchArenaLTOne;
            if (info != null)
            {
                var left = info.PlayerInfo.FirstOrDefault(s => s.Camp == (int)FightLogic_Hotfix.Scripts.Data.CampEnum.Red);
                var right = info.PlayerInfo.FirstOrDefault(s => s.Camp == (int)FightLogic_Hotfix.Scripts.Data.CampEnum.Blue);
                LeftItem_QualifyingGuessInfoItem.SetData(left);
                RightItem_QualifyingGuessInfoItem.SetData(right);
                LeftName.text = left.PlayerInfo.PlayerName;
                RightName.text = right.PlayerInfo.PlayerName;
                RemainingTimes.text = info.Synum.ToString();
            }
            GuessInfo();
        }

        private void GuessInfo()
        {

            if (matchArenaLTOne != null)
            {
                GuessInfoNode.gameObject.SetActive(matchArenaLTOne.IsGuess == 0);
                Btn_Guess_ButtonEx.gameObject.SetActive(matchArenaLTOne.IsGuess == 0);
                LeftToggle_Toggle.interactable = matchArenaLTOne.IsGuess == 0;
                RightToggle_Toggle.interactable = matchArenaLTOne.IsGuess == 0;
                LeftToggle_Toggle.isOn = matchArenaLTOne.IsGuess == 1;
                RightToggle_Toggle.isOn = matchArenaLTOne.IsGuess == 2;
            }
        }
    }
}
