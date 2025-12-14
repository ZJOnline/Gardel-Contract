using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class SexController : UIControllerBase
    {
        [UIFieldInit("SexImage")]
        public CImage SexImage_Image;
        [UIFieldInit("SexImage")]
        public UnityEngine.UI.LayoutElement SexImage_LayoutElement;
        public void SetSex(int sex)
        {
            var name = sex == 1 ? UISpriteLoader.CreateName._zc_nan2 : UISpriteLoader.CreateName._zc_nv2;
            SexImage_Image.SetSprite(name);
        }
    }
}
