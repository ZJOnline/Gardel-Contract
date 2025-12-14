using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("TrainingOpenView", EnumUIType.Window)]
    public partial class TrainingOpenView : UIViewModelBase
    {
        GPCommon.Timer timer;

        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(Hide);
            Btn_go.onClick.Add(OnGo);
        }

        protected override void OnShow()
        {
            int mapid = GameDocument.Instance.TrainingManager.OpenIn;
            TextOpen_LocalizationTextEx.text = string.Format(GameDocument.Instance.StrLib[16013]/*"µÚ<size=29><color=#FFC17F>{0}</color></size>²ãÒÑ¿ªÆô£¡"*/, mapid);
            var info = GameDocument.Instance.TrainingManager.GetOpenInfo(mapid);
            var ts = info.EndDateTime - CommonTools.ServerTime;
            TextTime_LocalizationTextEx.text = GameDocument.Instance.StrLib[9451] + "<color=#1FFE2F>" + ts.ToAutoHMS() + "</color>";
            timer?.TryKill();
            timer = GPCommon.Timer.EndlessRepeat(1, () =>
            {
                ts = info.EndDateTime - CommonTools.ServerTime;
                TextTime_LocalizationTextEx.text = GameDocument.Instance.StrLib[9451] + "<color=#1FFE2F>" + ts.ToAutoHMS() + "</color>";
            });
        }

        private void OnGo()
        {
            GameDocument.Instance.TrainingManager.EnterView();
            // GameDocument.Instance.UIManager.ShowUI<TrainingView>().SetOpenMapId(GameDocument.Instance.TrainingManager.OpenIn);
            Hide();
        }

        protected override void OnHide()
        {
            timer?.TryKill();
        }
    }
}
