using System;
using ETHotfix.GameManager;
using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    public class MainLineTrainCity : UIControllerBase
    {
        [UIFieldInit("LayerText")]
        public UnityEngine.UI.Text LayerText;
        [UIFieldInit("CdTimeText")]
        public UnityEngine.UI.Text CdTimeText;
        [UIFieldInit("MainLineTrainCity")]
        public CImage MainLineTrainCity_Image;
        [UIFieldInit("MainLineTrainCity")]
        public ButtonEx MainLineTrainCity_ButtonEx;
        [UIFieldInit("MaskImage")]
        public CImage MaskImage;
        [UIFieldInit("ui_xlc_rukou_001")]
        public UnityEngine.GameObject ui_xlc_rukou_001;


        [UISerializable]
        public int MapId;

        private MainLineManager mainLineManager => GameDocument.Instance.MainLineManager;
        private TrainingManager trainingManager => GameDocument.Instance.TrainingManager;

        private Timer cdTimer;
        private TrainingOpenInfo openInfo;
        protected override void OnAwake()
        {
            MainLineTrainCity_ButtonEx.onClick.AddListener(OnClickOpen);
        }

        private void EndendMap()
        {
            CdTimeText.text = GameDocument.Instance.StrLib[534];
            cdTimer?.TryKill();
            cdTimer = null;         
            ui_xlc_rukou_001.gameObject.SetActiveEx(false);
        }
        private void CheckTrainingOpenInfo()
        {
            var mapCfg = LogicConfigManager.Instance.TrainingMap_mapid[MapId];
            if (mapCfg == null)
            {
                return;
            }
            
            if (trainingManager.IsEndedMapId(MapId))
            {
                EndendMap();
                return;
            }

            
            openInfo = trainingManager.GetOpenInfo(MapId, true);
            if (/*mainLineManager.IsNodePassByNodeId(mapCfg.unlock) ||*/ openInfo != null)
            {
                ui_xlc_rukou_001.gameObject.SetActiveEx(true);
                CheckCdTimer();
            }
            else
            {
                // var mainLineNode = mainLineManager.GetConfigByNodePointId(mapCfg.unlock);
                CdTimeText.text = GameDocument.Instance.StrLib[9489].Format(mapCfg.unlock);
                MaskImage.gameObject.SetActiveEx(true);
            }
        }

        private void CheckCdTimer()
        {
            var timeSpan = openInfo.EndDateTime - CommonTools.ServerTime;
            MaskImage.gameObject.SetActiveEx(timeSpan < TimeSpan.Zero);
            if (timeSpan < TimeSpan.Zero)
            {
                EndendMap();
                return;
            }

            CdTimeText.text = GameDocument.Instance.StrLib[timeSpan.Days > 0 ? 9488 : 9498]
                .Format(timeSpan.ToStr(ShowTimeType.AutoHMS));

            if (cdTimer == null)
            {
                cdTimer = Timer_EndlessRepeat(1, CheckCdTimer);
            }
        }
        private void OnClickOpen()
        {
            var mapCfg = LogicConfigManager.Instance.TrainingMap_mapid[MapId];
            if (mapCfg == null)
            {
                return;
            }
            
            openInfo = trainingManager.GetOpenInfo(MapId);
            if (!mainLineManager.IsNodePassByNodeId(mapCfg.unlock) && openInfo == null ||
                trainingManager.IsEndedMapId(MapId))
            {
                // TipsView.ShowTipsView(9489, mapCfg.unlock);
                GameDocument.Instance.TrainingManager.ShowTrainingReportAllView();
                return;
            }

            GameDocument.Instance.TrainingManager.EnterView(MapId);
        }

        protected override void OnShow()
        {
            ui_xlc_rukou_001.gameObject.SetActiveEx(false);
            
            EventManager.Regist(HotfixEventId.TrainingOpenInfo,CheckTrainingOpenInfo);
            
            LayerText.text = GameDocument.Instance.StrLib[9449].Format(MapId);
            CheckTrainingOpenInfo();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.TrainingOpenInfo,CheckTrainingOpenInfo);
            ui_xlc_rukou_001.gameObject.SetActiveEx(false);
            // cdTimer?.TryKill();
            cdTimer = null;
        }
    }
}