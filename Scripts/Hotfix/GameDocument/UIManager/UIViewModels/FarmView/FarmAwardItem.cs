using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class FarmAwardItem : UIControllerBase, IUIPool<FarmMineAwardInfo>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("Image_gailv")]
        public CImage Image_gailv;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;
        [UIFieldInit("Image_add")]
        public CImage Image_add;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void PoolSetData(FarmMineAwardInfo data)
        {
            CommItem.SetData(data.Reward);
            Image_gailv.gameObject.SetActive(data.IsRatio);
            Image_add.gameObject.SetActive(data.IsUp);
        }
    }
}
