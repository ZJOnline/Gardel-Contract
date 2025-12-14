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
    [UIViewModel("GetTitleMessageBox", EnumUIType.Window)]
    public partial class GetTitleMessageBox : UIViewModelBase
    {
        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(Hide);
            CancelBtn_ButtonEx.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ModifyAvatar>().SetType(MofifyAvatarType.Title);
                Hide();
            });
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(int id)
        {
            NewTitleMark.SetInfo(id);
        }     
    }
}