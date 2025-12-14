using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class GloryRoadEventTip : UIControllerBase
    {
        [UIFieldInit("bg")]
        public CImage bg_Image;
        [UIFieldInit("bg")]
        public UnityEngine.UI.VerticalLayoutGroup bg_VerticalLayoutGroup;
        [UIFieldInit("bg")]
        public UnityEngine.UI.ContentSizeFitter bg_ContentSizeFitter;
        [UIFieldInit("RemainTimeCounter")]
        public UnityEngine.UI.Text RemainTimeCounter_Text;
        [UIFieldInit("RemainTimeCounter")]
        public ETHotfix.RemainTimeCounter RemainTimeCounter_RemainTimeCounter;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;

        private GPCommon.Timer m_checkStateTimer;
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            _updateUI();
            m_checkStateTimer = GPCommon.Timer.EndlessRepeat(1, _updateUI);

        }
        private void _updateUI()
        {
            var islocked = GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfGloryRoad);
            bg_Image.gameObject.SetActive(!islocked);
            if (islocked==false )
            {
                bg_Image.gameObject.SetActive(GameDocument.Instance.GloryRoadManager.NextOpenTime > 0);
                var nextOpenTime = CommonTools.TimestampToDateTime(GameDocument.Instance.GloryRoadManager.NextOpenTime);
                var timeSpan = nextOpenTime - CommonTools.ServerTime;
              
                if (timeSpan.TotalSeconds > 0)
                {
                    RemainTimeCounter_RemainTimeCounter.gameObject.SetActiveEx(true);
                    LocalText.text = GameDocument.Instance.StrLib[3934];
                    RemainTimeCounter_RemainTimeCounter.StartCount(timeSpan);
                }
                else
                {
                    LocalText.text = GameDocument.Instance.StrLib[9212];
                    RemainTimeCounter_RemainTimeCounter.gameObject.SetActiveEx(false);
                } 
            }
        }
        protected override void OnHide()
        {
            m_checkStateTimer.TryKill();
        }
    }
}
