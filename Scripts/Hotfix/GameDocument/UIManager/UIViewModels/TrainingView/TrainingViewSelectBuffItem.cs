using System;
using ETHotfix.GameManager;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass.UI;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class TrainingViewSelectBuffItem : UIControllerBase
    {
        [UIFieldInit("propertyText")]
        public GameClass.UI.LocalizationText propertyText;
        [UIFieldInit("petType")]
        public CImage petType;
        [UIFieldInit("Icon")]
        public GameClass.UI.LocalizationImage Icon;
        [UIFieldInit("SelectImage")]
        public CImage SelectImage;
        [UIFieldInit("BgImage")]
        public CImage BgImage_Image;
        [UIFieldInit("BgImage")]
        public ButtonEx BgImage_ButtonEx;
        [UIFieldInit("propertyAddText")]
        public GameClass.UI.LocalizationText propertyAddText_LocalizationText;
        [UIFieldInit("propertyAddText")]
        public UnityEngine.UI.Outline propertyAddText_Outline;
        
        public Action<int,int> OnSelect;
        public int BuffId { get; private set; }
        public int BuffPos { get; private set; }
        public int CardId { get; private set; }
        protected override void OnAwake()
        {
            BgImage_ButtonEx.onClick.Add(OnClickSelect);
        }
        
        protected override void OnShow()
        {
            SelectImage.gameObject.SetActiveEx(false);
        }
        
        private void OnClickSelect()
        {
            OnSelect?.Invoke(CardId,BuffPos);;
        }

        public void SetSelect(bool isSel)
        {
            SelectImage.gameObject.SetActiveEx(isSel);
        }
        
        public void SetData(int cardId,int buffPos)
        {
            CardId = cardId;
            BuffPos = buffPos;
            
            var card = LogicConfigManager.Instance.TrainingLuck_id[CardId];
            if (card == null)
            {
                Debug.LogError("TrainingLuck not found id=" + cardId);
                return;
            }

            Icon.SetSprite(card.icon);
            if (card.buff == 0)
            {
                propertyText.text = GameDocument.Instance.StrLib[card.desc];
                petType.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_all);
                propertyAddText_LocalizationText.gameObject.SetActiveEx(false);
                return;
            }
            BuffId = card.buff;
            
            var buffCfg = LogicConfigManager.Instance.BuffDisplayCfg_id[BuffId]; 
            if (buffCfg==null)
            {
                Debug.LogError("BuffDisplayCfg not found id=" + BuffId);
                return;
            }

            propertyText.text = card.desc > 0 ? GameDocument.Instance.StrLib[card.desc] : buffCfg.GetBuffDesc();
            petType.SetSprite(buffCfg.iconbottom);
            propertyAddText_LocalizationText.text = TrainingUtil.GetAttBuff(BuffId);
        }
    }
}