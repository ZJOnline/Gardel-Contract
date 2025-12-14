using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class ActivityDetailBtnControl : UIControllerBase
    {
        [UIFieldInit("button")]
        ButtonEx button;
        string details;
        protected override void OnAwake()
        {
            button.onClick.Add(OnDetails);
        }

        private void OnDetails()
        {
            GameDocument.Instance.UIManager.ShowUI<HelpTipView>().ShowView(details);
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetDetail(Activity activity)
        {
            details = activity.ActivityDetails;
            if (string.IsNullOrEmpty(details))
            {
                Hide();
            }
            else {
                Show();
            }
        }
    }
}