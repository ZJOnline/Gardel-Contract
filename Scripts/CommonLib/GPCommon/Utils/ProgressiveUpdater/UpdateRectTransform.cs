using UnityEngine;

namespace GPCommon
{
    [RequireComponent(typeof(ProgressiveUpdater))]
    public class UpdateRectTransform : MonoBehaviour
    {
        public Vector2 PositionEnd;
        public Vector3 ScaleEnd = Vector3.one;

        public Vector2 PositionBegin;
        public Vector3 ScaleBegin = Vector3.one;

        public AnimationCurve PositionCurve;
        public AnimationCurve ScaleCurve;

        private RectTransform _rectTransform;

        [ContextMenu("LoadEndPosition")]
        public void LoadEndPosition()
        {
            gameObject.GetComponent<RectTransform>().anchoredPosition = PositionEnd;
        }

        [ContextMenu("LoadBeginPosition")]
        public void LoadBeginPosition()
        {
            gameObject.GetComponent<RectTransform>().anchoredPosition = PositionBegin;
        }

        [ContextMenu("SaveAsEndPosition")]
        public void SaveAsEndPosition()
        {
            PositionEnd = gameObject.GetComponent<RectTransform>().anchoredPosition;
            ScaleEnd = gameObject.transform.localScale;
        }

        [ContextMenu("SaveAsBegin")]
        public void SaveAsBegin()
        {
            PositionBegin = gameObject.GetComponent<RectTransform>().anchoredPosition;
            ScaleBegin = gameObject.transform.localScale;
        }

        // Use this for initialization
        void Awake()
        {
            gameObject.GetComponent<ProgressiveUpdater>().OnProgressUpdate += OnProgressUpdate;

            _rectTransform = gameObject.GetComponent<RectTransform>();
        }

        private void OnProgressUpdate(float progress)
        {
            _rectTransform.anchoredPosition =
                Vector3.LerpUnclamped(PositionBegin, PositionEnd, PositionCurve.Evaluate(progress));

            _rectTransform.localScale = Vector3.LerpUnclamped(ScaleBegin, ScaleEnd, ScaleCurve.Evaluate(progress));
        }
    }
}