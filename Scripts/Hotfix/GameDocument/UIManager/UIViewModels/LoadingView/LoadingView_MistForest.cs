using Excel;
using GameClass;
using System.Collections;
using UnityEngine;

namespace ETHotfix
{
    public class LoadingView_MistForest : UIControllerBase, IUIUpdator, LoadingView.ILoadingStyle
    {
        [UIFieldInit("NormalNode")]
        public UnityEngine.CanvasGroup NormalNode_CanvasGroup;
        [UIFieldInit("LoadingText")]
        public UnityEngine.UI.Text LoadingText_Text;
        [UIFieldInit("LoadingText")]
        public UnityEngine.UI.ContentSizeFitter LoadingText_ContentSizeFitter;
        [UIFieldInit("LoadingProgress")]
        public UnityEngine.UI.Slider LoadingProgress;
        [UIFieldInit("Bg")]
        public GameClass.UI.LocalizationImage Bg;
        [UIFieldInit("tipContent")]
        public GameClass.UI.LocalizationText tipContent;
        [UIFieldInit("RandomLoadingTipsItem")]
        public UnityEngine.UI.HorizontalLayoutGroup RandomLoadingTipsItem_HorizontalLayoutGroup;
        [UIFieldInit("RandomLoadingTipsItem")]
        public UnityEngine.UI.ContentSizeFitter RandomLoadingTipsItem_ContentSizeFitter;
        [UIFieldInit("RandomLoadingTipsItem")]
        public CImage RandomLoadingTipsItem_Image;
        [UIFieldInit("RandomLoadingTipsItem")]
        public UnityEngine.UI.LayoutElement RandomLoadingTipsItem_LayoutElement;
        [UIFieldInit("DescImg")]
        public GameClass.UI.LocalizationImage DescImg;



        public LoadingView.EnumStyleState StyleState { get; private set; }

        float m_targetProgress;
        float m_startprogress;
        float m_time;
        float m_maxTime = 0.1f;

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
            NormalNode_CanvasGroup.alpha = 1;

            int mapId = GameDocument.Instance.MistBattleManager.MapId;
            MistWorldMapConfig mapConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistWorldMapConfig>()["mapid"][mapId];
            Bg.SetSprite(mapConfig.loadingbg);
            if (string.IsNullOrEmpty(mapConfig.loadingdescimg))
            {
                DescImg.gameObject.SetActive(false);
            }
            else
            {
                DescImg.gameObject.SetActive(true);
                DescImg.SetSprite(mapConfig.loadingdescimg, true);
            }

            var randomTipId = mapConfig.loadingrandomtipid;
            if (randomTipId > 0)
            {
                RandomLoadingTipsItem_Image.gameObject.SetActive(true);
                tipContent.RandomGroupId = randomTipId;
                tipContent.RefreshRandomTip();
            }
            else
            {
                RandomLoadingTipsItem_Image.gameObject.SetActive(false);
            }

            StyleState = LoadingView.EnumStyleState.Idle;
            yield break;
        }

        public IEnumerator EndAnimation()
        {
            StyleState = LoadingView.EnumStyleState.Ending;
            while (LoadingProgress.value != m_targetProgress)
                yield return new WaitForEndOfFrame();

            yield return Awaiters.EndOfFrame;

            while (NormalNode_CanvasGroup != null && NormalNode_CanvasGroup.alpha > 0)
            {
                NormalNode_CanvasGroup.alpha = Mathf.MoveTowards(NormalNode_CanvasGroup.alpha, 0, 0.08f);
                yield return new WaitForEndOfFrame();
            }

            StyleState = LoadingView.EnumStyleState.End;
        }
    }
}
