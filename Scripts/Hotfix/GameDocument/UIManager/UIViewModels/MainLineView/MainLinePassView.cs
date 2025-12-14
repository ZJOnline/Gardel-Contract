using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ETHotfix
{
    [UIViewModel("MainLinePassView", EnumUIType.Window)]
    public partial class MainLinePassView : UIViewModelBase
    {
        protected override void OnClickMask()
        {
            Hide();
        }
    }

}
