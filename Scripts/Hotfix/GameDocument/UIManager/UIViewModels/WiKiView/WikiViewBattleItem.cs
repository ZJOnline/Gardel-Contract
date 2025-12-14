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
    public class WikiViewBattleItem : UIControllerBase, ILoopListResizableItem<PetBattleWikiCfg>
    {

        [UIFieldInit("Item")]
        public UnityEngine.GameObject Item;
        [UIFieldInit("Item")]
        public RectTransform ItemRect;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.GridLayoutGroup Grid_GridLayoutGroup;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.ContentSizeFitter Grid_ContentSizeFitter;
        [UIFieldInit("Grid")]
        public ETHotfix.UIControlPool Grid_UIControlPool;
        [UIFieldInit("BgImage")]
        public UnityEngine.UI.Image BgImage;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;
        [UIFieldInit("Name1")]
        public UnityEngine.UI.Text Name1;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc;

        public event Action OnSizeChanged;

        public void SetData(PetBattleWikiCfg data)
        {

            Name.text = GameDocument.Instance.StrLib[data.showlevelname];
            //Name1.text= GameDocument.Instance.StrLib[data.effectname];
            Desc.text= GameDocument.Instance.StrLib[data.tip];

            List<IBasePet> basePets = new List<IBasePet>();
            foreach (var item in data.needpet)
            {
                basePets.Add(new BasePet( ) {  Id=item[0], Rarity=item[1] });
            }
            Grid_UIControlPool.UpdateList<IBasePet, WikiViewBattlePetItem>(basePets);
            //强制刷新算图片宽度
            Canvas.ForceUpdateCanvases();
            ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, BgImage.rectTransform.rect.height);
            //if (data.needpet.Count>8)
            //{
            //    ItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 245f);
            //}
            OnSizeChanged?.Invoke();
        }

        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {
        }
    }
}
