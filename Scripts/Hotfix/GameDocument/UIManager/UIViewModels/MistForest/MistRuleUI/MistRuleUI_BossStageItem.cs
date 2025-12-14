using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_BossStageItem : UIControllerBase, IUIPool<string>
    {
        [UIFieldInit("Image")]
        public CImage Image;
        [UIFieldInit("IconItem")]
        public CImage IconItem_Image;
        [UIFieldInit("IconItem")]
        public FloatTipInvoker IconItem_FloatTipInvoker;

        public void PoolSetData(string data)
        {
            var datas = data.Split('|');
            if (datas.Length==2)
            {
                Image.SetSprite(datas[0]);
                var ContentStrID = 0;
                int.TryParse(datas[1], out ContentStrID);
                IconItem_FloatTipInvoker.ContentStrID = ContentStrID;
            }

        }
    }
}
