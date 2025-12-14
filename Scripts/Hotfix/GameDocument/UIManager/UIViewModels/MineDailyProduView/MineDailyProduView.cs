using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System;

namespace ETHotfix
{
    [UIViewModel("MineDailyProduView", EnumUIType.Window)]
    public partial class MineDailyProduView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            UpdateUI();

            EventManager.Regist(HotfixEventId.OnMineDailyProduValueChanged, UpdateUI);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnMineDailyProduValueChanged, UpdateUI);
        }

        private void UpdateUI()
        {
            var dataList = GameDocument.Instance.MinecraftManager.ProducLimit.Values.ToList();
            LoopListScrollView_LoopListView.UpdateList<DailyProducLimit, MineDailyProduView_ItemUI>(this, dataList);

            VipLevelCurrent.text = GameDocument.Instance.PlayerManager.VipLevel.ToString();
            FactorCurrent_Text.text = $"{(GameDocument.Instance.PlayerManager.VipAddition.minedailyrewardexrate / 10)}%";

            if (GameDocument.Instance.PlayerManager.VipLimited)
            {
                NextNode.gameObject.SetActive(false);
            }
            else
            {
                NextNode.gameObject.SetActive(true);
                var conf = GameDocument.Instance.PlayerManager.FindVipConfigById(GameDocument.Instance.PlayerManager.VipLevel + 1);
                VipLevelNext.text = conf.id.ToString();
                FactorNext_Text.text = $"{(conf.minedailyrewardexrate / 10)}%";
            }
        }
    }
}
