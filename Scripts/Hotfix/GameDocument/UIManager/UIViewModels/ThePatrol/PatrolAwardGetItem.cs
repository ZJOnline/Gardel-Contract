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
    public enum PatrolFlyType
    {
        Award,
        Buff,
        Pet
    }
    public partial class PatrolAwardGetItem : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        private CommItem commItem;
        [UIFieldInit("PatrolBuffIcon")]
        private PatrolBuffIcon patrolBuffIcon;
        [UIFieldInit("name")]
        private Text nameText;
        [UIFieldInit("animation")]
        public Animation animation;
        public Transform transform;
        public System.Action<PatrolFlyType> MoveEnd;
        Tweener tweener;
        private PatrolFlyType patrolFlyType;
        public PatrolFlyType PatrolFlyType
        {
            get { return patrolFlyType; }
        }
        protected override void OnAwake()
        {
            transform = gameObject.transform;
        }
        public void SetAwardInfo(RewardView reward)
        {
            patrolFlyType = PatrolFlyType.Award;
            patrolBuffIcon.Hide();
            commItem.Show();
            commItem.SetData(reward);
            nameText.text = reward.Name;
        }
        public void SetPetInfo(RewardView reward)
        {
            patrolFlyType = PatrolFlyType.Pet;
            patrolBuffIcon.Hide();
            commItem.Show();
            commItem.SetData(reward);
            nameText.text = reward.Name;
        }
        public void SetBuffInfo(int data)
        {
            patrolFlyType = PatrolFlyType.Buff;
            patrolBuffIcon.Show();
            commItem.Hide();
            patrolBuffIcon.SetData(data);
        }
        float moveTime = 1f;
        float delayMoveTime = 0.5f;
        public void MoveTo(Vector3 startPos, Vector3 endPos)
        {
            if (tweener != null)
            {
                tweener.Kill();
                tweener = null;
            }
            gameObject.transform.position = startPos;
            tweener = gameObject.transform.DOMove(endPos, moveTime).SetDelay(delayMoveTime);
            tweener.OnCompleteEx(OnMoveEnd);
            PlayAnimation();
        }
        void OnMoveEnd()
        {
            MoveEnd?.Invoke(patrolFlyType);
        }
        protected override void OnHide()
        {
            if (tweener != null)
            {
                tweener.Kill();
                tweener = null;
            }
        }
        public void PlayAnimation()
        {
            if (animation.isPlaying)
            {
                animation.Stop();
            }
            animation.Play();
        }
        public void StopAnimation()
        {
            animation.Stop();
        }
    }
}