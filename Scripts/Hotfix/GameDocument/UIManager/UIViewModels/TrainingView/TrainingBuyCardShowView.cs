using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("TrainingBuyCardShowView", EnumUIType.Window)]
    public partial class TrainingBuyCardShowView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            ButtonGet_ButtonEx.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            Mask.EnableRaycast = false;
        }

        public void Init(List<int> cardids)
        {
            ItemParent_UIControlPool.UpdateList<int, TrainingWishCardItem>(cardids,(item)=>
            {
                item.PlayEnterAnim();
            });
        }
    }
}
