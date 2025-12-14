using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace ETHotfix
{
    public class StoneRiftSkillItem : UIControllerBase,IHeedCallUI
    {
        [UIFieldInit("StoneRiftSkillItem")]
        public CImage StoneRiftSkillItem_Image;
        [UIFieldInit("StoneRiftSkillItem")]
        public ButtonEx StoneRiftSkillItem_ButtonEx;
        [UIFieldInit("ImageSelect")]
        public CImage ImageSelect;
        [UIFieldInit("ImageBg")]
        public CImage ImageBg;
        [UIFieldInit("ImageProgress")]
        public CImage ImageProgress;
        [UIFieldInit("ImageIcon")]
        public CImage ImageIcon;
        [UIFieldInit("TextNum")]
        public GameClass.UI.LocalizationTextEx TextNum;
        [UIFieldInit("TextName")]
        public GameClass.UI.LocalizationTextEx TextName;

        private RectTransform m_Rect;
        public Vector2 anchorPos = Vector2.zero;

        public StoneRiftSkillInfo info { get; private set; }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.StoneRiftSkillFirstOne };

        public IPointerClickHandler InterableUI => StoneRiftSkillItem_ButtonEx;

        private Action<StoneRiftSkillItem> clickAction;

        protected override void OnAwake()
        {
            m_Rect = gameObject.transform as RectTransform;
            StoneRiftSkillItem_ButtonEx.onClick.Add(() =>
            {
                clickAction?.Invoke(this);
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.StoneRiftManager.action_OneSkill += OnUpdateSkill;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.StoneRiftManager.action_OneSkill -= OnUpdateSkill;
        }

        public void SetAnchorPos(float x, float y, bool first)
        {
            anchorPos.x = x;
            anchorPos.y = y;
            m_Rect.anchoredPosition = anchorPos;
            if (first)
            {
                StoneRiftSkillItem_Image.SetSprite(UISpriteLoader.StoneRiftSkillTree._kejishu_kuang_di02);
            }
            else
            {
                StoneRiftSkillItem_Image.SetSprite(UISpriteLoader.StoneRiftSkillTree._kejishu_kuang_di01);
            }
            StoneRiftSkillItem_Image.SetNativeSize();
        }

        public void SetData(StoneRiftSkillInfo _info, Action<StoneRiftSkillItem> _clickAction = null)
        {
            info = _info;
            clickAction = _clickAction;
            ImageIcon.SetSprite(info.config.res);
            ImageProgress.fillAmount = (float)info.CurLevel / info.MaxLevel;
            TextNum.text = $"(<color=#00FF54>{info.CurLevel}</color>/{info.MaxLevel})";
            TextName.text = GameDocument.Instance.StrLib[info.config.name];
            if (info.UnLock)
            {
                StoneRiftSkillItem_Image.Recovery();
                ImageBg.Recovery();
                ImageIcon.Recovery();
            }
            else
            {
                StoneRiftSkillItem_Image.SetUIGray();
                ImageBg.SetUIGray();
                ImageIcon.SetUIGray();
            }
        }

        public void SetSelect(bool select)
        {
            ImageSelect.gameObject.SetActive(select);
        }

        private void OnUpdateSkill(StoneRiftSkillInfo _info)
        {
            if(info?.Id == _info.Id)
            {
                SetData(_info, clickAction);
            }
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.StoneRiftSkillFirstOne)
            {
                return info.HasPrve == false;
            }
            return false;
        }
    }
}
