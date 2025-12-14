using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;
using System.Collections;

namespace ETHotfix
{
    public class LoadingView_Normal : UIControllerBase, IUIUpdator, LoadingView.ILoadingStyle
    {
        [UIFieldInit("LoadingProgress")]
        public UnityEngine.UI.Slider LoadingProgress;
        [UIFieldInit("NormalNode")]
        public UnityEngine.CanvasGroup NormalNodeCanvas_CanvasGroup;
        [UIFieldInit("LoadingText")]
        public UnityEngine.UI.Text LoadingText_Text;
        public LoadingView.EnumStyleState StyleState { get; private set; }

        float m_targetProgress;
        float m_startprogress;
        float m_time;
        float m_maxTime = 0.2f;

        void _setLoadingProgress(float progress)
        {
            m_startprogress = LoadingProgress.value;
            m_targetProgress = progress;
            m_time = 0;
        }

        public void OnUpdate()
        {
            if (m_targetProgress != SceneSwitcher.LoadProgressValue)
            {
                _setLoadingProgress(SceneSwitcher.LoadProgressValue);
            }

            m_time += Time.deltaTime;
            LoadingProgress.value = Mathf.SmoothStep(m_startprogress, m_targetProgress, m_time / m_maxTime);
            LoadingText_Text.text = string.Format(GameDocument.Instance.StrLib[2003], LoadingProgress.value);
        }

        public IEnumerator StartAnimation(LoadingView.ViewSubStyle subStyle)
        {
            StyleState = LoadingView.EnumStyleState.Starting;
            LoadingProgress.value = 0;
            LoadingText_Text.text = string.Format(GameDocument.Instance.StrLib[2003], LoadingProgress.value);
            m_targetProgress = 0;
            m_startprogress = 0;
            m_time = 0;
            NormalNodeCanvas_CanvasGroup.alpha = 1;
            StyleState = LoadingView.EnumStyleState.Idle;

            yield break;
        }

        public IEnumerator EndAnimation()
        {
            StyleState = LoadingView.EnumStyleState.Ending;
            while (LoadingProgress.value != m_targetProgress)
                yield return new WaitForEndOfFrame();

            yield return Awaiters.EndOfFrame;

            while (NormalNodeCanvas_CanvasGroup != null && NormalNodeCanvas_CanvasGroup.alpha > 0)
            {
                NormalNodeCanvas_CanvasGroup.alpha = Mathf.MoveTowards(NormalNodeCanvas_CanvasGroup.alpha, 0, 0.08f);
                yield return new WaitForEndOfFrame();
            }

            StyleState = LoadingView.EnumStyleState.End;
        }
    }
}
