using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using Excel;

namespace ETHotfix
{
    [UIViewModel("ContestArenaReadyView", EnumUIType.Window)]
    public partial class ContestArenaReadyView : UIViewModelBase, IUIUpdator
    {

        private bool isTimeOut = false;
        private float t_use = 0;
        private float t_all = 30;

        SC_CrossArenaTableReadyFight data;

        protected override void OnAwake()
        {
            Mask.EnableRaycast = false;
            ButtonQuit_ButtonEx.onClick.Add(OnQuit);
            ButtonReady_ButtonEx.onClick.Add(OnReady);
        }

        protected override void OnShow()
        {
            Mask.EnableRaycast = false;
        }

        protected override void OnHide()
        {
            isTimeOut = false;
        }

        public void Init(SC_CrossArenaTableReadyFight request)
        {
            data = request;
            ImageAttReady.gameObject.SetActive(false);
            ImageDefReady.gameObject.SetActive(false);
            //连胜显示处理
            if (GameDocument.Instance.ContestArenaManager.CrossArenaInfo.CurrWinNum > 0)
            {
                CurrentWin.SetActive(true);
                ImageWin.SetSprite("leitai_liansheng_" + string.Format("{0:00}", GameDocument.Instance.ContestArenaManager.CrossArenaInfo.CurrWinNum));
                CurrWinCountText_Text.text = GameDocument.Instance.ContestArenaManager.CrossArenaInfo.CurrWinNum.ToString();
            }
            else
            {
                CurrentWin.SetActive(false);
            }
            //准备状态
            bool ready = false;
            if(data.State.Count >= 2)
            {
                if (data.Att == 1)
                {
                    ready = data.State[1] != 0;
                }
                else
                {
                    ready = data.State[0] != 0;
                }
            }
            if (ready)
            {
                //已准备有不一样的效果
                ShowReadyEff();
            }
            else
            {
                //先处理剩余时间
                TimeSpan ts = CommonTools.TimestampToDateTime(data.Endtime) - CommonTools.ServerTime;
                t_all = Convert.ToSingle(ts.TotalSeconds);
                Debug.Log("剩余时间:" + t_all);
                var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>()["id"][GameDocument.Instance.ContestArenaManager.CurrSceneLevel];
                var constT = 30;
                if(cfg != null)
                {
                    constT = cfg.readytime;
                }
                if(t_all < constT)
                {
                    t_use = constT - t_all;
                    t_all = constT;
                }
                else
                {
                    t_use = 0;
                }
                //没准备倒计时处理
                isTimeOut = true;
                ButtonReady_ButtonEx.interactable = true;
            }

            //当十连胜未开启时显示提示信息
            EventTipText.gameObject.SetActive(GameDocument.Instance.ContestArenaManager.CrossArenaInfo.TenOpenTime > 0);
        }

        private void ShowReadyEff()
        {
            ButtonReady_ButtonEx.interactable = false;
            ImagePro.fillAmount = 1;
            if(data.Att == 1)
            {
                ImageAttReady.gameObject.SetActive(true);
            }
            else
            {
                ImageDefReady.gameObject.SetActive(true);
            }
        }

        public void OnUpdate()
        {
            if (isTimeOut)
            {
                if(t_use >= t_all)
                {
                    isTimeOut = false;
                }
                else
                {
                    ImagePro.fillAmount = Mathf.Clamp01(1 - t_use / t_all);
                }
                t_use += Time.deltaTime;
            }
        }

        private void OnQuit()
        {
            GameDocument.Instance.ContestArenaManager.ReqCrossArenaAttack(-1, OnMatchExitSuccess);
        }

        private void OnMatchExitSuccess()
        {
            TipsView.ShowTipsView(82014);
            Hide();
        }

        private async void OnReady()
        {
            var b = await GameDocument.Instance.ContestArenaManager.Send_CS_CrossArenaReadyFight();
            if (b)
            {
                isTimeOut = false;
                ShowReadyEff();
            }
        }
    }
}
