using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ORRRewardItem : UIControllerBase, IUIPool<RewardView>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("Image")]
        public CImage Image;

        public RewardView data { get; private set; }

        protected override void OnAwake()
        {
            
        }

        protected override void OnShow()
        {
            CommItem.OnClick += OnItemClick;
        }

        public void PoolSetData(RewardView _data)
        {
            data = _data;
            ShowSelect(false);
            CommItem.SetData(data);
        }

        public void ShowSelect(bool show)
        {
            Image.gameObject.SetActive(show);
        }

        protected override void OnHide()
        {
            CommItem.OnClick -= OnItemClick;
        }

        private void OnItemClick()
        {
            GameDocument.Instance.OfferRewardManager.action_ReleaseRewardSelect.Invoke(this);
        }
    }
}
