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
    public partial class OtherPetTitleNode : UIControllerBase
    {
        [UIFieldInit("property")]
        public ETHotfix.UIControlPool property_UIControlPool;
        [UIFieldInit("property")]
        public UnityEngine.UI.GridLayoutGroup property_GridLayoutGroup;
        [UIFieldInit("artifacts")]
        public UnityEngine.UI.GridLayoutGroup artifacts_GridLayoutGroup;
        [UIFieldInit("artifacts")]
        public ETHotfix.UIControlPool artifacts_UIControlPool;
        [UIFieldInit("artifacts")]
        public UnityEngine.UI.ContentSizeFitter artifacts_ContentSizeFitter;
        [UIFieldInit("artifacts")]
        public UnityEngine.UI.LayoutElement artifacts_LayoutElement;
        [UIFieldInit("NoItemTip")]
        public ETHotfix.NoItemTip NoItemTip;
        [UIFieldInit("needTitleNode")]
        public UnityEngine.GameObject needTitleNode;

        List<Vector2Int> sumPropertyList = new List<Vector2Int>();

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetTitles(List<int> titles)
        {
            if (titles != null && titles.Count > 0)
            {
                needTitleNode.SetActive(true);
                NoItemTip.Hide();
                var list = GameDocument.Instance.TitleManager.GetTitlesProperty(titles, sumPropertyList);
                artifacts_UIControlPool.UpdateList<int, NewTitleMark>(titles);
                property_UIControlPool.UpdateList<Vector2Int, PropertyItem>(list);
            }
            else
            {
                needTitleNode.SetActive(false);
                NoItemTip.Show();
            }
        }
    }
}