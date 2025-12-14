using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using static ETHotfix.GameManager.Activity;

namespace ETHotfix
{
    [UIViewModel("FunctionExploreView", EnumUIType.Page)]
    public partial class FunctionExploreView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(Hide);

            ResourceBattle_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ResourceBattleView>();
            });
            ResourceBattle_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(ResourceBattle_FunctionType.enumType);
            });

            ThePatrol_ButtonEx.onClick.Add(() =>
            {
                //GameDocument.Instance.PatrolManager.PatrolIfFinishRequest();
                GameDocument.Instance.UIManager.ShowUI<ThePatrolEnterView>();
            });
            ThePatrol_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(ThePatrol_FunctionType.enumType);
            });

            CourageTrial_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.CourageTrial);
            });
            CourageTrial_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(CourageTrial_FunctionType.enumType);
            });

            BossTower_ButtonEx.onClick.Add(() =>
            {
                TargetManager.GoToView(TargetView.BossTower);
            });
            BossTower_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(BossTower_FunctionType.enumType);
            });

            PointInstance_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.ActivityManager.PointInstanceActivity.State == EnumActivityState.Activiting)
                {
                    if (GameDocument.Instance.PoinInstanceManager.isShowEnter)
                    {
                        GameDocument.Instance.UIManager.ShowUI<PointInstanceEnterView>();
                    }
                    else
                    {
                        GameDocument.Instance.UIManager.ShowUI<PointInstanceView>();
                    }
                   
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000601]);
                }
           
            });
            PointInstance_FunctionType.onClick.Add(() =>
            {
                CommonTools.FunctionUnLcokTips(PointInstance_FunctionType.enumType);
            });


        }

        protected override void OnWillShow()
        {

        }

        private void FunctionStatus(EnumFunction enumFunction)
        {
            ResourceBattle_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(ResourceBattle_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            CourageTrial_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(CourageTrial_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            ThePatrol_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(ThePatrol_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            BossTower_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(BossTower_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));
            PointInstance_FunctionType.SetLockStatus(CommonTools.FunctionUnLcokStatus(PointInstance_FunctionType.enumType, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation));

        }

        protected override void OnShow()
        {
            FunctionStatus(EnumFunction.NullFuntion);
            GameDocument.Instance.PlayerManager.FunctionOpenAction += FunctionStatus;
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.FunctionOpenAction -= FunctionStatus;
        }
    }
}
