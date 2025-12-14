using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("MineGradeView", EnumUIType.Window)]
    public partial class MineGradeView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(Hide);
        }
    }
}
