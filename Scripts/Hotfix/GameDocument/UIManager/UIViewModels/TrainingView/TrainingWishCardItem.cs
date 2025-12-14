using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass.UI;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class TrainingWishCardItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("petType")]
        public CImage petType;
        [UIFieldInit("Icon")]
        public GameClass.UI.LocalizationImage Icon;
        [UIFieldInit("SelectImage")]
        public UnityEngine.GameObject SelectImage;
        [UIFieldInit("BgImage")]
        public CImage BgImage_Image;
        [UIFieldInit("BgImage")]
        public ButtonEx BgImage_ButtonEx;
        [UIFieldInit("ani")]
        public UnityEngine.Animation ani;
        [UIFieldInit("NameText")]
        public GameClass.UI.LocalizationText NameText_LocalizationText;
        [UIFieldInit("NameText")]
        public UnityEngine.UI.Outline NameText_Outline;
        [UIFieldInit("DescText")]
        public GameClass.UI.LocalizationText DescText;
        [UIFieldInit("Bg_di")]
        public CImage Bg_di_Image;
        [UIFieldInit("Bg_di")]
        public ButtonEx Bg_di_ButtonEx;
        [UIFieldInit("NameBg")]
        public CImage NameBg;
        [UIFieldInit("Desc")]
        public CImage Desc;

        public Action<int,int> OnSelect;
        public int BuffId { get; private set; }
        public int BuffPos { get; private set; }
        public int CardId { get; private set; }

        private TrainingLuck wishCardCfg;
        private UIEffectObject selectEffect;
        private int lastEffectQuality = -1;
        private string lastCardEffectName;
        private UIEffectObject cardEffectVfx;

        protected override void OnAwake()
        {
            BgImage_ButtonEx.onClick.Add(OnClickSelect);
        }
        
        protected override void OnShow()
        {
            SelectImage.SetActiveEx(false);
        }
        
        private void OnClickSelect()
        {
            OnSelect?.Invoke(CardId,BuffPos);;
        }

        private void LoadCardVFX(string cardRes)
        {
            if (lastCardEffectName != cardRes)
            {
                lastCardEffectName = cardRes;
                if (cardEffectVfx != null)
                {
                    ReleaseUIEffect(cardEffectVfx);
                }                
                cardEffectVfx = CreateUIEffect(cardRes, BgImage_Image.transform);
            }
        }
        
        public void SetSelect(bool isSel)
        {
            if (isSel && lastEffectQuality != wishCardCfg.grade)
            {
                if (selectEffect != null)
                {
                    ReleaseUIEffect(selectEffect);
                }

                lastEffectQuality = wishCardCfg.grade;
                selectEffect = CreateUIEffect(wishCardCfg.GetSelectResVfx(), SelectImage.transform);
            }
            SelectImage.SetActiveEx(isSel);
        }

        public void SetData(int cardId, int buffPos)
        {
            CardId = cardId;
            BuffPos = buffPos;
            PoolSetData(cardId);
        }

        public void PlayEnterAnim()
        {
            ani.Play("ui_zhufuka_ani_001");
        }
        public void PoolSetData(int data)
        {
            wishCardCfg = LogicConfigManager.Instance.TrainingLuck_id[data];
            if (wishCardCfg == null)
            {
                Debug.LogError("TrainingLuck not found id=" + CardId);
                return;
            }
            
            NameText_LocalizationText.text = wishCardCfg.GetWishName().SetColorByForamt(wishCardCfg.GetCardTextColor());
            DescText.text = GameDocument.Instance.StrLib[wishCardCfg.desc].SetColorByForamt(wishCardCfg.GetCardTextColor());
            BgImage_Image.SetSprite(wishCardCfg.GetCardRes());
            Desc.SetSprite(wishCardCfg.GetCardRes_TextBg());


            if (!string.IsNullOrEmpty(wishCardCfg.speres))
            {
                LoadCardVFX(wishCardCfg.speres);
                NameBg.gameObject.SetActiveEx(true);
            }
            else if (cardEffectVfx != null)
            {
                ReleaseUIEffect(cardEffectVfx);
            }   

            if (!string.IsNullOrEmpty(wishCardCfg.icon))
            {
                NameBg.gameObject.SetActiveEx(false);
                Icon.gameObject.SetActiveEx(true);
                Icon.SetSprite(wishCardCfg.icon);                
            }else
                Icon.gameObject.SetActiveEx(false);
            
            Bg_di_Image.SetSprite(wishCardCfg.GetBgRes());
            CardId = data;
            
            if (wishCardCfg.buff == 0)
            {
                petType.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_all);
                return;
            }
            BuffId = wishCardCfg.buff;
            
            var buffCfg = LogicConfigManager.Instance.BuffCondition_id[BuffId];
            if (buffCfg == null)
            {
                petType.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_all);
                return;
            }
            petType.SetSprite(CommonTools.GetNotCornerTypeRes(buffCfg.pettype));
            
            // var buffCfg = LogicConfigManager.Instance.BuffDisplayCfg_id[BuffId]; 
            // if (buffCfg==null)
            // {
            //     Debug.LogError("BuffDisplayCfg not found id=" + BuffId);
            //     return;
            // }

            // propertyText.text = wishCardCfg.desc > 0 ? GameDocument.Instance.StrLib[wishCardCfg.desc] : buffCfg.GetBuffDesc();
            // petType.SetSprite(buffCfg.iconbottom);
            // propertyAddText_LocalizationText.text = TrainingUtil.GetAttBuff(BuffId);            
        }
    }
}