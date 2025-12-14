using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class TheWarStationBuffItem : UIControllerBase, IUIPool<TheWarStationBuffItem.BuffData>
    {
        [UIFieldInit("Icon")]
        public CImage Icon_Image;
        [UIFieldInit("Des")]
        public UnityEngine.UI.Text Des;

        public void PoolSetData(BuffData data)
        {
            switch (data.RaceType)
            {
                case PetType.Abyss: Icon_Image.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_shenyuan2); break;
                case PetType.All: Icon_Image.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_all); break;
                case PetType.Hell: Icon_Image.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_diyu2); break;
                case PetType.Nature: Icon_Image.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_ziran2); break;
                case PetType.Wild: Icon_Image.SetSprite(UISpriteLoader.UIBase2._common_icon_zhiye_manhuang2); break;
            }
            Des.text = string.Format(GameDocument.Instance.StrLib[data.BuffDesStr], data.PlusValue.KiloPerToPercentFormatString());
        }

        public struct BuffData
        {
            public PetType RaceType;
            public int PlusValue;
            public int BuffDesStr;
        }
    }
}
