using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FightBarrageControl : UIControllerBase
    {
        [UIFieldInit("TextBtn")]
        public CImage TextBtn_Image;
        [UIFieldInit("TextBtn")]
        public ButtonEx TextBtn_ButtonEx;
        [UIFieldInit("TextBtn")]
        public ETHotfix.CDButtonControl TextBtn_CDButtonControl;
        [UIFieldInit("EmojiBtn")]
        public CImage EmojiBtn_Image;
        [UIFieldInit("EmojiBtn")]
        public ButtonEx EmojiBtn_ButtonEx;
        [UIFieldInit("EmojiBtn")]
        public ETHotfix.CDButtonControl EmojiBtn_CDButtonControl;
        [UIFieldInit("Chatemo")]
        public ETHotfix.ChatemoController Chatemo;
        [UIFieldInit("TextLayout")]
        public UnityEngine.UI.GridLayoutGroup TextLayout_GridLayoutGroup;
        [UIFieldInit("TextLayout")]
        public ETHotfix.UIControlPool TextLayout_UIControlPool;
        [UIFieldInit("bg")]
        public SimpleRaycast bg_SimpleRaycast;
        [UIFieldInit("bg")]
        public ButtonEx bg_ButtonEx;





        protected override void OnAwake()
        {
            TextBtn_ButtonEx.onClick.Add(OnText);
            EmojiBtn_ButtonEx.onClick.Add(OnEmoji);
            bg_ButtonEx.onClick.Add(OnClickMask);
            Chatemo.ClickEmoAction += OnClickEmoAction;
            TextLayout_UIControlPool.UpdateList<int, FightBarrageControl_TextBarrageBtn>(GameDocument.Instance.GameConfig.fightbarrage, (s) => s.ChoesAction += OnChoesText);
            EmojiBtn_CDButtonControl.EnableCd = false;
            TextBtn_CDButtonControl.EnableCd = false;
        }

        private void OnChoesText(int strId)
        {
            GameDocument.Instance.FightManager.SendBattleBulletCha(1, strId);
            //EventManager.Dispatch(HotfixEventId.BarrageMsgReceived, new BarrageMsgData(GameDocument.Instance.StrLib[strId], true));
            TextLayout_UIControlPool.Hide();
            TextBtn_CDButtonControl.StartCd();
            bg_ButtonEx.gameObject.SetActive(false);
        }

        private void OnClickMask()
        {
            TextLayout_UIControlPool.Hide();
            Chatemo.Hide();
            bg_ButtonEx.gameObject.SetActive(false);
        }

        private void OnClickEmoAction(string obj)   
        {
            GameDocument.Instance.FightManager.SendBattleBulletCha(2, 0, obj);
            Chatemo.Hide();
            EmojiBtn_CDButtonControl.StartCd();
            bg_ButtonEx.gameObject.SetActive(false);
        }

        private void OnEmoji()
        {
            Chatemo.Show();
            TextLayout_UIControlPool.Hide();
            bg_ButtonEx.gameObject.SetActive(true);
        }

        private void OnText()
        {
            Chatemo.Hide();
            TextLayout_UIControlPool.Show();
            bg_ButtonEx.gameObject.SetActive(true);
        }

        protected override void OnShow()
        {
            Chatemo.Hide();
            TextLayout_UIControlPool.Hide();
            bg_ButtonEx.gameObject.SetActive(false);
        }
    }
}