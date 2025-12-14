using UnityEngine;
namespace GameClass.Effect
{
    [DisallowMultipleComponent]
    public class EffectPropsProxy : MonoBehaviour
    {
        public EffectDepthType depthType;
        public EffectScaleType scaleType;
        public GameObject[] Levels;
    }
}