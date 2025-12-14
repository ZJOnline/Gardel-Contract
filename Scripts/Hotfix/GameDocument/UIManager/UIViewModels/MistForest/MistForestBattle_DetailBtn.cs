using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using Excel;
using System;

namespace ETHotfix
{
    public class MistForestBattle_DetailBtn : UIControllerBase
    {
        public static MistForestBattle_DetailBtn Instance { get; private set; }

        [UIFieldInit("queryBtn")]
        public Button queryBtn;
        [UIFieldInit("queryBtn")]
        public IntroImageParam param;

        protected override void OnAwake()
        {
            queryBtn.onClick.Add(OnClick);
        }

        protected override void OnShow()
        {
            Instance = this;
        }

        protected override void OnHide()
        {
            Instance = null;
        }

        public void OnClick()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<NewbeeIntroImage>();
            view.SetImage(param.ImageNams.ToArray());
            view.SetOpenResource(VisualRoot);
        }
    }
}
