using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GameClass.UI;

namespace ETHotfix
{
    //新版的奖励展示
    public class EndlessAwardGuide : UIControllerBase
    {
        [UIFieldInit("nextText")]
        public LocalizationText nextText;
        [UIFieldInit("awardBtn1")]
        public List<EndlessAwardButton> listButton;
        [UIFieldInit("AwardGuidePro")]
        public CImage awardBG;

        private EndlessSpireManager manager;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.EndlessSpireManager;
        }

        protected override void OnShow()
        {
            manager.OnShowRewardGuide += ShowRewardGuide;
        }

        protected override void OnHide()
        {
            manager.OnShowRewardGuide -= ShowRewardGuide;
        }

        private void ShowRewardGuide(LLA_StepData currentStep)
        {
            //如果当前阶段最后的奖励已经领取，显示下一阶段
            if (currentStep.FinalNode.State == LLA_StepData.NodeState.Claimed)
            {
                LLA_StepData nextStep = GameDocument.Instance.LimitLessAchiManager.GetNextStep(currentStep);
                if (nextStep == null)
                {
                    //没有下一阶段，已经是最后
                    //暂时保持打开状态
                    listButton.ForEach((ctl) => { ctl.SetOpened(); });
                }
                else
                {
                    ShowRewardGuide(nextStep);
                }
            }
            else
            {
                awardBG.gameObject.SetActive(true);
                //寻找需要展示的阶段奖励
                LLA_StepData needShowStep = GameDocument.Instance.LimitLessAchiManager.GetFirstStepCanClaim();
                if (needShowStep == null)
                {
                    //如果没有，则显示目前阶段
                    needShowStep = currentStep;
                }

                for (int i = 0; i < needShowStep.StepNodeList.Count; ++i)
                {
                    listButton[i].SetData(needShowStep.StepNodeList[i]);
                }
                int lastIndex = listButton.Count - 1;
                listButton[lastIndex].SetData(needShowStep.FinalNode);//最后一个node是单独处理的

                //寻找下一个待解锁node
                LLA_StepData.NodeData nextNode = currentStep.FinalNode;
                foreach (var node in currentStep.StepNodeList)
                {
                    if (node.LayerCount > manager.SaveSpireLv && node.State == LLA_StepData.NodeState.NotClaimable)
                    {
                        nextNode = node;
                        break;
                    }
                }
                nextText.text = String.Format(GameDocument.Instance.StrLib[8203], nextNode.LayerCount - manager.SaveSpireLv);
            }
        }
    }
}
