using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("ChallengeReadyFightView", EnumUIType.Window)]
    public partial class ChallengeReadyFightView : UIViewModelBase
    {
        private ChallengData queryPlayer1;
        private ChallengData queryPlayer2;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            CourageTrialBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteChallengePlayer, false, queryPlayer2.PlayerIdx);
            });

            TeamBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteMainLineCheckPoint, TeamTypeEnum.TteCommon,null,TeamNumEnum.TneTeam1);
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
        }

        private void PrepareWarManager_OnPrepareWarUpdate(TeamTypeEnum typeEnum)
        {
            if (typeEnum == TeamTypeEnum.TteCommon)
            {
                MyChallengeItem_ChallengeReadyFightItem.SetInfo(queryPlayer1);
                OtherChallengeItem_ChallengeReadyFightItem.SetInfo(queryPlayer2);
            }
        }

 

        protected override void OnHide()
        {
            GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;

        }

        public void SetInfo(ChallengData mychallengData, ChallengData challengData2)
        {
            queryPlayer1 = mychallengData;
            queryPlayer2 = challengData2;
            MyChallengeItem_ChallengeReadyFightItem.SetInfo(mychallengData);
            OtherChallengeItem_ChallengeReadyFightItem.SetInfo(challengData2);
        }
    }
}
