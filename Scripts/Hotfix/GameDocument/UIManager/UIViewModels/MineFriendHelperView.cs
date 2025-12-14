using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using SuperScrollView;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("MineFriendHelperView", EnumUIType.Window)]
    public partial class MineFriendHelperView : UIViewModelBase, IUIUpdator
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        public void OnUpdate()
        {
            bool isUsingForm = GameDocument.Instance.MinecraftManager.FriendHelper.IsUsingForm;
            HelperFormListView_LoopListView.gameObject.SetActive(!isUsingForm);
            UsingFormNode.gameObject.SetActive(isUsingForm);
            TitleTxt_LocalizationText.text = GameDocument.Instance.StrLib[isUsingForm ? 2125 : 2124];
        }
    }
}
