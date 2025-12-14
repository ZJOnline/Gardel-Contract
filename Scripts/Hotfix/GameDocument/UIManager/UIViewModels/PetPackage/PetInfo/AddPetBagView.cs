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
    [UIViewModel("AddPetBagView", EnumUIType.Window)]
    public partial class AddPetBagView : UIViewModelBase
    {
        PetViewManager manager;
        List<int> consume = new List<int>() { 0, 0, 0 };
        const string zero = "0";
        int currentCount;
        int maxExCount;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            addBtn_ButtonEx.onClick.Add(OnAddCap);
            GoBtn_ButtonEx.onClick.Add(OnGoVip);
            ChangNumberItem_ChangeNumberItem.NumberShowFunc += OnNumberShow;
            ChangNumberItem_ChangeNumberItem.MaxErrorTipAction += OnMaxErrorTip;
            Btn_Close.onClick.Add(Hide);
            var list = manager.PetBagDataInfo.First().petbagconsume;
            consume[0] = list[0];
            consume[1] = list[1];
            consumeBar_ConsumeBar.SetCfgInfo(consume);
            var configs = manager.GetAddBagCfgs(0, manager.GetMaxExtraBagCount() - 1);
            if (list == null || list.Count == 0)
            {
                maxExCount = 0;
            }
            else
            {
                int sum = 0;
                foreach (var it in configs)
                {
                    sum += it.petbagenlarge;
                }
                maxExCount = sum;
            }
        }

        private void OnMaxErrorTip()
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[1359]);
        }

        private string OnNumberShow(int current)
        {
            addBtn_ButtonEx.interactable = current > 0;
            currentCount = current;
            var list = manager.GetAddBagCfgs(manager.PetAddPackageNumber, manager.PetAddPackageNumber + current - 1);
            if (list == null || list.Count == 0)
            {
                PetLimitCount.text = string.Format(GameDocument.Instance.StrLib[1673], manager.PetPackageCapacity);
                consume[2] = 0;
                consumeBar_ConsumeBar.SetCfgInfo(consume);
                return zero;
            }
            int count = 0;
            int price = 0;
            foreach (var it in list)
            {
                price += it.petbagconsume[2];
                count += it.petbagenlarge;
            }
            consume[2] = price;
            consumeBar_ConsumeBar.SetCfgInfo(consume);
            PetLimitCount.text = string.Format(GameDocument.Instance.StrLib[1673], (manager.PetPackageCapacity + count).ToKMString().SetColor(Color.green));

            int currentNumber = GetCurrentBag();
            NormalBuyTip.text = string.Format(GameDocument.Instance.StrLib[1672], currentNumber.ToKMString(), maxExCount.ToKMString());
            OverloadBuyTip.text = string.Format(GameDocument.Instance.StrLib[1672], count.ToKMString(), maxExCount.ToKMString());
            ChangNumberItem_ChangeNumberItem.SetColor(ResUtil.EnoughRes(consume) ? Color.white : Color.red);
            return count.ToString();
        }

        private void OnGoVip()
        {
            TargetManager.GoToView(TargetView.Vip);
            Hide();
        }

        private void OnAddCap()
        {
            if (currentCount > 0)
            {
                if (ResUtil.TryUseResNotShowTip(consume))
                {
                    manager.AddPackageCapacity(0, currentCount);
                    Hide();
                }
            }
        }

        private int GetCurrentBag()
        {
            var list = manager.GetAddBagCfgs(0, manager.PetAddPackageNumber - 1);
            int currentNumber = 0;
            if (list == null || list.Count == 0)
            {
                currentNumber = 0;
            }
            else
            {
                int sum = 0;
                foreach (var it in list)
                {
                    sum += it.petbagenlarge;
                }
                currentNumber = sum;
            }
            return currentNumber;
        }

        protected override void OnShow()
        {
            NormalVipTip.text = string.Format(GameDocument.Instance.StrLib[1674], GameDocument.Instance.PlayerManager.VipLevel);
            OverloadVipTip.text = string.Format(GameDocument.Instance.StrLib[1675], GameDocument.Instance.PlayerManager.VipLevel);
            int currentNumber = GetCurrentBag();

            NormalBuyTip.text = string.Format(GameDocument.Instance.StrLib[1672], currentNumber.ToKMString(), maxExCount.ToKMString());
            OverloadBuyTip.text = string.Format(GameDocument.Instance.StrLib[1672], currentNumber.ToKMString(), maxExCount.ToKMString());

            if (manager.PetPackageCapacity > manager.PetDataInfoDic.Count)
            {
                Title_LocalizationText.text = GameDocument.Instance.StrLib[1357];
            }
            else
            {
                Title_LocalizationText.text = GameDocument.Instance.StrLib[1352];
            }
            int max = manager.GetMaxExtraBagCount() - manager.PetAddPackageNumber;
            NormalBuy.SetActive(max > 0);
            OverloadBuy.SetActive(max <= 0);
            if (max > 0)
                ChangNumberItem_ChangeNumberItem.SetInfo(max);
            if (GameDocument.Instance.GameConfig.islockvip)
            {
                NormalVip.SetActive(false);
                OverloadVip.SetActive(false);
            }
            else
            {
                NormalVip.SetActive(GameDocument.Instance.PlayerManager.VipLevel < GameDocument.Instance.PlayerManager.MaxVipConfig.id);
                OverloadVip.SetActive(GameDocument.Instance.PlayerManager.VipLevel >= GameDocument.Instance.PlayerManager.MaxVipConfig.id);
            }

        }
        protected override void OnHide()
        {
        }
    }
}