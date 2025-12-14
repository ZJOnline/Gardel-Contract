using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MainLineItemImageLight : UIControllerBase
    {
        [UIFieldInit("MainLineItemImageLight")]
        public DG.Tweening.DOTweenAnimation MainLineItemImageLight_DOTweenAnimation;
        [UIFieldInit("MainLineItemImageLight")]
        public CImage MainLineItemImageLight_Image;

        public void SetImage(string resImage)
        {
            Debug.Log($"{resImage}_light");
            MainLineItemImageLight_Image.SetSprite($"{resImage}_light", true);
        }

    }


}
