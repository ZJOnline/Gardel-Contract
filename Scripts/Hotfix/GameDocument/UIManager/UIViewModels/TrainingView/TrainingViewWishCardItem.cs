using ETHotfix.GameManager;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass.UI;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 祝福卡抽卡展示界面-废弃
    /// </summary>
    public class TrainingViewWishCardItem : UIControllerBase
    {
        [UIFieldInit("propertyText")]
        public LocalizationText propertyText;
        [UIFieldInit("petType")]
        public CImage petType;
        [UIFieldInit("Title")]
        public LocalizationImage Title;
        [UIFieldInit("BgImage")]
        public CImage BgImage_Image;
        [UIFieldInit("BgImage")]
        public ButtonEx BgImage_ButtonEx;
        [UIFieldInit("propertyAddText")]
        public LocalizationText propertyAddText;
        
        public int BuffId { get; private set; }
        protected override void OnShow()
        {
        }
        
        public void SetData(int cardId)
        {
            propertyAddText.gameObject.SetActiveEx(false);
            
            var card = LogicConfigManager.Instance.TrainingLuck_id[cardId];
            if (card == null)
            {
                Debug.LogError("TrainingLuck not found id=" + cardId);
                return;
            }
            if (card.buff == 0)
            {
                propertyText.text = GameDocument.Instance.StrLib[card.desc];
                petType.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_all);
                return;
            }            
            BuffId = card.buff;            
            BuffDisplayCfg buffCfg = LogicConfigManager.Instance.BuffDisplayCfg_id[card.buff];
            if (buffCfg==null)
            {
                Debug.LogError("BuffDisplayCfg not found id=" + BuffId);
                return;
            }
            propertyText.text = card.desc > 0 ? GameDocument.Instance.StrLib[card.desc] : buffCfg.GetBuffDesc();
            // propertyAddText.text = TrainingUtil.GetAttBuff(card.buff);

            petType.SetSprite(buffCfg.iconbottom);
        }
        
        
    }
}