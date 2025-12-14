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
    public partial class TreasureChestInfoItem : UIControllerBase
    {
        [UIFieldInit("titleTxt")]
        public GameClass.UI.LocalizationText titleTxt;
        [UIFieldInit("grid")]
        public UnityEngine.UI.GridLayoutGroup grid_GridLayoutGroup;
        [UIFieldInit("grid")]
        public ETHotfix.UIControlPool grid_UIControlPool;
        [UIFieldInit("grid")]
        public UnityEngine.UI.ContentSizeFitter grid_ContentSizeFitter;
        [UIFieldInit("chooesTip")]
        public GameObject chooesTip;
        [UIFieldInit("lockTip")]
        public GameClass.UI.LocalizationText lockTip_LocalizationText;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView;
        const int strlId = 1770;

        protected override void OnAwake()
        {
            //将等级解锁提示放入到了标题中
            if (lockTip_LocalizationText != null)
                lockTip_LocalizationText.gameObject.SetActive(false);
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetData(bool IsChooesAward, List<TreasureChestShowItemData> list, int needUseLvl, string title)
        {
            if (ScrollView != null)
                ScrollView.verticalNormalizedPosition = 1;
            chooesTip.gameObject.SetActive(IsChooesAward);
            grid_UIControlPool.UpdateList<TreasureChestShowItemData, TreasureChestShowItem>(list);

            if (titleTxt != null)
            {
                if (string.IsNullOrEmpty(title))
                {
                    title = GameDocument.Instance.StrLib[strlId];
                }
                if (needUseLvl > 0)
                {
                    string colorFromat = needUseLvl > GameDocument.Instance.PlayerManager.PlayerLv ? ColorStringUtil.redFromat : ColorStringUtil.greenFromat;
                    title += string.Format(GameDocument.Instance.StrLib[1793], needUseLvl).SetColorByForamt(colorFromat);
                }
                titleTxt.text = title;
            }

        }
    }
}