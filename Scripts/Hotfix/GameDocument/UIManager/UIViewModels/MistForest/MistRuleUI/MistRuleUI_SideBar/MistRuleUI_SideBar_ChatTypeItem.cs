using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;

namespace ETHotfix
{
    public enum ChatTypeEnum
    {
        All,
        Team,
    }

    public class MistRuleUI_SideBar_ChatTypeItem : UIControllerBase
    {
        [UISerializable]
        public ChatTypeEnum chatTypeEnum;

        [UIFieldInit("ChatTypeBtn")]
        public UnityEngine.UI.Image ChatTypeBtn_Image;
        [UIFieldInit("ChatTypeBtn")]
        public ButtonEx ChatTypeBtn_ButtonEx;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;

        public Action<ChatTypeEnum,bool> action;
        protected override void OnAwake()
        {
            ChatTypeBtn_ButtonEx.onClick.Add(() =>
            {
               gameObject.transform.SetAsLastSibling();
               action?.Invoke(chatTypeEnum,true);
            });
        }

        protected override void OnShow()
        {
        
        }

        protected override void OnHide()
        {

        }

    }
}
