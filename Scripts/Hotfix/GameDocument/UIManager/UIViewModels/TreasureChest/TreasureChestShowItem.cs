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
    public partial class TreasureChestShowItem : UIControllerBase, IUIPool<TreasureChestShowItemData>
    {
        [UIFieldInit("Tip")]
        public UnityEngine.UI.Image Tip;
        [UIFieldInit("TipText")]
        public UnityEngine.UI.Text TipText;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Num")]
        public GameClass.UI.LocalizationText Num_LocalizationText;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;

        public void PoolSetData(TreasureChestShowItemData data)
        {
            switch (data.Tag)
            {
                case TreasureChestTag.None:
                    Tip.gameObject.SetActive(false);
                    break;
                case TreasureChestTag.Must:
                    Tip.gameObject.SetActive(false);
                    //TipText.text = GameDocument.Instance.StrLib[1768];
                    break;
                case TreasureChestTag.Random:
                    Tip.gameObject.SetActive(true);
                    TipText.text = GameDocument.Instance.StrLib[1769];
                    break;
            }
            CommItem_CommItem.SetData(data.RewardView);
            CommItem_CommItem.RewardViewFloatInvoker.SetTreasure(false);//宝箱中的物品不能再次点开
            if (data.Max == 0 && data.Min == 0)
            {
                Num_LocalizationText.gameObject.SetActive(false);
            }
            else
            {
                Num_LocalizationText.gameObject.SetActive(true);
                if (data.Min == data.Max)
                {
                    if (data.RewardView.Type == RewardTypeEnum.RtePet && data.Min <= 1)
                    {
                        Num_LocalizationText.gameObject.SetActive(false);
                    }
                    else
                    {
                        Num_LocalizationText.text = data.Min.ToKMString();
                    }
                }
                else
                {
                    Num_LocalizationText.text = data.Min.ToKMString() + "~" + data.Max.ToKMString();
                }
            }
        }
    }
}