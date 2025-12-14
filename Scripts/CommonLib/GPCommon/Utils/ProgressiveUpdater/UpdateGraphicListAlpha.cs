using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GPCommon
{
    [RequireComponent(typeof(ProgressiveUpdater))]
    public class UpdateGraphicListAlpha : MonoBehaviour
    {
        public List<Graphic> Graphics;
        public AnimationCurve Curve;

        // Use this for initialization
        void Awake()
        {
            gameObject.GetComponent<ProgressiveUpdater>().OnProgressUpdate += OnProgressUpdate;
        }

        private void OnProgressUpdate(float progress)
        {
            foreach (var g in Graphics)
            {
                var c = g.color;
                c.a = Curve.Evaluate(progress);
                g.color = c;
            }
        }
    }
}