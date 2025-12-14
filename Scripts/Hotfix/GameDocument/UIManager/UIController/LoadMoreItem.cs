using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class LoadMoreItem : UIControllerBase
    {
        [UIFieldInit("root")]
        public UnityEngine.UI.Image root;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;
        [UIFieldInit("arrow")]
        public UnityEngine.UI.Image arrow;
        [UIFieldInit("waiticon")]
        public UnityEngine.UI.Image waiticon_Image;
        [UIFieldInit("waiticon")]
        public SuperScrollView.RotateScript waiticon_RotateScript;

        
    }
}
