using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("CrazyDuelMyTeamView", EnumUIType.Window)]
    public partial class CrazyDuelMyTeamView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(()=> 
            {
                Hide();
            });
        }

        protected override void OnShow()
        {
        }
    }
}
