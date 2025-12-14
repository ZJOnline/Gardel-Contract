using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("FarmUpView", EnumUIType.Window)]
    public partial class FarmUpView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(OnClick_OK);
        }

        protected override void OnShow()
        {
            var speedAddList = GameDocument.Instance.FarmManager.SpeedAddList();
            for (int i = 0; i < Item.Count; i++)
            {
                if(i< speedAddList.Count)
                {
                    Item[i].SetData(speedAddList[i]);
                    Item[i].gameObject.SetActive(true);
                }
                else
                {
                    Item[i].gameObject.SetActive(false);
                }
            }
        }

        private async void OnClick_OK()
        {
            //使用道具
            List<Consume> list = new List<Consume>();
            for (int i = 0; i < Item.Count; i++)
            {
                var item = Item[i];
                if (item.gameObject.activeInHierarchy && item.CurrentNum > 0)
                {
                    list.Add(new Consume() { RewardType = item.info.Reward.Type, Id = item.info.Reward.Id, Count = item.CurrentNum });
                }
            }
            var b = await GameDocument.Instance.FarmManager.Send_CS_FarmMineUseItem(list);
            if (b)
            {
                Hide();
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000002]);
            }
        }
    }
}
