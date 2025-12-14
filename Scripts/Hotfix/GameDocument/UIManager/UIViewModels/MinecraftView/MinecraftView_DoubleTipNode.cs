using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class MinecraftView_DoubleTipNode : UIControllerBase
    {
        [UIFieldInit("Bg_Disactive")]
        public Image Bg_Disactive;
        [UIFieldInit("Bg_active")]
        public Image Bg_active;
        [UIFieldInit("RemainTime")]
        public Text RemainTime;

        private GPCommon.Timer updateTimer;

        protected override void OnShow()
        {
            if (updateTimer != null)
            {
                updateTimer.TryKill();
                updateTimer = null;
            }

            UpdateUI();

            updateTimer = GPCommon.Timer.EndlessRepeat(1, UpdateUI);
        }

        protected override void OnHide()
        {
            if (updateTimer != null)
            {
                updateTimer.TryKill();
                updateTimer = null;
            }
        }

        void UpdateUI()
        {
            var state = GameDocument.Instance.MinecraftManager.DoubleRewardState;
            if (state == EnumMineRewardState.EmrsNone)
            {
                VisualRoot.gameObject.SetActiveEx(false);
            }
            else
            {
                var ts = GameDocument.Instance.MinecraftManager.DoubleRewardRelativeTime - CommonTools.ServerTime;

                if (state == EnumMineRewardState.EmrsRewardState)
                {
                    Bg_active.gameObject.SetActiveEx(true);
                    Bg_Disactive.gameObject.SetActiveEx(false);

                    RemainTime.text = string.Format(GameDocument.Instance.StrLib[418], ts.Hours, ts.Minutes, ts.Seconds);
                }
                else if (state == EnumMineRewardState.EmrsBeforeRewardState)
                {
                    Bg_active.gameObject.SetActiveEx(false);
                    Bg_Disactive.gameObject.SetActiveEx(true);

                    RemainTime.text = string.Format(GameDocument.Instance.StrLib[417], ts.Hours, ts.Minutes, ts.Seconds);
                }
            }
        }
    }
}
