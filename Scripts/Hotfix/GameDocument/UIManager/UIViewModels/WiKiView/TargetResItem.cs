using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class TargetResItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("Image")]
        public UnityEngine.UI.Image Image;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name;

        public void PoolSetData(int data)
        {
            var config = GameDocument.Instance.TargetManager.FindTargetResConfigById((TargetView)data);
            if (config != null)
            {
                Name.text = GameDocument.Instance.StrLib[config.functionname];
                Image.SetSprite(config.res, true);
            }
        }

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }
    }
}
