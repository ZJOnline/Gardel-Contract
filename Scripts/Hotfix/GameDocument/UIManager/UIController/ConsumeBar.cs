using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GPCommon;
using Excel;
using ETHotfix.Proto;
using System.Linq;

namespace ETHotfix
{


    public class ConsumeBar : UIControllerBase, IUIPool<List<int>>, IUIPool<RewardView>
    {
        [UIFieldInit("Value")]
        private RollNumberText rollNumberText;
        [UIFieldInit("CurrentcyIcon")]
        private Image CurrentcyIcon;
        [UIFieldInit("raycast")]
        public FloatTipInvoker FloatTipView;
        private BagManager bagManager;
        private PlayerManager playerManager;
        public List<long> resList = new List<long> { -1, 0, 0 };
        RewardView rewardView = new RewardView(0, 0, 0);
        /// <summary>
        /// 是否显示资源充足 不足显示红色
        /// </summary>
        private bool isShowEnough = true;
        /// <summary>
        /// 是否显示自己的资源 例如“100/1000”
        /// </summary>
        private bool isShowSelfRes = false;
        /// <summary>
        /// 是否自动从背包，人物信息里获取资源数量
        /// </summary>
        public bool isAutoGetSelfValue = true;
        protected override void OnAwake()
        {
            bagManager = GameDocument.Instance.BagManager;
            playerManager = GameDocument.Instance.PlayerManager;
            rollNumberText.numberChange = OnNumberChange;
        }

        private void OnNumberChange(long obj)
        {
            SetCurrentNumber(obj);
        }

        protected override void OnShow()
        {
            rollNumberText.IsPlayRoll = false;
            RefreshView();
            playerManager.OnMoneyUpdate += CurrecyBar_OnGoldUpdate;
            bagManager.OnBagUpdate += OnBageUpdate;
        }
        protected override void OnHide()
        {
            playerManager.OnMoneyUpdate -= CurrecyBar_OnGoldUpdate;
            bagManager.OnBagUpdate -= OnBageUpdate;
        }

        private void OnBageUpdate()
        {
            if (resList[0] == (int)MoneyType.Item)
                RefreshView();
        }

        private void CurrecyBar_OnGoldUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (resList[0] == (int)moneyType)
                RefreshView();
        }

        public void RefreshView()
        {
            if (resList[0] < 0)
                return;
            CurrentcyIcon.SetSprite(rewardView.Icon);
            rollNumberText.SetNumber(isAutoGetSelfValue ? ResUtil.GetCurResNumber(resList) : selfValue, (s) => s.ToKMString(), resList[0] + resList[1].ToString());
            FloatTipView.ContentStrID = rewardView.TipId;
            FloatTipView.TitleStrID = rewardView.TipTitleId;
            rollNumberText.IsPlayRoll = true;
        }
        List<int> effetValues = new List<int>() { 0, 0, 0 };
        public void SetCurrentNumber(long value)
        {
            if (isShowSelfRes)
            {
                rollNumberText.text = resList[2].TargetColorByConCom(value);
            }
            else
            {
                if (isShowEnough)
                {
                    rollNumberText.text = resList.ColorBySelfCon();
                }
                else
                {
                    rollNumberText.text = resList[2].ToKMString();
                }
            }
        }
        long selfValue;
        public void SetSelfValue(long value)
        {
            isAutoGetSelfValue = false;
            selfValue = value;
        }
        public void SetAutoValue()
        {
            isAutoGetSelfValue = true;
        }
        public void SetTargetNumber(long value)
        {
            resList[2] = value;
            RefreshView();
        }
        public void SetCfgInfo(List<long> list, bool isShowEnough = true, bool isShowSelfRes = false)
        {
            this.isShowEnough = isShowEnough;
            this.isShowSelfRes = isShowSelfRes;
            for (int i = 0; i < list.Count; i++)
                resList[i] = list[i];
            rewardView.SetView(resList);
            RefreshView();
        }

        public void SetReward(Reward reward,bool isShowEnough = true, bool isShowSelfRes = false)
        {
            SetInfo((int) reward.RewardType, reward.Id, reward.Count, isShowEnough, isShowSelfRes);
        }
        
        public void SetCfgInfo(List<int> list, bool isShowEnough = true, bool isShowSelfRes = false)
        {
            this.isShowEnough = isShowEnough;
            this.isShowSelfRes = isShowSelfRes;
            for (int i = 0; i < list.Count; i++)
                resList[i] = list[i];
            rewardView.SetView(resList);
            RefreshView();
        }
        public void SetInfo(int type, int id, int count, bool isShowEnough = true, bool isShowSelfRes = false)
        {
            this.isShowEnough = isShowEnough;
            this.isShowSelfRes = isShowSelfRes;
            resList[0] = type;
            resList[1] = id;
            resList[2] = count;
            rewardView.SetView(resList);
            RefreshView();
        }
        public void SetItemInfo(int id, int count, bool isShowEnough = true, bool isShowSelfRes = false)
        {
            this.isShowEnough = isShowEnough;
            this.isShowSelfRes = isShowSelfRes;
            resList[0] = 3;
            resList[1] = id;
            resList[2] = count;
            rewardView.SetView(resList);
            RefreshView();
        }
        public void SetItemInfo(int id, long count, bool isShowEnough = true, bool isShowSelfRes = false)
        {
            this.isShowEnough = isShowEnough;
            this.isShowSelfRes = isShowSelfRes;
            resList[0] = 3;
            resList[1] = id;
            resList[2] = count;
            rewardView.SetView(resList);
            RefreshView();
        }
        public void SetMoneyInfo(MoneyType moneyType, long count, bool isShowEnough = true, bool isShowSelfRes = false)
        {
            this.isShowEnough = isShowEnough;
            this.isShowSelfRes = isShowSelfRes;
            resList[0] = (int)moneyType;
            resList[1] = 0;
            resList[2] = count;
            rewardView.SetView(resList);
            RefreshView();
        }
        public void SetRewardView(RewardView reward, bool isShowEnough = true, bool isShowSelfRes = false)
        {
            this.isShowEnough = isShowEnough;
            this.isShowSelfRes = isShowSelfRes;
            resList[0] = (int)reward.Type;
            resList[1] = reward.Id;
            resList[2] = reward.Num;
            rewardView.SetView(resList);
            RefreshView();
        }
        public void SetCount(long count)
        {
            resList[2] = count;
            RefreshView();
        }

        public void PoolSetData(List<int> data)
        {
            SetCfgInfo(data, true, true);
        }

        public void PoolSetData(RewardView data)
        {
            SetRewardView(data, true, true);
        }
    }
}

