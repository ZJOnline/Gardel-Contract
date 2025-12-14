using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class CumulativeRechargeItem : UIControllerBase, ILoopListItem<IActivityMission>
    {
        [UIFieldInit("Mask")]
        public UnityEngine.UI.Image Mask;
        [UIFieldInit("MseExpiredBtn")]
        public UnityEngine.UI.Image MseExpiredBtn_Image;
        [UIFieldInit("MseExpiredBtn")]
        public ButtonEx MseExpiredBtn_ButtonEx;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.GridLayoutGroup RewardGrid_GridLayoutGroup;
        [UIFieldInit("Started")]
        public UnityEngine.UI.VerticalLayoutGroup Started;
        [UIFieldInit("NotStarted")]
        public UnityEngine.UI.Image NotStarted_Image;
        [UIFieldInit("NotStarted")]
        public ButtonEx NotStarted_ButtonEx;
        [UIFieldInit("BuyText")]
        public GameClass.UI.LocalizationText BuyText;
        [UIFieldInit("btn_buy")]
        public UnityEngine.UI.Image btn_buy_Image;
        [UIFieldInit("btn_buy")]
        public ButtonEx btn_buy_ButtonEx;
        [UIFieldInit("Name")]
        public GameClass.UI.LinkImageText Name;
        [UIFieldInit("Progress")]
        public UnityEngine.UI.Text Progress;




        public Action UpdateDataAction;
        public Action<IActivityMission> recvAction;
        private IActivityMission info;
        protected override void OnAwake()
        {
            MseExpiredBtn_Image.SetUIGray();
            btn_buy_ButtonEx.onClick.Add(OnBuy);
        }

        private void OnBuy()
        {
            recvAction?.Invoke(info);
        }
        public void SetData(IActivityMission data)
        {
            if (info != null)
            {
                info.OnMissionDataUpdated -= OnDataUpdated;
            }
            if (data != null)
            {
                data.OnMissionDataUpdated += OnDataUpdated;
            }
            info = data;
            UpdateView();
        }
        protected override void OnHide()
        {
            if (info != null)
            {
                info.OnMissionDataUpdated -= OnDataUpdated;
            }
        }
        void UpdateView()
        {
            if (info == null)
                return;

            Name.text = info.MissionDescrib;
            switch (info.State)
            {
                case MissionStatusEnum.MseExpired:
                    BuyText.text = GameDocument.Instance.StrLib[1618];//已过期
                    btn_buy_ButtonEx.interactable = false;
                    break;
                case MissionStatusEnum.MseFinished:
                    BuyText.text = GameDocument.Instance.StrLib[1616];//领取
                    btn_buy_ButtonEx.interactable = true;
                    break;
                case MissionStatusEnum.MseFinishedAndClaim:
                    BuyText.text = GameDocument.Instance.StrLib[1615];//已领取
                    btn_buy_ButtonEx.interactable = false;
                    break;
                case MissionStatusEnum.MseUnFinished:
                    BuyText.text = GameDocument.Instance.StrLib[1617];//未达成
                    btn_buy_ButtonEx.interactable = false;
                    break;
            }

            List<RewardView> list = new List<RewardView>();
            RewardGrid_UIControlPool.UpdateList<RewardView, CommItem>(info.RewardList, (it) => it.OpenEffectByActivity());

            Started.gameObject.SetActive(info.IsStart);
            NotStarted_ButtonEx.gameObject.SetActive(!info.IsStart);
            string stepStr = info.Step < info.MaxStep ? info.Step.ToString().SetColorByForamt(ColorStringUtil.redFromat) : info.Step.ToString();
            Progress.text = stepStr + "/" + info.MaxStep;
        }

        private void OnDataUpdated()
        {
            if (info != null)
            {
                UpdateView();
                UpdateDataAction?.Invoke();
            }
        }
    }

}