using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using System.IO;
using UnityEngine.Video;
using ETHotfix.HttpPlatform;

namespace ETHotfix
{
    [UIViewModel("CGVideoPlayerView", EnumUIType.Window)]
    public partial class CGVideoPlayerView : UIViewModelBase
    {
        public override bool Topmonst => true;
        public static bool IsPrepareHot = false;
        bool enablPlay = true;
        public System.Action PlayEnd;
        bool isClick = false;
        float startPlayTime = 0;
        const string cg = "cg";
        const string mp4 = ".mp4";
        const string cgFolder = "cg";
        /// <summary>
        /// 是否已经准备过
        /// </summary>
        bool hasPrepare = false;
        protected override void OnWillShow()
        {

        }
        protected override void OnAwake()
        {
            videoPlayer_VideoPlayer.AddVideoStart(OnVideoStart);
            videoPlayer_VideoPlayer.AddVideoEnd(OnPlayeEnd);
            videoPlayer_VideoPlayer.AddPrepareCompleted(VideoPlayer_VideoPlayer_prepareCompleted);


            ExitBtn_ButtonEx.onClick.Add(OnExit);
            string fileName = CommonTools.ConvertLocalizationName(cg) + mp4;
            string url = new Uri(Path.Combine(Application.streamingAssetsPath, cgFolder, fileName)).AbsoluteUri;
            Debug.Log(url);
            videoPlayer_VideoPlayer.source = UnityEngine.Video.VideoSource.Url;
            videoPlayer_VideoPlayer.url = url;
            videoPlayer_VideoPlayer.skipOnDrop = true;
            Mask.Alpha = 0;

            Bg_DoubleClickEventTrigger.onDoubleClick.AddListener(() =>
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[5003039], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (flag) =>
                  {
                      if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                      {
                          OnExit();
                      }
                  });
            });

            ClosetPlotControll.ClickAction = OnExit;

        }
        /// <summary>
        /// video 预热
        /// </summary>
        private void PrepareHot()
        {
            //预热时不能播放
            Bg_Image.gameObject.SetActive(false);
            enablPlay = false;
            videoPlayer_VideoPlayer.Prepare();
        }
        public void StopHot()
        {
            Bg_Image.gameObject.SetActive(true);
            videoPlayer_RawImage.enabled = true;
            videoPlayer_VideoPlayer.Play();
            enablPlay = true;
            startPlayTime = Time.realtimeSinceStartup;
        }

        public void HideClosePlotBtn()
        {
            ClosetPlotControll.gameObject.SetActive(false);
        }

        private void VideoPlayer_VideoPlayer_prepareCompleted(VideoPlayer source)
        {
            if (enablPlay)
            {
                if (!hasPrepare)
                {
                    videoPlayer_RawImage.enabled = true;
                    videoPlayer_VideoPlayer.Play();
                }
                else
                {
                    Play();
                }
            }
            hasPrepare = true;
            enablPlay = true;
            IsPrepareHot = false;
        }
        public async void Play()
        {
            videoPlayer_RawImage.enabled = false;
            videoPlayer_VideoPlayer.Play();
            await Awaiters.NextFrame;
            await Awaiters.NextFrame;
            videoPlayer_RawImage.enabled = true;
        }
        protected override void OnHide()
        {
            videoPlayer_RawImage.enabled = false;
            isClick = false;
            startPlayTime = 0;
        }
        private void OnPlayeEnd(VideoPlayer source)
        {
            ReportWatchCg(false);
            PlayEnd?.Invoke();
            Hide();
        }

        private void OnVideoStart(VideoPlayer source)
        {
            Debug.Log("开始播放");
        }
        protected override void OnShow()
        {
            videoPlayer_RawImage.enabled = false;
            if (IsPrepareHot)
            {
                PrepareHot();
            }
            if (enablPlay)
            {
                if (!videoPlayer_VideoPlayer.isPrepared)
                {
                    videoPlayer_VideoPlayer.Prepare();
                }
                else
                {
                    Play();
                }
            }
            AudioManager.PauseBGM();
        }

        private void OnExit()
        {
            if (isClick)
                return;
            ReportWatchCg(true);
            isClick = true;
            videoPlayer_VideoPlayer.Stop();
            PlayEnd?.Invoke();
            Hide();
        }

        #region 埋点
        private void ReportWatchCg(bool skip)
        {
            if (startPlayTime > 0)
            {
                var watchTime = (int)((Time.realtimeSinceStartup - startPlayTime) * 1000);
                HttpPlatformInterface.ReportAnimation("CG", skip, watchTime);
            }
        }
        #endregion
    }
}
