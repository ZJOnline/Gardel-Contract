using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("WorldMapPassView", EnumUIType.Window)]
    public partial class WorldMapPassView : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetData(int OldChapter, int newChapter)
        {
            var newConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(newChapter);
            var oldConfig = GameDocument.Instance.MainLineManager.GetConfigByMainLineMissionId(OldChapter);
            if (newConfig!=null&&oldConfig!=null&&newConfig.maptype != oldConfig.maptype)
            {
                Title_Text.text = string.Format(GameDocument.Instance.StrLib[728], GameDocument.Instance.StrLib[oldConfig.title]);

                Desc_Text.text = CommonTools.GetMainlineMissionMapTypeName(newConfig.maptype);
            }

        }
        protected override void OnClickMask()
        {
            Hide();
        }
    }
}
