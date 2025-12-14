using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class RedPacketTipControll : UIControllerBase
    {
        [UIFieldInit("Time")]
        public GameClass.UI.LocalizationText Time_LocalizationText;
        [UIFieldInit("Time")]
        public UnityEngine.UI.Outline Time_Outline;
        [UIFieldInit("Time")]
        public UnityEngine.UI.ContentSizeFitter Time_ContentSizeFitter;
        [UIFieldInit("Time")]
        public ETHotfix.RemainTimeCounter Time_RemainTimeCounter;
        [UIFieldInit("Btn")]
        public CImage Btn_Image;
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;


        protected override void OnAwake()
        {
            Time_RemainTimeCounter.OnTimeCounterOver += TimeCounter_OnTimeCounterOver;

            Btn_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.UIManager.ShowUI<RedPacketView>();
            });
        }

        protected override void OnShow()
        {
            _updateUI();
            GameDocument.Instance.GloryRoadManager.RedPacketEvent += _updateUI;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.GloryRoadManager.RedPacketEvent -= _updateUI;
        }

        private void _updateUI()
        {
           var timeSpan= GameDocument.Instance.GloryRoadManager.RedPacketEndTime - CommonTools.ServerTime;
            Time_RemainTimeCounter.gameObject.SetActive(timeSpan.TotalSeconds > 0);
            Btn_ButtonEx.gameObject.SetActive(timeSpan.TotalSeconds > 0);
            if (timeSpan.TotalSeconds>0)
            {
                Time_RemainTimeCounter.StartCount(GameDocument.Instance.GloryRoadManager.RedPacketEndTime - CommonTools.ServerTime);

            }
        }

        private void TimeCounter_OnTimeCounterOver()
        {
            var timeSpan = GameDocument.Instance.GloryRoadManager.RedPacketEndTime - CommonTools.ServerTime;
            Time_RemainTimeCounter.gameObject.SetActive(timeSpan.TotalSeconds > 0);
        }

    }
}
