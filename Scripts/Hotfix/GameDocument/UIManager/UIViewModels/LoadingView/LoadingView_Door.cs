using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections;

namespace ETHotfix
{
    public class LoadingView_Door : UIControllerBase, LoadingView.ILoadingStyle
    {
        [UIFieldInit("Left")]
        public RectTransform leftRect;
        [UIFieldInit("Right")]
        public RectTransform rightRect;

        public LoadingView.EnumStyleState StyleState { get; private set; }
        public IEnumerator StartAnimation(LoadingView.ViewSubStyle subStyle)
        {
            StyleState = LoadingView.EnumStyleState.Starting;
            var width = (GameDocument.Instance.UIManager.UIRootCanvas.transform as RectTransform).rect.width / 2;
            leftRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            leftRect.anchoredPosition = new Vector2(-width, 0);
            rightRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            rightRect.anchoredPosition = new Vector2(width, 0);

            ILDotween.To(() => leftRect.anchoredPosition, (value) => leftRect.anchoredPosition = value, Vector2.zero, 0.5f);
            ILDotween.To(() => rightRect.anchoredPosition, (value) => rightRect.anchoredPosition = value, Vector2.zero, 0.5f);

            yield return Awaiters.Seconds(0.5f);

            StyleState = LoadingView.EnumStyleState.Idle;
        }

        public IEnumerator EndAnimation()
        {
            StyleState = LoadingView.EnumStyleState.Ending;
            var width = (GameDocument.Instance.UIManager.UIRootCanvas.transform as RectTransform).rect.width / 2;
            ILDotween.To(() => leftRect.anchoredPosition, (value) => leftRect.anchoredPosition = value, new Vector2(-width, 0), 0.5f);
            ILDotween.To(() => rightRect.anchoredPosition, (value) => rightRect.anchoredPosition = value, new Vector2(width, 0), 0.5f);
            yield return Awaiters.Seconds(0.5f);
            StyleState = LoadingView.EnumStyleState.End;
        }
    }
}
