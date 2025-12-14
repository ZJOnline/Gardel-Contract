using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    [UIViewModel("LimitLessAchiView", EnumUIType.Window)]
    public partial class LimitLessAchiView : UIViewModelBase
    {
        private LLA_StepData CurrentStep;
        private LLA_StepData LastStep;
        private LLA_StepData NextStep;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            LeftBtn_ButtonEx.onClick.Add(OnClickLeft);
            RightBtn_ButtonEx.onClick.Add(OnClickRight);
        }

        protected override void OnClickMask() { }

        private void OnClickRight()
        {
            var cur = PageContent_LimitLessAchiView_PageContent.DataContext;
            var next = GameDocument.Instance.LimitLessAchiManager.GetNextStep(cur);
            PageContent_LimitLessAchiView_PageContent.SetData(next);

            UpdateNavigateBtnState(GameDocument.Instance.LimitLessAchiManager, next);
        }

        private void OnClickLeft()
        {
            var cur = PageContent_LimitLessAchiView_PageContent.DataContext;
            var last = GameDocument.Instance.LimitLessAchiManager.GetLastStep(cur);
            PageContent_LimitLessAchiView_PageContent.SetData(last);

            UpdateNavigateBtnState(GameDocument.Instance.LimitLessAchiManager, last);
        }

        protected override void OnShow()
        {
            var manager = GameDocument.Instance.LimitLessAchiManager;
            CurrentStep = manager.GetCurrentStep(GameDocument.Instance.EndlessSpireManager.SaveSpireLv);
            NextStep = manager.GetNextStep(CurrentStep);
            LastStep = manager.GetLastStep(CurrentStep);

            PageContent_LimitLessAchiView_PageContent.SetData(CurrentStep);
            UpdateNavigateBtnState(manager, CurrentStep);
        }

        private void UpdateNavigateBtnState(LimitLessAchiManager manager, LLA_StepData llaData)
        {
            if (llaData == CurrentStep)
            {
                LeftBtn_ButtonEx.gameObject.SetActiveEx(LastStep != null);
                RightBtn_ButtonEx.gameObject.SetActiveEx(NextStep != null);
            }
            else if (llaData == NextStep)
            {
                LeftBtn_ButtonEx.gameObject.SetActive(true);
                RightBtn_ButtonEx.gameObject.SetActiveEx(false);
            }
            else
            {
                LeftBtn_ButtonEx.gameObject.SetActiveEx(manager.GetLastStep(llaData) != null);
                RightBtn_ButtonEx.gameObject.SetActiveEx(true);
            }
        }
    }
}
