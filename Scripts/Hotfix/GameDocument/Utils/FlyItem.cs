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
    public partial class FlyItem : UIControllerBase
    {
        [UIFieldInit("Text")]
        private Text Text;
        [UIFieldInit("jiantou")]
        private Image jiantou;
        [UIFieldInit("canvasGroup")]
        public CanvasGroup canvasGroup;
        protected override void OnAwake()
        {
            base.OnAwake();
        }
        protected override void OnShow()
        {
            base.OnShow();
        }
        public void SetText(string content)
        {
            Text.text = content;
        }
        public void SetAlpah()
        {

        }
    }
}