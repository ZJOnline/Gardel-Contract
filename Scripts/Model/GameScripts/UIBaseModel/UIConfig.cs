using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class UIConfig : MonoBehaviour
    {
        [Header("UI弹出动画曲线")]
        public AnimationCurve UIShowCurve;
        [Header("UI弹出动画时间")]
        public float UIShowTime = 0.2f;
        [Header("UI隐藏动画曲线")]
        public AnimationCurve UICloseCurve;
        [Header("UI隐藏动画时间")]
        public float UICloseTime = 0.2f;
    }
}
