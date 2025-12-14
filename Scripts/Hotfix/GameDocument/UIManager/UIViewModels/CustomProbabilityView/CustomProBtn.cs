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
    public partial class CustomProBtn : UIControllerBase
    {
        [UIFieldInit("button")]
        public UnityEngine.UI.Image button_Image;
        [UIFieldInit("button")]
        public ButtonEx button_ButtonEx;



        protected override void OnAwake()
        {
            button_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<CustomProbabilityView>();
        }

    }
}