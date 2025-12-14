using ETHotfix;
using ETHotfix.GameManager;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
namespace ETHotfix
{
    [UIViewModel("AnnouncementView", EnumUIType.Window)]
    public partial class AnnouncementView : UIViewModelBase
    {
        private Notice curNotice;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add((()=> { Hide(); }));
        }

        protected override void OnShow()
        {
        }

        public void SetData(Notice notice)
        {
            curNotice = notice;
            int index = StrLib.ConvertLanguageToPlatformLanguage(GameDocument.Instance.GameLanguage);
            if (index >=0&& index<notice.noticeCont.Count)
            {
                AnnouncementText.text = notice.noticeCont[index];
                AnnouncementTitle.text = notice.noticeTitle[index];
            }
         
        }

        protected override void OnHide()
        {
            GameDocument.Instance.LoginManager.RemovNotice(curNotice);
        }
    }
}

