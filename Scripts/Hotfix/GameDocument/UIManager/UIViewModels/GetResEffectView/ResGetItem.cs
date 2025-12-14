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
namespace ETHotfix
{
    public partial class ResGetItem : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        private CommItem commItem;
        [UIFieldInit("name")]
        private Text nameText;
        [UIFieldInit("animation")]
        public Animation animation;
        public Transform transform;
        protected override void OnAwake()
        {
            base.OnAwake();
            transform = gameObject.transform;
        }
        protected override void OnShow()
        {
            base.OnShow();
        }
        public void SetInfo(RewardView reward)
        {
            commItem.SetData(reward);
            nameText.text = reward.Name;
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