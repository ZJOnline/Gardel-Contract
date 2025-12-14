using UnityEngine;
using UnityEngine.UI;

namespace GPCommon
{
    [RequireComponent(typeof(ProgressiveUpdater))]
    public class UpdateGraphicAlpha : MonoBehaviour
    {
        public Graphic Graphics;
        public AnimationCurve Curve;

        // Use this for initialization
        void Awake()
        {
            gameObject.GetComponent<ProgressiveUpdater>().OnProgressUpdate += OnProgressUpdate;
        }

        private void OnProgressUpdate(float progress)
        {
            var c = Graphics.color;
            c.a = Curve.Evaluate(progress);
            Graphics.color = c;
        }
    }
}