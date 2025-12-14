using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class LerpVector2
    {
        public Vector2 RealValue { get; private set; }
        public Vector2 TargetValue { get; set; }

        public float LerpSpeed = 1f;
        public void Update()
        {
            if (RealValue == TargetValue) return;

            if (Vector2.Distance(RealValue, TargetValue) <= 0.1f)
            {
                RealValue = TargetValue;
            }
            else
            {
                RealValue = Vector2.Lerp(RealValue, TargetValue, Mathf.Clamp(LerpSpeed, 0, 1));
            }

        }
    }
}
