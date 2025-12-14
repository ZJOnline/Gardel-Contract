using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using DG.Tweening;

namespace ETHotfix
{
    public interface IPatrolAnimationPoint
    {
        void PlayMoveAnimation();
        ETTask PlayShowAnimation();
        void HidePoint();
        void ShowPoint();

    }

    public partial class PatrolPointItem : UIControllerBase, IPatrolAnimationPoint
    {

        [UIFieldInit("animationPatrolPointItem")]
        public UnityEngine.UI.Image animationPatrolPointItem_Image;
        [UIFieldInit("animationPatrolPointItem")]
        public UnityEngine.Animation animationPatrolPointItem_Animation;
        [UIFieldInit("target")]
        public UnityEngine.GameObject target;

        public ExploreItem exploreItem;
        public float showAnimationTime = 1f;

        string ShowClip = "ui_PatrolPointItem_01";
        string MoveClip = "ui_PatrolPointItem_02";
        public Vector3 baseSize = Vector3.one;
        public Vector3 basePos=new Vector3(0, 30.52f);
        public void SetSprite(string sprite)
        {
            animationPatrolPointItem_Image.SetSprite(sprite);
        }
        public Vector3 GetPos()
        {
            return gameObject.transform.position;
        }
        public void PlayShowInit()
        {
        }

        public void PlayMoveAnimation()
        {
            animationPatrolPointItem_Animation.Play(MoveClip);
        }

        public async ETTask PlayShowAnimation()
        {
            animationPatrolPointItem_Animation.Play(ShowClip);
            await showAnimationTime;
        }
        public void SetExploreItem(ExploreItem exploreItem)
        {
            this.exploreItem = exploreItem;
        }

        public void HidePoint()
        {
            Hide();
        }

        public void ShowPoint()
        {
            Show();
        }
        protected override void OnHide()
        {
            if (animationPatrolPointItem_Animation != null && !animationPatrolPointItem_Animation.Equals(null))
            {
                (animationPatrolPointItem_Animation.transform as RectTransform).anchoredPosition = basePos;
                animationPatrolPointItem_Animation.transform.localScale = baseSize;
            }
        }
    }
}