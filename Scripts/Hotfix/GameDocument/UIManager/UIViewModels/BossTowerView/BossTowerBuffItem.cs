using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class BossTowerBuffItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text_Text;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Outline Text_Outline;
        [UIFieldInit("BuffItem")]
        public CImage BuffItem_Image;
        [UIFieldInit("BuffItem")]
        public ButtonEx BuffItem_ButtonEx;
        [UIFieldInit("BuffItem")]
        public FloatTipInvoker BuffItem_FloatTipInvoker;
        [UIFieldInit("BuffItem")]
        public UnityEngine.UI.HorizontalLayoutGroup BuffItem_HorizontalLayoutGroup;

        private int info;
        protected override void OnAwake()
        {

        }

        public void PoolSetData(int data)
        {
            info = data;
            string buffback = UISpriteLoader.OfferReward._common_xs_bg_zi;
            var config = GameDocument.Instance.BossTowerManager.GetBuffDispById(data);
            if (config != null)
            {
                Text_Text.text = GameDocument.Instance.StrLib[config.name];
                BuffItem_FloatTipInvoker.ContentStrID = config.desc;
                if (!string.IsNullOrEmpty(config.uiicon))
                {
                    buffback = config.uiicon;
                }
            }
            else
            {
                Text_Text.text = "";
            }
            BuffItem_Image.SetSprite(buffback);
            BuffItem_Image.SetNativeSize();
            if (Text_Outline != null)
            {
                switch (buffback)
                {
                    case "common_xs_bg_zi":
                        Text_Outline.effectColor = new Color32(40, 0, 82, 255);
                        break;
                    case "common_xs_bg_cheng":
                        Text_Outline.effectColor = new Color32(118, 40, 0, 255);
                        break;
                    case "common_xs_bg_hong":
                        Text_Outline.effectColor = new Color32(118, 0, 22, 255);
                        break;
                    default:
                        Text_Outline.effectColor = new Color32(40, 0, 82, 255);
                        break;
                }
            }
        }

        //public void SetImage(List<int> allBuffs)
        //{
        //    if (allBuffs != null)
        //    {
        //        var name = allBuffs.IndexOf(info) % 2 == 0 ? UISpriteLoader.BossTower_NA._pata_zi : UISpriteLoader.BossTower_NA._pata_h;
        //        BuffItem_Image.SetSprite(name);
        //    }
        //}
    }
}