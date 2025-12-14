using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ContestArenaNpcTipView", EnumUIType.Window)]
    public partial class ContestArenaNpcTipView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Skip_ButtonEx.onClick.AddListener(Hide);
            GoBtn_ButtonEx.onClick.AddListener(OnClickGo);

            LeftName.text = GameDocument.Instance.StrLib[82022];
        }

        private void OnClickGo()
        {
            Hide();
            GameDocument.Instance.UIManager.ShowUI<ContestArenaTenWinningView>();
        }

        private string GetRandomStr()
        {
            var stringId = LogicConfigManager.Instance.StringResRandom_groupid[6].randomstring.RandomItem();
            return GameDocument.Instance.StrLib[stringId].Format(GameDocument.Instance.PlayerManager.PlayerName);            
        }
        protected override async void OnShow()
        {
            Image_DOTweenAnimation.DOPlay();
            dialogueText.text = GetRandomStr();
            GoBtn_ButtonEx.gameObject.SetActiveEx(GameDocument.Instance.ContestArenaManager.EventTenWinningDatas.Count > 0);
            // bool b = await GameDocument.Instance.CrossArenaTaskManager.InitCrossArenaTask();
            // if (b && (GameDocument.Instance.CrossArenaTaskManager.WinTask.Status == MissionStatusEnum.MseFinished||
            //           GameDocument.Instance.CrossArenaTaskManager.WinTask.Status == MissionStatusEnum.MseFinishedAndClaim))
            // {
            //     GoBtn_ButtonEx.gameObject.SetActiveEx(true);
            // }
        }
    }
}