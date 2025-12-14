using ETHotfix.GameManager;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class TrainingViewRoad : UIControllerBase
    {
        [UIFieldInit("BgImage")]
        public CImage BgImage;
        
        private UIEffectObject pathEffect;
        private int index;
        private int roadCount;
        private bool isBranchWayHide;
        private bool isNextPass;
        private Timer delayTimer;
        private Timer updateTimer;
        // public TrainingViewRoad(GameObject go,int roadIdx, int roadCount)
        // {
        //     index = roadIdx;
        //     this.roadCount = roadCount;
        //     mainView = GameDocument.Instance.UIManager.GetUIViewModel<TrainingView>();
        // }

        // protected override void OnAwake()
        // {
        //     
        // }

        public void SetData(TrainingRoadGroup group,int roadIdx)
        {
            isBranchWayHide = false;
            index = roadIdx;
            roadCount = group.RoadGroupPosList.Count;
            // gameObject.name = gameObject.name + " " + index;
            SetRoadStatus(group);
        }

        public void SetRoadStatus(TrainingRoadGroup group)
        {
            if (group.IsNext)
            {
                SetNextPassStatus();
            }
            else if (group.IsLock)
            {
                SetLockStatus();
            }
            else
            {
                SetUnlockStatus();
            }
        }
        
        public void SetUnlockStatus()
        {
            Clear();
            BgImage.SetSprite(UISpriteLoader.TrainingView._icon_cj_taizi2);
        }

        public void SetLockStatus()
        {
            Clear();
            BgImage.SetSprite(UISpriteLoader.TrainingView._icon_cj_taizi2_suo);
        }

        public void SetNextPassStatus()
        {
            BgImage.SetSprite(UISpriteLoader.TrainingView._icon_cj_taizi2);
            delayTimer?.TryKill();
            delayTimer = Timer_DelayAction(index * 0.5f, OnDelayAction);
        }

        private void OnDelayAction()
        {
            if (pathEffect == null)
            {
                pathEffect = CreateUIEffect(UIEffectloader.ui_xlc_lujing_001, gameObject.transform);
            }
            else
            {
                pathEffect.Play();
            }
            updateTimer?.TryKill();
            updateTimer = Timer_EndlessRepeat(roadCount*0.5f+1, OnUpdateAction);
        }

        private void OnUpdateAction()
        {
            if (gameObject.activeSelf)
            {
                pathEffect?.Play();
            }
        }
        
        protected override void OnHide()
        {
            // delayTimer?.TryKill();
            // delayTimer = null;
            // updateTimer?.TryKill();
            // updateTimer = null;
            
            if (pathEffect != null)
            {
                ReleaseUIEffect(pathEffect);
                pathEffect = null;
            }

        }

        protected override void OnDispose()
        {
            delayTimer?.TryKill();
            delayTimer = null;
            updateTimer?.TryKill();
            updateTimer = null;            
        }

        private void Clear()
        {
            OnHide();
            OnDispose();
        }
        public void SetShow()
        {
            if (delayTimer != null && pathEffect == null)
            {
                pathEffect = CreateUIEffect(UIEffectloader.ui_xlc_lujing_001, gameObject.transform);
            }
            gameObject.SetActiveEx(!isBranchWayHide);
        }

        public void SetHide()
        {
            gameObject.SetActiveEx(false);
        }

        public void BranchWayHide()
        {
            isBranchWayHide = true;
            SetHide();
        }
    }
}