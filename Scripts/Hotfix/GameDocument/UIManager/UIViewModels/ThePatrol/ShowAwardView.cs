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
    [UIViewModel("ShowAwardView", EnumUIType.Window)]
    public partial class ShowAwardView : UIViewModelBase
    {
        private List<CommItem> commItems;
        private List<RewardView> commRewardViews;
        private List<Reward> commRewards;
        private List<PetInfo> petInfos;
        private bool canClickMask;
        private System.Action ClickAction;
        protected override void OnAwake()
        {
            commItems = new List<CommItem>();
            commRewardViews = new List<RewardView>();
            commRewards = new List<Reward>();
            petInfos = new List<PetInfo>();
            ok_ButtonEx.onClick.Add(() => { Hide(); ClickAction?.Invoke(); });
            Btn_Close.onClick.Add(() => { Hide(); ClickAction?.Invoke(); });
        }
        private void InitParam(List<Reward> rewards)
        {
            foreach (var reward in rewards)
            {
                var item = CreateChildController<CommItem>(CommItem.AssetList.CommItem, ItemGrid_GridLayoutGroup.transform);
                item.SetRes(reward);
                commItems.Add(item);
                commRewards.Add(reward);
            }
            NoItemTip.gameObject.SetActive(rewards.Count == 0);
        }

        private void InitParam(List<PetInfo> petInfos)
        {
            foreach (var pet in petInfos)
            {
                var item = CreateChildController<CommItem>(CommItem.AssetList.CommItem, ItemGrid_GridLayoutGroup.transform);
                item.SetPet(pet);
                commItems.Add(item);
                petInfos.Add(pet);
            }
            NoItemTip.gameObject.SetActive(petInfos.Count == 0);
        }
        private void InitParam(List<RewardView> rewards)
        {
            foreach (var reward in rewards)
            {
                var item = CreateChildController<CommItem>(CommItem.AssetList.CommItem, ItemGrid_GridLayoutGroup.transform);
                item.SetRewardView(reward);
                commItems.Add(item);
                commRewardViews.Add(reward);
            }
            NoItemTip.gameObject.SetActive(rewards.Count == 0);
        }
        private void SetTitle(string titleId)
        {
            if (!string.IsNullOrEmpty(titleId))
                title_LocalizationText.text = titleId;
        }
        private void SetOkStr(string okId)
        {
            if (!string.IsNullOrEmpty(okId))
                OkText.text = okId;
        }

        protected override void OnShow()
        {
            Mask.Visible = true;
            canClickMask = true;
        }

        protected override void OnHide()
        {
            foreach (var item in commItems)
            {
                item.Dispose();
            }
            commItems.Clear();
            commRewards.Clear();
            commRewardViews.Clear();
            petInfos.Clear();
        }
        protected override void OnClickMask()
        {
            if (canClickMask)
                base.OnClickMask();
        }
        public static void DisableClickMask()
        {
            var msgbox = GameDocument.Instance.UIManager.ShowUI<ShowAwardView>();
            msgbox.canClickMask = false;
        }
        public static ShowAwardView Invoke(List<Reward> rewards, Action onfinsh, string title, string okStr)
        {
            var msgbox = GameDocument.Instance.UIManager.ShowUI<ShowAwardView>();
            msgbox.InitParam(rewards);
            msgbox.SetTitle(title);
            msgbox.SetOkStr(okStr);
            msgbox.ClickAction = onfinsh;
            return msgbox;
        }

        public static ShowAwardView Invoke(List<PetInfo> petInfos, Action onfinsh, string title, string okStr)
        {
            var msgbox = GameDocument.Instance.UIManager.ShowUI<ShowAwardView>();
            msgbox.InitParam(petInfos);
            msgbox.SetTitle(title);
            msgbox.SetOkStr(okStr);
            msgbox.ClickAction = onfinsh;
            return msgbox;
        }

        public static ShowAwardView Invoke(List<RewardView> rewardViews, Action onfinsh = null, string title = "", string okStr = "")
        {
            var msgbox = GameDocument.Instance.UIManager.ShowUI<ShowAwardView>();
            msgbox.InitParam(rewardViews);
            msgbox.SetTitle(title);
            msgbox.SetOkStr(okStr);
            msgbox.ClickAction = onfinsh;
            return msgbox;
        }

        public static ShowAwardView Invoke(List<List<int>> rewards, Action onfinsh = null, string title = "", string okStr = "")
        {
            List<RewardView> rewardViews = new List<RewardView>();
            foreach (var cfg in rewards)
            {
                RewardView reward = new RewardView(cfg);
                rewardViews.Add(reward);
            }
            return Invoke(rewardViews, onfinsh, title, okStr);
        }
    }
}