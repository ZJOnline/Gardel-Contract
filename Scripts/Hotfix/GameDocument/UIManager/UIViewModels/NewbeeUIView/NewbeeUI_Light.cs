using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.UI;

namespace ETHotfix
{
    public partial class NewbeeUI_Light : UIControllerBase
    {
        public static NewbeeUI_Light Instance { get; private set; }

        protected override void OnAwake()
        {
            Instance = this;
        }

        protected override void OnDispose()
        {
            Instance = null;
        }

        [UIFieldInit("Bg")]
        public CanvasGroup Mask;

        public async ETTask LightOn()
        {
            Mask.alpha = 1;
            ILDotween.To(() => Mask.alpha, (value) => Mask.alpha = value, 0, 0.5f);
            await 0.5f;
        }

        public async ETTask LightOff()
        {
            Mask.alpha = 0;
            ILDotween.To(() => Mask.alpha, (value) => Mask.alpha = value, 1, 0.5f);
            await 0.5f;
        }
    }
}
