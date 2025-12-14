using System;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using GameClass.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class EndlessAwardButton : UIControllerBase
    {
        [UIFieldInit("btnBg")]
        public CImage btnBg;
        [UIFieldInit("btnIcon")]
        public CImage btnIcon;
        [UIFieldInit("btnIcon")]
        public FloatTipInvoker floatTipInvoker;
        [UIFieldInit("btn")]
        public ButtonEx awardButton;
        [UIFieldInit("btnText")]
        public LocalizationText layerCountText;
        [UIFieldInit("claimedText")]
        public GameObject claimedTextGO;
        [UIFieldInit("RewardTipController")]
        public ETHotfix.RewardTipController rewardTip;
        [UIFieldInit("progress")]
        public GameObject progressGO;
        //[UIFieldInit("btnIcon")]
        //public ShakeBehaviour shakeBehaviour;
        [UIFieldInit("countText")]
        public Text countText;
        [UIFieldInit("btnRedPoint")]
        public CImage redPoint;


        private LLA_StepData.NodeData nodeData;
        private Color darkColor = new Color(0.5f, 0.5f, 0.5f, 1);
        private Color sourceColor = new Color(1, 1, 1, 1);
        private GPCommon.Timer timer;//提示框消失计时器
        private float exitTipTime = 5f;
        public bool isShowingTip = false;
        //private GPCommon.Timer shakeTimer;//宝箱抖动计时器
        protected override void OnAwake()
        {
            awardButton.onClick.Add(OnClickClaim);
            awardButton.EnableGrayEffect = false;//自己来控制置灰与恢复
            //长按显示奖励信息
            //awardButton.longOnClick.Add(() =>
            //{
            //    if (nodeData != null)
            //    {
            //        rewardTip.gameObject.SetActiveEx(true);
            //        rewardTip.SetData(nodeData.RewardList[0]);
            //        isShowingTip = true;
            //        timer.TryKill();//若目前Tip已经在倒计时，则终止倒计时
            //    }
            //});

        }

        protected override void OnShow()
        {
            awardButton.ExitClickAction += OnPointerUp;
            rewardTip.gameObject.SetActiveEx(false);
        }

        public void OnPointerUp()
        {
            if (isShowingTip)
            {
                timer.TryKill();
                timer = GPCommon.Timer.DelayAction(exitTipTime, () =>
                {
                    rewardTip.gameObject.SetActiveEx(false);
                    isShowingTip = false;
                });
            }
        }

        private void OnClickClaim()
        {
            if (nodeData == null) return;
            switch(nodeData.State)
            {
                case LLA_StepData.NodeState.Claimable:
                    _ = nodeData.BeginClaim();
                    break;
                 //修改为FloatTipInvoker组件
                //default:
                //    rewardTip.gameObject.SetActiveEx(true);
                //    //rewardTip.SetData(nodeData.RewardList[0]);//显示具体奖励
                //    rewardTip.SetData(nodeData.RewardList[0].Desc);//显示物品描述
                //    isShowingTip = true;
                //    timer.TryKill();//若目前Tip已经在倒计时，则终止倒计时
                //    break;
            }
        }

        public void SetData(LLA_StepData.NodeData nodeData)
        {
            this.nodeData = nodeData;
            layerCountText.text = String.Format(GameDocument.Instance.StrLib[586], nodeData.LayerCount);
            countText.text = nodeData.RewardList[0].Num.ToString();
            btnIcon.SetSprite(this.nodeData.RewardList[0].Icon);
            floatTipInvoker.TitleStrID = nodeData.RewardList[0].TipTitleId;
            floatTipInvoker.ContentStrID = nodeData.RewardList[0].TipId;
            switch (nodeData.State)
            {
                case LLA_StepData.NodeState.NotClaimable:
                    SetDisclaimed();
                    break;
                case LLA_StepData.NodeState.Claimed:
                    SetOpened();
                    break;
                case LLA_StepData.NodeState.Claimable:
                    SetClaimable();
                    break;
            }

            //刷新新数据时立即关闭详细信息气泡
            if(isShowingTip)
            {
                timer.TryKill();
                rewardTip.gameObject.SetActiveEx(false);
                isShowingTip = false;
            }
        }

        private void SetDisclaimed()
        {
            SetRecovery();
            //btnIcon.SetUIGray();
            claimedTextGO.SetActiveEx(false);
            progressGO.SetActiveEx(false);
            redPoint.enabled = false;
            floatTipInvoker.enabled = true;
            //shakeTimer.TryKill();
        }

        private void SetClaimable()
        {
            SetRecovery();
            claimedTextGO.SetActiveEx(false);
            progressGO.SetActiveEx(false);
            redPoint.enabled = true;
            floatTipInvoker.enabled = false;
            //shakeTimer.TryKill();
            //shakeTimer = GPCommon.Timer.EndlessRepeat(1f, () =>
            // {
            //     shakeBehaviour.Shake(0.5f, 0.03f, 0f, 0f, 3f, -1f);
            // });
        }

        public void SetOpened()
        {
            SetDark();
            claimedTextGO.SetActiveEx(true);
            progressGO.SetActiveEx(true);
            redPoint.enabled = false;
            floatTipInvoker.enabled = true;
            //shakeTimer.TryKill();
        }

        private void SetDark()
        {
            btnIcon.color = darkColor;
        }

        private void SetRecovery()
        {
            btnIcon.Recovery();
            btnIcon.color = sourceColor;
        }

        protected override void OnHide()
        {
            timer.TryKill();
            timer = null;
            awardButton.ExitClickAction -= OnPointerUp;
            //shakeTimer.TryKill();
            //shakeTimer = null;
        }

    }
}
