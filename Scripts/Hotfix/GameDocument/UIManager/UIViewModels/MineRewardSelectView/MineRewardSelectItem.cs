using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;

namespace ETHotfix
{
    public class MineRewardSelectItem : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("SelectFlag")]
        public GameObject SelectFlag;
        [UIFieldInit("Button")]
        public Button SelectButton;
        [UIFieldInit("Button")]
        public Image SelectBg;
        [UIFieldInit("rewardIcon")]
        public Image RewardIcon;
        [UIFieldInit("selectionTitle")]
        public Text RewardName;

        public RewardView DataContext { get; private set; }

        public MineRewardSelectView HostView;

        protected override void OnAwake()
        {
            SelectButton.onClick.Add(OnClickButton);
        }

        public void SetReward(RewardView reward)
        {
            DataContext = reward;

            switch (reward.Type)
            {
                case Proto.RewardTypeEnum.RteGold:
                    RewardIcon.SetSprite(UISpriteLoader.MineRewardSelectView._icon_jinbi_big, true);
                    SelectBg.SetSprite(UISpriteLoader.MineRewardSelectView._kqzd_ziyuandu_2);
                    break;
                case Proto.RewardTypeEnum.RteDiamond:
                    RewardIcon.SetSprite(UISpriteLoader.MineRewardSelectView._icon_moshi_big, true);
                    SelectBg.SetSprite(UISpriteLoader.MineRewardSelectView._kqzd_ziyuandu_3);
                    break; 
                case Proto.RewardTypeEnum.RteItem:
                    if (reward.Id == 1014)
                    {
                        RewardIcon.SetSprite(UISpriteLoader.MineRewardSelectView._icon_shengmingshi_big, true);
                        SelectBg.SetSprite(UISpriteLoader.MineRewardSelectView._kqzd_ziyuandu_1);
                        break;
                    }
                    else if (reward.Id == 1007)
                    {
                        RewardIcon.SetSprite(UISpriteLoader.MineRewardSelectView._icon_yuangujinhua_big, true);
                        SelectBg.SetSprite(UISpriteLoader.MineRewardSelectView._kqzd_ziyuandu_4);
                        break;
                    }
                    else if(reward.Id == 1019)
                    {
                        RewardIcon.SetSprite(UISpriteLoader.MineRewardSelectView._icon_juexingshi_big, true);
                        SelectBg.SetSprite(UISpriteLoader.MineRewardSelectView._kqzd_ziyuandu_4);
                        break;
                    }
                    else if(reward.Id == 1020)
                    {
                        RewardIcon.SetSprite(UISpriteLoader.MineRewardSelectView._icon_qiyueshi_big, true);
                        SelectBg.SetSprite(UISpriteLoader.MineRewardSelectView._kqzd_ziyuandu_5);
                        break;
                    }
                    else goto default;
                default:
                    RewardIcon.SetSprite(reward.Icon, true);
                    SelectBg.SetSprite(UISpriteLoader.MineRewardSelectView._kqzd_ziyuandu_4);
                    break;
            }

            RewardName.text = string.Format(GameDocument.Instance.StrLib[2113], reward.Num, reward.Name);
        }

        private void OnClickButton()
        {
            if (HostView != null) HostView.SelectReward = DataContext;
        }

        public void OnUpdate()
        {
            SelectFlag.SetActive(DataContext == HostView.SelectReward);
        }
    }
}
