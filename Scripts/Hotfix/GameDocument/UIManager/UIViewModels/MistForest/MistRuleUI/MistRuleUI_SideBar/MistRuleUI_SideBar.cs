using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GameClass;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;
using ETHotfix.GameManager;
using SuperScrollView;
using Excel;
using System.Linq;
using System;
using Coffee.UIExtensions;

namespace ETHotfix
{
    public class MistForestBattle_SideBar : UIControllerBase
    {
        [UIFieldInit("ContentRegion")]
        public RectTransform ContentRegion;
        [UIFieldInit("SwitchOffButton")]
        public Button SwitchCloseButton;
        [UIFieldInit("arrow")]
        public UIFlip CloseButtonFlip;

        [UIFieldInit("EmojiPage")]
        public LoopListView EmojiPage;
        [UIFieldInit("TeamNode")]
        public MistRuleUI_SideBar_TeamNode TeamNode;


        [UIFieldInit("toggle_PlayerList")]
        public UnityEngine.UI.Toggle toggle_PlayerList_Toggle;

        [UIFieldInit("toggle_Emoji")]
        public UnityEngine.UI.Toggle toggle_Emoji_Toggle;

        [UIFieldInit("toggle_Chat")]
        public UnityEngine.UI.Toggle toggle_Chat_Toggle;

        private TweenerCore<float, float, FloatOptions> dotweenAni;

        public bool IsOpen { get; private set; }

        protected override void OnAwake()
        {
            SwitchCloseButton.onClick.Add(OnSwitchButtonClick);

            List<MistEmojiConfig> emojis = new List<MistEmojiConfig>();
            foreach (MistEmojiConfig emojiRes in GameDocument.Instance.ExcelLoader.GetExcelData<MistEmojiConfig>())
            {
                emojis.Add(emojiRes);
            }
            EmojiPage.UpdateList<MistEmojiConfig, MistRuleUI_SideBar_EmojiItem>(this, emojis);
        }

        private void OnSwitchButtonClick()
        {
            if (IsOpen) SwitchClose();
            else SwitchOpen();
        }



        protected override void OnShow()
        {
            SwitchClose();

            if (GameDocument.Instance.MistBattleManager.CurrentMapRule == ETModel.Proto.EnumMistRuleKind.EmrkMaze||
                GameDocument.Instance.MistBattleManager.CurrentMapRule == ETModel.Proto.EnumMistRuleKind.EmrkGhostBuster)
            {
                toggle_PlayerList_Toggle.gameObject.SetActive(false);
                TeamNode.gameObject.SetActive(false);
                toggle_Emoji_Toggle.isOn = true;
                toggle_Chat_Toggle.isOn = false;
            }
            else
            {
                toggle_PlayerList_Toggle.isOn = true;
                toggle_PlayerList_Toggle.gameObject.SetActive(true);
                TeamNode.gameObject.SetActive(true);
                toggle_Emoji_Toggle.isOn = false;
                toggle_Chat_Toggle.isOn = false;
            }
    
        }

        void SwitchOpen()
        {
            IsOpen = true;

            dotweenAni?.Kill();

            dotweenAni = ILDotween.To(
                () => ContentRegion.localPosition.x,
                (x) => ContentRegion.localPosition = new Vector3(
                    x,
                    ContentRegion.localPosition.y,
                    ContentRegion.localPosition.z),
                -ContentRegion.sizeDelta.x,
                0.2f
                ).SetEase(Ease.OutQuart);

            CloseButtonFlip.horizontal = true;
        }

        void SwitchClose()
        {
            IsOpen = false;

            dotweenAni?.Kill();

            dotweenAni = ILDotween.To(
                () => ContentRegion.localPosition.x,
                (x) => ContentRegion.localPosition = new Vector3(
                    x,
                    ContentRegion.localPosition.y,
                    ContentRegion.localPosition.z),
                0,
                0.2f
                ).SetEase(Ease.InQuart);

            CloseButtonFlip.horizontal = false;
        }

        protected override void OnDispose()
        {
            SwitchCloseButton.onClick.RemoveAllListeners();
        }
    }
}

