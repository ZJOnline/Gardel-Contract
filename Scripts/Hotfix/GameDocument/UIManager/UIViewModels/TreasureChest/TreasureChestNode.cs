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
    public partial class TreasureChestNode : UIControllerBase
    {
        [UIFieldInit("smallChest")]
        public UnityEngine.UI.VerticalLayoutGroup smallChest_VerticalLayoutGroup;
        [UIFieldInit("smallChest")]
        public UnityEngine.UI.ContentSizeFitter smallChest_ContentSizeFitter;
        [UIFieldInit("smallChest")]
        public CImage smallChest_Image;
        [UIFieldInit("smallChest")]
        public ETHotfix.TreasureChestInfoItem smallChest_TreasureChestInfoItem;
        [UIFieldInit("largeChest")]
        public CImage largeChest_Image;
        [UIFieldInit("largeChest")]
        public UnityEngine.UI.VerticalLayoutGroup largeChest_VerticalLayoutGroup;
        [UIFieldInit("largeChest")]
        public ETHotfix.TreasureChestInfoItem largeChest_TreasureChestInfoItem;
        [UIFieldInit("largeChest")]
        public UnityEngine.UI.ContentSizeFitter largeChest_ContentSizeFitter;

        public int maxCount = 6;
        public RectTransform SetData(int id)
        {
            var item = GameDocument.Instance.BagManager.GetTreasureChestItem(id);
            if (item == null)
            {
                Debug.LogError($"id:{id} 不是宝箱");
                return smallChest_TreasureChestInfoItem.gameObject.transform as RectTransform;
            }
            else
            {
                List<TreasureChestShowItemData> list = item.GetShowAwards();

                if (list.Count > maxCount)
                {
                    smallChest_TreasureChestInfoItem.Hide();
                    largeChest_TreasureChestInfoItem.Show();
                    largeChest_TreasureChestInfoItem.SetData(item.IsChooesAward, list, item.item.useneedlv, GameDocument.Instance.StrLib[item.title]);
                    return largeChest_TreasureChestInfoItem.gameObject.transform as RectTransform;
                }
                else
                {
                    smallChest_TreasureChestInfoItem.Show();
                    largeChest_TreasureChestInfoItem.Hide();
                    smallChest_TreasureChestInfoItem.SetData(item.IsChooesAward, list, item.item.useneedlv, GameDocument.Instance.StrLib[item.title]);
                    return smallChest_TreasureChestInfoItem.gameObject.transform as RectTransform;
                }
            }
        }
        public RectTransform SetData(List<TreasureChestShowItemData> list, int useneedlv, string title)
        {
            if (list.Count > maxCount)
            {
                smallChest_TreasureChestInfoItem.Hide();
                largeChest_TreasureChestInfoItem.Show();
                largeChest_TreasureChestInfoItem.SetData(false, list, useneedlv, title);
                return largeChest_TreasureChestInfoItem.gameObject.transform as RectTransform;
            }
            else
            {
                smallChest_TreasureChestInfoItem.Show();
                largeChest_TreasureChestInfoItem.Hide();
                smallChest_TreasureChestInfoItem.SetData(false, list, useneedlv, title);
                return smallChest_TreasureChestInfoItem.gameObject.transform as RectTransform;
            }
        }
    }
}