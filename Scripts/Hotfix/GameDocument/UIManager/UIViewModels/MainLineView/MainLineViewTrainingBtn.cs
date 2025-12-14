using System;
using ETHotfix.GameManager;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class MainLineViewTrainingBtn : UIControllerBase, IUIPool<TrainingOpenInfo>
    {
        [UIFieldInit("TrainingText")]
        public GameClass.UI.LocalizationText TrainingText_LocalizationText;
        [UIFieldInit("TrainingText")]
        public UnityEngine.UI.Outline TrainingText_Outline;
        [UIFieldInit("TrainingCdTimeText")]
        public UnityEngine.UI.Text TrainingCdTimeText;
        [UIFieldInit("TrainingBtn")]
        public CImage TrainingBtn_Image;
        [UIFieldInit("TrainingBtn")]
        public ButtonEx TrainingBtn_ButtonEx;
        [UIFieldInit("TrainingBtn")]
        public UnityEngine.UI.LayoutElement TrainingBtn_LayoutElement;

        private TrainingOpenInfo data;
        private Timer trainingEndTimer;
        private Timer remainCdTimer;

        protected override void OnAwake()
        {
            TrainingBtn_ButtonEx.onClick.AddListener(OnClickBtn);
        }

        protected override void OnHide()
        {
            remainCdTimer = null;
        }

        private void OnClickBtn()
        {
            GameDocument.Instance.TrainingManager.EnterView(data.Info.MapId);
        }

        public void PoolSetData(TrainingOpenInfo data)
        {
            this.data = data;

            TrainingText_LocalizationText.text = GameDocument.Instance.StrLib[9449].Format(data.Info.MapId);
            CheckRemainCdTimer();
        }
        
        private void CheckRemainCdTimer()
        {
            var cdTime = data.EndDateTime - CommonTools.ServerTime;
            if (cdTime < TimeSpan.Zero)
            {
                if (remainCdTimer != null)
                {
                    remainCdTimer?.TryKill();
                    // TrainingCdTimeText.text = GameDocument.Instance.StrLib[534];
                    remainCdTimer = null;
                } 
                TrainingBtn_ButtonEx.gameObject.SetActiveEx(false);
                return;
            }
            // TrainingCdTimeText.color = cdTime.Days > 0 ? Color.green : Color.red;
            // TrainingCdTimeText.text = cdTime.ToStr(ShowTimeType.AutoHMS);
            TrainingCdTimeText.text = GameDocument.Instance.StrLib[cdTime.Days > 0 ? 9488 : 9498]
                .Format(cdTime.ToStr(ShowTimeType.AutoHMS));
            
            if (remainCdTimer == null)
            {
                remainCdTimer = Timer_EndlessRepeat(1, CheckRemainCdTimer);
            }
        }           
    }
}