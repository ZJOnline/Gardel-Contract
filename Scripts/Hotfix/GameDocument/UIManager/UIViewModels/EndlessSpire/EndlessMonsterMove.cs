using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System;
using ETModel;

namespace ETHotfix
{
    public class EndlessMonsterMove : UIControllerBase
    {
        private bool isDis;
        private float endPos;
        private float duration = 8;
        private float startPos;
        private Tweener tween;
        Coffee.UIExtensions.UIFlip flilp;
        protected override void OnAwake()
        {
            flilp = gameObject.GetComponent<Coffee.UIExtensions.UIFlip>();
        }
        public bool startBool;
        public void SetPos(float startPos, float endPos)
        {
            startBool = (endPos - startPos) < 0;
            gameObject.GetComponent<Coffee.UIExtensions.UIFlip>().horizontal = startBool;
            gameObject.transform.SetLocalPosX(startPos);
            if (tween != null)
            {
                tween.Complete(false);
                tween.Kill();               
                tween = gameObject.transform.DOLocalMoveX(endPos, duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo).OnStepCompleteEx(OnComplete);
            }
            else
            {
                tween = gameObject.transform.DOLocalMoveX(endPos, duration).SetEase(Ease.Linear).SetLoops(-1, LoopType.Yoyo).OnStepCompleteEx(OnComplete);
            }
        }
        int i = 0;
        private void OnComplete()
        {
            flilp.horizontal = tween.CompletedLoops() % 2 == 0 ? startBool : !startBool;
        }
    }

}