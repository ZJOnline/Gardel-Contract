using DG.Tweening;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using UnityEngine;

namespace ETHotfix
{
    public class StarrySkyTreasureViewPoint : UIControllerBase
    {
        [UIFieldInit("PointImage")]
        public CImage PointImage;
        [UIFieldInit("RewardViewFloatInvoker")]
        public ETHotfix.RewardViewFloatInvoker RewardViewFloatInvoker;
        [UIFieldInit("PointRingImage")]
        public CImage PointRingImage;
        [UIFieldInit("PointVFX")]
        public UnityEngine.GameObject PointVFX;

        private StarTreasureChooseItem itemData;
        private UIEffectObject winVFX;

        private StarrySkyTreasureManager mgr => GameDocument.Instance.StarrySkyTreasureManager;
        
        public string GetColorImage(StarTreasureChooseItem item,bool isRing = false)
        {
            string resname = string.Empty;
            switch (item.PoolColor)
            {
                case ENUMStarTreasureRewardPoolColor.EstrcBlue:
                    resname = UISpriteLoader.StarrySkyTreasureView._xkbz_lan;
                    break;
                case ENUMStarTreasureRewardPoolColor.EstrcPurple:
                    resname = UISpriteLoader.StarrySkyTreasureView._xkbz_zi;
                    break;
                case ENUMStarTreasureRewardPoolColor.EstrcOrange:
                    resname = UISpriteLoader.StarrySkyTreasureView._xkbz_cheng;
                    break;
                case ENUMStarTreasureRewardPoolColor.EstrcRed:
                    resname = UISpriteLoader.StarrySkyTreasureView._xkbz_hong;
                    break;      
                default:
                    resname = UISpriteLoader.StarrySkyTreasureView._xkbz_lan;
                    break;
            }

            if (isRing)
            {
                resname += "di";
            }
            else if (item.Status == ENUMStarTreasureItemStatus.SttStatusGet || mgr.StarTreasureInfo.ChooseItems.Count == 0)
            {
                resname += "_wkq";
            }

            return resname;
        }

        private string GetWinVFXStr()
        {
            string resname = string.Empty;
            switch (itemData.PoolColor)
            {
                case ENUMStarTreasureRewardPoolColor.EstrcBlue:
                    resname = UIEffectloader.ui_xingkongbaozang_lan;
                    break;
                case ENUMStarTreasureRewardPoolColor.EstrcPurple:
                    resname = UIEffectloader.ui_xingkongbaozang_zi;
                    break;
                case ENUMStarTreasureRewardPoolColor.EstrcOrange:
                    resname = UIEffectloader.ui_xingkongbaozang_cheng;
                    break;
                case ENUMStarTreasureRewardPoolColor.EstrcRed:
                    resname = UIEffectloader.ui_xingkongbaozang_hong;
                    break;      
                default:
                    resname = UIEffectloader.ui_xingkongbaozang_lan;
                    break;
            }

            return resname;
        }

        public void SetData(StarTreasureChooseItem item)
        {
            itemData = item;
            PointRingImage.SetSprite(GetColorImage(item,true));
            PointRingImage.SetNativeSize();
            
            PointImage.SetSprite(GetColorImage(item));
            PointImage.SetNativeSize();
            
            if (mgr.StarTreasureInfo.ChooseItems.Count == 0)
            {
                return;
            }
            
            RewardView rewardView = new RewardView(mgr.GetReward(item));
            RewardViewFloatInvoker.SetRewardView(rewardView,true);
        }

        public void TryPlayDraw()
        {
            if (itemData.Status == ENUMStarTreasureItemStatus.SttStatusChoose)
            {
                PointRingImage.transform.DOLocalRotate(new Vector3(0, 0, 720), 1, RotateMode.FastBeyond360);
            }
        }

        public void PlayWinVFX()
        {
            // PointRingImage.transform.DOLocalRotate(new Vector3(0, 0, 720), 1, RotateMode.FastBeyond360);
            if (winVFX == null)
            {
                winVFX = CreateUIEffect(GetWinVFXStr(), PointVFX.transform);
            }

            Timer_DelayAction(1.0f, OnTimerWinVFX);
        }

        private void OnTimerWinVFX()
        {
            ReleaseUIEffect(winVFX);
            winVFX = null;
        }
    }
}