using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("InsufficientLevelView", EnumUIType.Window)]
    public partial class InsufficientLevelView : UIViewModelBase
    {
        protected override void OnAwake()
        {

        }

        protected override void OnClickMask()
        {
            Hide();
        }
        public void SetData(int level )
        {
            var infos = GameDocument.Instance.TargetManager.FindByItem((int)RewardTypeEnum.RteExp, 0);
            Gird_UIControlPool.UpdateList<InsufficientInfo, InsufficientLevelItem>(infos);
            LevelTip.text = string.Format(GameDocument.Instance.StrLib[920],level.ColoredByUse(ByUseColor.Sufficient));
        }
    }
}
