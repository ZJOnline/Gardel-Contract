using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GameClass.UI;

namespace ETHotfix
{
    public class BoxWheelView_BonusItem : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("image")]
        public LocalizationImage image;

        public void SetData(BoxBonusItem dataContext)
        {
            CommItem_CommItem.SetData(dataContext.Bonus);
            switch (dataContext.PoolType)
            {
                case ItemRarityEnum.IreR: image.SetSprite(UISpriteLoader.BoxWheelView._mh_xiyou, true); image.color = Color.white; break;
                case ItemRarityEnum.IreSr: image.SetSprite(UISpriteLoader.BoxWheelView._mh_chaoxiyou, true); image.color = Color.white; break;
                default: image.color = Color.clear; break;
            }
        }
    }
}
