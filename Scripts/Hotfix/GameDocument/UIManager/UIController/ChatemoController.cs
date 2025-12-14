using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class ChatemoController : UIControllerBase
    {
        [UIFieldInit("EmoScrollView")]
        public SuperScrollView.LoopListView EmoScrollView_LoopListView;
        List<string> emoStr = new List<string>();

        public Action<string> ClickEmoAction;
        protected override void OnAwake()
        {
            foreach (var item in GameDocument.Instance.ChatManager.GetAllEmojiConfig())
            {
                emoStr.Add(item.emojires);
            }
        }

        protected override void OnShow()
        {
            EmoInit();
        }

        private void EmoInit()
        {
            EmoScrollView_LoopListView.UpdateList<string, EmoItem>(this, emoStr, (item) =>
            {
                item.ClickAction = EmoItemClick;
            });

        }

        private void EmoItemClick(string name)
        {
            // InputField_InputField.text = InputField_InputField.text + $"::{name}::";
            //gameObject.SetActive(!gameObject.activeSelf);
            //GameDocument.Instance.ChatManager.SendMessageWorld($"::{name}::", () => { emo.gameObject.SetActive(!emo.gameObject.activeSelf); });
            ClickEmoAction?.Invoke(name);
        }

    }
}
