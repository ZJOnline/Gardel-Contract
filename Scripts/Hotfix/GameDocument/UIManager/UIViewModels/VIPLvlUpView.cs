using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("VIPLvlUpView", EnumUIType.Window)]
    public partial class VIPLvlUpView : UIViewModelBase
    {
        public void SetLvl(int level)
        {
            Level_LocalizationText.text = level.ToString();
        }
    }
}
