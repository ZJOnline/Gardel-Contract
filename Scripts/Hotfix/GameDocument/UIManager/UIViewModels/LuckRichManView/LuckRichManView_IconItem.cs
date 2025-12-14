using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GPCommon;
using System;
using UnityEngine;

namespace ETHotfix
{
    public partial class LuckRichManView_IconItem : UIControllerBase, IUIPool<RichManPoint>
    {
        [UIFieldInit("Icon")]
        public GameClass.UI.LocalizationImage Icon;
        [UIFieldInit("RewardViewFloatInvoker")]
        public ETHotfix.RewardViewFloatInvoker RewardViewFloatInvoker;
        [UIFieldInit("FloatTip")]
        public FloatTipInvoker FloatTip_FloatTipInvoker;
        [UIFieldInit("FloatTip")]
        public SimpleRaycast FloatTip_SimpleRaycast;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text_Text;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Shadow Text_Shadow;
        [UIFieldInit("StartText")]
        public GameClass.UI.LocalizationText StartText_LocalizationText;
        [UIFieldInit("StartText")]
        public UnityEngine.UI.Outline StartText_Outline;
        [UIFieldInit("Select")]
        public CImage Select;
        [UIFieldInit("Bg")]
        public CImage Bg_Image;
        [UIFieldInit("Bg")]
        public ButtonEx Bg_ButtonEx;
        [UIFieldInit("Shadow")]
        public CImage Shadow;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        
        protected override void OnAwake()
        {
            Bg_ButtonEx.onClick.Add(OnClickBg);
        }

        private void OnClickBg()
        {
            switch (data.PointType)
            {
                case RichManPointType.RmptNull:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8722]);
                    break;
                case RichManPointType.RmptStart:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8718]);
                    break;
                case RichManPointType.RmptBack:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8725]);
                    break;
                case RichManPointType.RmptStore:
                    GameDocument.Instance.UIManager.ShowUI<LuckRichManDiscountStore>().SetData(data.PointId);
                    break;
                case RichManPointType.RmptRechargeRebate:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8726]);
                    break;
                case RichManPointType.RmptFreeReward:
                case RichManPointType.RmptBigReward:
                    
                    break;
                case RichManPointType.RmptDoubleReward:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8723]);
                    break;
            }
        }

        RichManPoint data;
        public void PoolSetData(RichManPoint data)
        {
            this.data = data;

            // Debug.Log("SetData rewardlist.count=" + data.RewardList.count + " id=" + data.PointId + " PointType=" + data.PointType);
            switch (data.PointType)
            {
                case RichManPointType.RmptNull:
                    SetPointSprite(UISpriteLoader.LuckRichManView._dafuwong_kong);
                    break;
                case RichManPointType.RmptStart:
                    SetStartPoint();
                    break;
                case RichManPointType.RmptBack:
                    SetPointSprite(UISpriteLoader.LuckRichManView._dafuwong_icon_fanhui);
                    break;
                case RichManPointType.RmptStore:
                    SetPointSprite(UISpriteLoader.LuckRichManView._dafuwong_icon_shangdian);
                    break;
                case RichManPointType.RmptRechargeRebate:
                    SetPointSprite(UISpriteLoader.LuckRichManView._dafuwong_icon_chongzhi);
                    break;
                case RichManPointType.RmptDoubleReward:
                    SetPointSprite(UISpriteLoader.LuckRichManView._dafuwong_icon_shaungbei);
                    break;
                case RichManPointType.RmptFreeReward:
                case RichManPointType.RmptBigReward:
                    SetPointItem();
                    break;
                default:
                    break;
            }
        }
        private void SetStartPoint()
        {
            StartText_LocalizationText.gameObject.SetActiveEx(true);
            Icon.gameObject.SetActiveEx(false);
            Text_Text.gameObject.SetActiveEx(false);
            Shadow.gameObject.SetActiveEx(false);
        }
        private void SetPointSprite(string name)
        {
            Icon.gameObject.SetActiveEx(true);
            Text_Text.gameObject.SetActiveEx(false);
            Shadow.gameObject.SetActiveEx(false);
            Icon.SetSprite(name);
        }
        private void SetPointItem()
        {
            if (data.RewardList.Count == 0)
            {
                Debug.LogError("  RichMan config error by idx " + data.PointId);
                return;
            }
            CommItem.gameObject.SetActiveEx(true);
            Icon.gameObject.SetActiveEx(true);
            Shadow.gameObject.SetActiveEx(true);

            Reward reward = data.RewardList[0];
            RewardView rewardView = new RewardView(reward);
            //
            // Icon.SetSprite(rewardView.Icon);
            // RewardViewFloatInvoker.gameObject.SetActiveEx((true));
            // RewardViewFloatInvoker.SetRewardView(rewardView, true);
            // SetNumber(reward.Count);
            Text_Text.gameObject.SetActiveEx(false);

            CommItem.SetRewardView(rewardView);
        }
        public void SetNumber(long number)
        {
            if (number < 0 && (number != -1))
                Debug.Log("溢出");
            Text_Text.text = number == -1 ? "???" : number.ToKMString();
            Text_Text.gameObject.SetActiveEx(number != 0);
        }
        public void SetSelect(bool isSelect)
        {
            Select.gameObject.SetActiveEx(isSelect);
        }
    }
}