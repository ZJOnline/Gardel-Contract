using UnityEngine;

namespace GPCommon
{
    [RequireComponent(typeof(ProgressiveUpdater))]
    public class UpdateTransform : MonoBehaviour
    {
        public Vector3 PositionEnd;
        public Vector3 ScaleEnd = Vector3.one;

        public Vector3 PositionBegin;
        public Vector3 ScaleBegin = Vector3.one;

        public AnimationCurve PositionCurve;
        public AnimationCurve ScaleCurve;

        [ContextMenu("LoadEndPosition")]
        public void LoadEndPosition()
        {
            transform.localPosition = PositionEnd;
        }

        [ContextMenu("LoadBeginPosition")]
        public void LoadBeginPosition()
        {
            transform.localPosition = PositionBegin;
        }

        [ContextMenu("SaveAsEndPosition")]
        public void SaveAsEndPosition()
        {
            PositionEnd = transform.localPosition;
            ScaleEnd = transform.localScale;
        }

        [ContextMenu("SaveAsBegin")]
        public void SaveAsBegin()
        {
            PositionBegin = transform.localPosition;
            ScaleBegin = transform.localScale;
        }

        // Use this for initialization
        void Awake()
        {
            gameObject.GetComponent<ProgressiveUpdater>().OnProgressUpdate += OnProgressUpdate;
        }

        private void OnProgressUpdate(float progress)
        {
            transform.localPosition =
                Vector3.LerpUnclamped(PositionBegin, PositionEnd, PositionCurve.Evaluate(progress));

            transform.localScale = Vector3.LerpUnclamped(ScaleBegin, ScaleEnd, ScaleCurve.Evaluate(progress));
        }
    }
}