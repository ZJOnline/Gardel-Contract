using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    public class MainLineHookRewardViewItem : UIControllerBase
    {
        [UIFieldInit("GoldText")]
        private Text GoldText;
        [UIFieldInit("Image")]
        private Image ImageIcon;
        [UIFieldInit("Image")]
        private FloatTipInvoker tips;

        private RewardTypeEnum typeEnum;
        public void SetType(Proto.RewardTypeEnum rewardTypeEnum)
        {
            typeEnum = rewardTypeEnum;
            var Config = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(GameDocument.Instance.MainLineManager.MainLineHookCheckNode);
            List<RewardView> RewardList = new List<RewardView>();
            long gold = 0;
            long exp = 0;
            RewardView ItemView = new RewardView(RewardTypeEnum.RteItem, 1014, 0);
            if (Config != null)
            {
                var resRewardList = CommonTools.GetRewardView(Config.onhookresourceoutput);
                foreach (var item in resRewardList)
                {
                    switch (item.Type)
                    {
                        case Proto.RewardTypeEnum.RteGold:
                            gold += item.Num;
                            break;
                        case Proto.RewardTypeEnum.RteItem:
                            if (ItemView == null)
                            {
                                ItemView = item;
                            }
                            else
                            {
                                ItemView.Num += item.Num;
                            }
                            break;
                        case Proto.RewardTypeEnum.RteExp:
                            exp += item.Num;
                            break;
                    }
                }
            }
            var output = string.Format(GameDocument.Instance.StrLib[2110], GameDocument.Instance.GameConfig.mainlineonhookrefreash);

            var addition = CommonTools.GetRewardView(GameDocument.Instance.PlayerManager.VipAddition.onhookexaddtion);
            switch (typeEnum)
            {
                case RewardTypeEnum.RteGold:
                    var info = addition.FirstOrDefault(s => s.Type == RewardTypeEnum.RteGold);
                    if (info != null)
                    {
                        GoldText.text = $"+{(int)(gold * (1 + info.Num / 100.0f))}/{output}";
                    }
                    else
                    {
                        GoldText.text = $"+{gold}/{output}";
                    }
                    ImageIcon.SetSprite(UISpriteLoader.Item._icon_moshi);
                    ItemView = new RewardView(RewardTypeEnum.RteGold, 0, 0);
                    tips.ContentStrID = ItemView.TipId;
                    tips.TitleStrID = ItemView.TipTitleId;
                    break;
                case RewardTypeEnum.RteItem:
                    if (ItemView != null)
                    {
                        var info3 = addition.FirstOrDefault(s => s.Type == RewardTypeEnum.RteItem);
                        if (info3 != null)
                        { GoldText.text = $"+{(int)(ItemView.Num * (1 + info3.Num / 100.0f))}/{output}"; }
                        else
                        {
                            GoldText.text = $"+{ItemView.Num}/{output}";
                        }
                        ImageIcon.SetSprite(ItemView.Icon);
                        tips.ContentStrID = ItemView.TipId;
                        tips.TitleStrID = ItemView.TipTitleId;
                    }
                    break;
                case RewardTypeEnum.RteExp:
                    var info2 = addition.FirstOrDefault(s => s.Type == RewardTypeEnum.RteExp);
                    if (info2 != null)
                    {
                        GoldText.text = $"+{(int)(exp * (1 + info2.Num / 100.0f))}/{output}";
                    }
                    else
                    {
                        GoldText.text = $"+{exp}/{output}";
                    }

                    ImageIcon.SetSprite(UISpriteLoader.Item._common_icon_exp);
                    ItemView = new RewardView(RewardTypeEnum.RteExp, 0, 0);
                    tips.ContentStrID = ItemView.TipId;
                    tips.TitleStrID = ItemView.TipTitleId;
                    break;
            }
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.OnMainLineUpdate += MainLineManager_OnMainLineUpdate;
        }

        private void MainLineManager_OnMainLineUpdate()
        {
            SetType(typeEnum);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnMainLineUpdate -= MainLineManager_OnMainLineUpdate;
        }
    }
}
