using UnityEngine;
using UnityEngine.UI;

namespace GPCommon
{
    [RequireComponent(typeof(Image))]
    public class UGUISpriteAnimation : SpriteAnimation
    {
        public bool nativeSize;
        private Image ImageSource;

        void Awake()
        {
            ImageSource = GetComponent<Image>();
        }


        protected override void SetSprite(int idx)
        {
            ImageSource.sprite = SpriteFrames[idx];

            if(nativeSize)
                ImageSource.SetNativeSize();
        }
    }
}