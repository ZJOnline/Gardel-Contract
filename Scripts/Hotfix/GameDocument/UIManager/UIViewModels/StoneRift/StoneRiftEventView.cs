using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("StoneRiftEventView", EnumUIType.Window)]
    public partial class StoneRiftEventView : UIViewModelBase
    {
        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        protected override void OnAwake()
        {
            ButtonSure_ButtonEx.onClick.Add(Hide);
            ButtonGet_ButtonEx.onClick.Add(OnClick_Get);
        }

        protected override void OnShow()
        {
            ButtonGet_ButtonEx.gameObject.SetActive(manager.SRMainData.EventVo.Event == StoneRiftEvent.SreReward);
            ButtonSure_ButtonEx.gameObject.SetActive(manager.SRMainData.EventVo.Event != StoneRiftEvent.SreReward);
            TextDesc.text = GameDocument.Instance.StrLib[manager.StoneConfig.eventdesc[(int)manager.SRMainData.EventVo.Event]];
            switch (manager.SRMainData.EventVo.Event)
            {
                case StoneRiftEvent.SreNull:
                    break;
                case StoneRiftEvent.SreIncreaseProductivity1:
                case StoneRiftEvent.SreIncreaseProductivity2:
                    ImageIcon.SetSprite(UISpriteLoader.StoneRift_NA._kuangchang_pic_shijian01);
                    break;
                case StoneRiftEvent.SreReduceDurableConsume1:
                case StoneRiftEvent.SreReduceDurableConsume2:
                    ImageIcon.SetSprite(UISpriteLoader.StoneRift_NA._kuangchang_pic_shijian02);
                    break;
                case StoneRiftEvent.SreReward:
                    ImageIcon.SetSprite(UISpriteLoader.StoneRift_NA._kuangchang_pic_shijian06);
                    break;
            }
        }

        private async void OnClick_Get()
        {
            var b = await manager.Send_CS_TriggerStoneRiftEvent();
            if (b)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001848]/*"领取成功"*/);
            }
        }
    }
}
