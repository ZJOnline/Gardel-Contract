using System;
using DG.Tweening;
using GPCommon;
using UnityEngine;

namespace ETHotfix
{
    public class TrainingRoleCtrl : UIControllerBase
    {
        [UIFieldInit("SelfRoleParent")]
        public UnityEngine.GameObject SelfRoleParent;
        [UIFieldInit("Transfer")]
        public UnityEngine.GameObject Transfer;
        

        private QMainRole mainRole;
        private bool isMoving;
        private bool isTransfer;
        public Action<bool> OnRoleMoveComplete;
        public Vector3 LocalPosition
        {
            get => gameObject.transform.localPosition;
            set => gameObject.transform.localPosition = value;
        }

        protected override void OnAwake()
        {
            CreateRole();
        }

        private void CreateRole()
        {
            if (GameDocument.Instance.PlayerManager.Sex == 0)
            {
                mainRole = CreateChildController<QMainRole>(AssetList.QMainRole2, SelfRoleParent.transform);
            }
            else
            {
                mainRole = CreateChildController<QMainRole>(AssetList.QMainRole1, SelfRoleParent.transform);
            }
        }

        public void WalkTo(Vector3 localPos,float duration)
        {
            if (localPos == gameObject.transform.localPosition)
            {
                return;
            }
            isTransfer = false;
            if (duration == 0)
            {
                gameObject.transform.localPosition = localPos;
                OnCompletedMainRoleMove();
            }
            mainRole.PlayWalk();
            var dir = localPos - gameObject.transform.localPosition;
            mainRole.SetDir(dir.x > 0);
            isMoving = true;
            gameObject.transform.DOLocalMove(localPos, duration).OnComplete(OnCompletedMainRoleMove);
        }

        public async void TransferTo(Vector3 localPos,float delay=2.0f)
        {
            isTransfer = true;
            mainRole.PlayIdle();
            var dir = localPos - gameObject.transform.localPosition;
            mainRole.SetDir(dir.x > 0);
            isMoving = true;
            await Awaiters.Seconds(delay);
            LocalPosition = localPos;
            OnCompletedMainRoleMove();
            // Timer_DelayAction(delay, OnTimerTransfer);
        }

        // private void OnTimerTransfer()
        // {
        //     OnCompletedMainRoleMove();
        // }

        public bool IsMoving()
        {
            return isMoving;
        }
        // private void MainRoleMoveToPoint(int pointId, float duration)
        // {
        //     TrainingViewPoint point;
        //     if (!createdPointDict.TryGetValue(pointId, out point))
        //     {
        //         return;
        //     }
        //
        //     if (mgr.TrainInfo.CurrPos == mainRoleLastPointId)
        //     {
        //         return;
        //     }
        //     
        //     if (duration == 0)
        //     {
        //         StartFlag.transform.localPosition = point.gameObject.transform.localPosition;
        //         OnCompletedMainRoleMove();
        //     }
        //     else
        //     {
        //         mainRole.PlayWalk();
        //         StartFlag.transform.DOLocalMove(point.gameObject.transform.localPosition, duration)
        //             .OnComplete(OnCompletedMainRoleMove);
        //     }
        //
        //     MoveToScreenCenter(point.gameObject.transform, duration);            
        // }

        private async void OnCompletedMainRoleMove()
        {
            mainRole.PlayIdle();
            isMoving = false;
            OnRoleMoveComplete?.Invoke(isTransfer);
        }        
    }
}