using UnityEngine;

namespace GPCommon
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class U2DSpriteAnimation : SpriteAnimation
    {
        private SpriteRenderer SpriteRenderer;

        void Awake()
        {
            SpriteRenderer = GetComponent<SpriteRenderer>();
        }


        protected override void SetSprite(int idx)
        {
            SpriteRenderer.sprite = SpriteFrames[idx];
        }
    }
}