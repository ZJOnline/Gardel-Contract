using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class WikiViewPowerItem : UIControllerBase, ILoopListItem<PetPowerWikiCfg>
    {
        [UIFieldInit("Item")]
        public UnityEngine.GameObject Item;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.ContentSizeFitter Grid_ContentSizeFitter;
        [UIFieldInit("Grid")]
        public ETHotfix.UIControlPool Grid_UIControlPool;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.HorizontalLayoutGroup Grid_HorizontalLayoutGroup;
        [UIFieldInit("BgImage")]
        public UnityEngine.UI.Image BgImage;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Name1")]
        public UnityEngine.UI.Text Name1;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon;


        public void SetData(PetPowerWikiCfg data)
        {
            Icon.SetSprite(data.icon);
            Name.text = GameDocument.Instance.StrLib[data.name];
            Desc.text = GameDocument.Instance.StrLib[data.effectname];
            Grid_UIControlPool.UpdateList<int,TargetResItem>(data.drops);
        }

        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {

        }
    }
}
