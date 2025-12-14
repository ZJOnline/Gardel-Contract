using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class InscriptionFloatTipViewItem : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("Desc")]
        public GameClass.UI.LocalizationText Desc;
        [UIFieldInit("Image")]
        public CImage Image_Image;
        [UIFieldInit("Image")]
        public UnityEngine.UI.LayoutElement Image_LayoutElement;

        public void PoolSetData(int data)
        {
            setData(data);
        }

        public void setData(int buffId)
        {
            var config = GameDocument.Instance.BossTowerManager.GetBuffDispById(buffId);
            if (config!=null)
            {
                Desc.text = config.GetBuffDesc();
                if (Image_Image!=null)
                {
                    Image_Image.SetSprite(config.icontop);
                }
            }
        }
    }
}
