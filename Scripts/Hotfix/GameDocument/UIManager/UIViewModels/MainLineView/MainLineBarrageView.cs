using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ExcelModelBase;
using System.Collections.Generic;
using static ETHotfix.GameManager.GloryBettingManul;
using System;
using Excel;
using GPCommon;
using ETHotfix.HttpPlatform;

namespace ETHotfix
{
    [UIViewModel("MainLineBarrageView", EnumUIType.Window)]
    public partial class MainLineBarrageView : UIViewModelBase
    {
        private int MaxIndex;
        private float m_lastSendMsgTime;
        private float _startTime;
        private MainLineComics _config;

        private int speed;
        private List<string> ComicsName = new List<string>();

        public int Speed { get => speed; set { speed = value; setSpeed(); } }
        protected override void OnWillShow()
        {

        }
        protected override void OnClickMask()
        {

        }
        private void setSpeed()
        {
            Speed_LocalizationTextEx.text = Speed.ToString();

        }
        protected override void OnAwake()
        {
            Btn_SendMsg_ButtonEx.onClick.Add(() =>
            {
                if (InputField_InputField.text.IsNullOrAllSpace()) return;
                var cd = 2;
                if (Time.time - m_lastSendMsgTime < cd)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[9270], cd);
                    return;
                }
                GameDocument.Instance.BarrageManager.Sendbarrage(EnumFunction.MainLine, moduleId, InputField_InputField.text, () =>
                  {
                      m_lastSendMsgTime = Time.time;
                      InputField_InputField.text = string.Empty;
                  });
            });

            DoubClick_DoubleClickEventTrigger.onDoubleClick.AddListener(() =>
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[5003039], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (flag) =>
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        OnExit();
                    }
                });
            });

            ComicsNode_ButtonEx.onClick.Add(() =>
            {
                //if (mainLineAnimControl is MainLineAnimControl lineAnimControl)
                //{
                //    var speed = (Speed + 1) % 4;
                //    Speed = speed == 0 ? 1 : speed;
                //    lineAnimControl.SetJump(Speed);
                //    //Debug.Log($"播放速度{Speed}");
                //}

            });

            ClosetPlotControll.ClickAction = OnExit;

            JumpBtn_ButtonEx.onClick.Add(() =>
            {
                OnExit();
            });
            ToggleFlyMsg_Toggle.onValueChanged.Add((state) => UpdateFlyMsgUI());
        }

        private void OnExit()
        {
            ReportWatchBarrage(true);
            if (mainLineAnimControl != null)
            {
                DisposeChildController<MainLineAnimControl>((MainLineAnimControl)mainLineAnimControl);
            }
            Hide();
        }

        private void UpdateFlyMsgUI()
        {
            ToggleOn.gameObject.SetActive(ToggleFlyMsg_Toggle.isOn);
            ToggleOff.gameObject.SetActive(!ToggleFlyMsg_Toggle.isOn);
            BarrageController.gameObject.SetActive(ToggleFlyMsg_Toggle.isOn);
            stateTxt.text = GameDocument.Instance.StrLib[ToggleFlyMsg_Toggle.isOn ? 9257 : 9258];
        }
        protected override void OnDispose()
        {

        }
        UIControllerBase mainLineAnimControl;

        private int CurBgId;
        protected override void OnShow()
        {
            CurBgId = AudioManager.CurBgId;

        }
        private int moduleId;
        public async void SetData(int iConfigId, int iModuleId)
        {
            _startTime = Time.realtimeSinceStartup;
            moduleId = iModuleId;
            GameDocument.Instance.BarrageManager.JoinWatchBarrage(EnumFunction.MainLine, moduleId);
            Speed = 1;
            ComicsName.Clear();
            iConfigId = Math.Abs(iConfigId);
            _config = GameDocument.Instance.ExcelLoader.GetExcelData<MainLineComics>()["id"][iConfigId];
            if (_config != null)
            {
                ComicsName.AddRange(_config.comicsnames);
            }
            CreateAnimControl();
            var message = await GameDocument.Instance.BarrageManager.ClaimBarrageInfo(EnumFunction.MainLine, moduleId);
            BarrageController.ShowCacheMsg(message);
        }

        private async void CreateAnimControl()
        {
            if (ComicsName.Count > 0)
            {
                mainLineAnimControl = await CreateChildControllerAsyn(ComicsName[0], ComicsNode_SimpleRaycast.transform);
                if (mainLineAnimControl is MainLineAnimControl lineAnimControl)
                {
                    lineAnimControl.SetJump(Speed);
                    lineAnimControl.ActionOver = ActionOver;
                }
                ComicsName.RemoveAt(0);
            }
            else
            {
                ReportWatchBarrage(false);
                Hide();
            }
        }

        private void ActionOver()
        {
            if (mainLineAnimControl != null)
            {
                DisposeChildController<MainLineAnimControl>((MainLineAnimControl)mainLineAnimControl);
            }
            CreateAnimControl();
        }

        protected override void OnHide()
        {
            InputField_InputField.text = string.Empty;
            GameDocument.Instance.BarrageManager.LeaveWatchBarrage(EnumFunction.MainLine, moduleId);
            AudioManager.BgAudio.pitch = 1;
            AudioManager.PlayBGM(CurBgId);
            EventManager.Dispatch(HotfixEventId.OnComicsPlayComplet);

        }

        #region 埋点
        private void ReportWatchBarrage(bool skip)
        {
            var watchTime = (int)((Time.realtimeSinceStartup - _startTime) * 1000);
            HttpPlatformInterface.ReportAnimation(_config.id.ToString(), skip, watchTime);
        }
        #endregion
    }
}


