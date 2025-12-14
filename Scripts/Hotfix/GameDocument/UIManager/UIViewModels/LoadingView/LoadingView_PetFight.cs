using Excel;
using GameClass;
using GameClass.UI;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class LoadingView_PetFight : UIControllerBase, IUIUpdator, LoadingView.ILoadingStyle
    {
        [UIFieldInit("LoadingProgress")]
        public Slider LoadingProgress;
        [UIFieldInit("NormalNode")]
        public CanvasGroup NormalNodeCanvas_CanvasGroup;
        [UIFieldInit("LoadingText")]
        public Text LoadingText_Text;
        [UIFieldInit("FightMakerBgImage")]
        public LocalizationImage BgImage;
        [UIFieldInit("tipContent")]
        public LocalizationText RandomLoadingTipsItem;
        [UIFieldInit("RandomLoadingTipsItem")]
        public GameObject tipNode;

        public LoadingView.EnumStyleState StyleState { get; private set; }

        float m_targetProgress;
        float m_startprogress;
        float m_time;
        float m_maxTime = 0.1f;

        protected override void OnAwake()
        {
            BgImage.NeedLocaliztion = false;
        }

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

            var loadingBgId = GameDocument.Instance.FightManager.CurFightMakeCfg.loadingbgid;
            var randomList = GameDocument.Instance.ExcelLoader.GetExcelData<LoadingBgRandom>()["id"][loadingBgId].loadingbg;
            if (randomList == null || randomList.Count == 0)
            {
                tipNode.gameObject.SetActive(false);
            }
            else
            {
                var randomBg = randomList.GetRandomItem();
                var randomConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.LoadingBgTipConfig>()["loadingbg"][randomBg];
                if (randomConfig == null)
                {
                    Debug.LogError($"未在LoadingBgTipConfig配置表种找到[{randomBg}]这个key");
                    StyleState = LoadingView.EnumStyleState.Idle;
                    yield break;
                }
                BgImage.SetSprite(randomBg);

                var randomTipId = randomConfig.randomtipsid;
                if (randomTipId > 0)
                {
                    tipNode.gameObject.SetActive(true);
                    RandomLoadingTipsItem.RandomGroupId = randomTipId;
                    RandomLoadingTipsItem.RefreshRandomTip();
                }
                else
                {
                    tipNode.gameObject.SetActive(false);
                }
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

            while (NormalNodeCanvas_CanvasGroup != null && NormalNodeCanvas_CanvasGroup.alpha > 0)
            {
                NormalNodeCanvas_CanvasGroup.alpha = Mathf.MoveTowards(NormalNodeCanvas_CanvasGroup.alpha, 0, 0.08f);
                yield return new WaitForEndOfFrame();
            }

            StyleState = LoadingView.EnumStyleState.End;
        }
    }
}
