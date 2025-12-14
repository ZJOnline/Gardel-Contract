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
    public partial class DrawProbabilityItem : UIControllerBase, IUIPool<List<int>>
    {
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon_Image;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;


        public void PoolSetData(List<int> data)
        {
            int rarity = data[0];
            int number = data[1];
            Icon_Image.SetSprite(rarity.GetQualityDiamonIcon());
            Name.text = GetNameByRarity(rarity);
            Number.text = number + "%";
        }
        public string GetNameByRarity(int rarity)
        {
            switch (rarity)
            {
                case 2:
                    return GameDocument.Instance.StrLib[1621];//优秀魔灵
                case 3:
                    return GameDocument.Instance.StrLib[1221];//精良魔灵
                case 4:
                    return GameDocument.Instance.StrLib[1222];//稀有魔灵
                case 5:
                    return GameDocument.Instance.StrLib[1223];//稀有魔灵
                case 6:
                    return GameDocument.Instance.StrLib[1224];//传说魔灵
                case 7:
                    return GameDocument.Instance.StrLib[9607];//上古魔灵

            }
            return string.Empty;
        }
    }
}