using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix
{
    [UIViewModel("BondageRestraintView", EnumUIType.Window)]
    public class BondageRestraintView : UIViewModelBase
    {

        protected override void OnClickMask()
        {
            Hide();
        }
    }


}
