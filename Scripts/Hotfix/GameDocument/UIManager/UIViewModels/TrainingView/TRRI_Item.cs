using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class TRRI_Item : UIControllerBase, IUIPool<RewardView>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("ImageGet")]
        public CImage ImageGet;


        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void PoolSetData(RewardView data)
        {
            CommItem.SetData(data);
        }

        public void SetIsGet(bool isget)
        {
            ImageGet.gameObject.SetActive(isget);
        }
    }
}
