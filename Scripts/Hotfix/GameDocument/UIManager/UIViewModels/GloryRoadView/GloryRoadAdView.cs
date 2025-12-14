using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
namespace ETHotfix
{
    [UIViewModel("GloryRoadAdView", EnumUIType.Window)]
    public partial class GloryRoadAdView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            BtnLookSee.onClick.Add(() =>
            {
                GloryRoadView.ShowView();

                OnClickMask();
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.GloryRoadManager.SetAdShowFlag();
            var nextOpenTime = CommonTools.TimestampToDateTime(GameDocument.Instance.GloryRoadManager.NextOpenTime);
            var timeSpan = nextOpenTime - CommonTools.ServerTime;

            if (timeSpan.TotalSeconds>0)
            {
                RemainTimeCounter_RemainTimeCounter.gameObject.SetActiveEx(true);
                LocalText.text = GameDocument.Instance.StrLib[3934];
                var EndTime = CommonTools.TimestampToDateTime(GameDocument.Instance.GloryRoadManager.CurrentSchedule.StartTime);
                RemainTimeCounter_RemainTimeCounter.StartCount(EndTime - CommonTools.ServerTime);
            }
            else
            {
                LocalText.text = GameDocument.Instance.StrLib[9212];
                RemainTimeCounter_RemainTimeCounter.gameObject.SetActiveEx(false);
            }
           
        }
    }
}
