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
    public partial class NormalCardAwardItem : UIControllerBase
    {
        [UIFieldInit("Button")]
        Button button;
        [UIFieldInit("CommItem")]
        CommItemWithName commItem;
        [UIFieldInit("animation")]
        Animation animation;
        public RewardView rewardView;
        public float ClipLength
        {
            get => 0.4f;
        }
        const string clip0 = "ui_chouka_null";
        const string clip1 = "ui_chouka_blue";
        const string clip2 = "ui_chouka_purple";
        const string clip3 = "ui_chouka_orange";
        const string clip4 = "ui_chouka_red";
        public System.Action<int> ClickAction;
        int soundIndex = 0;
        protected override void OnAwake()
        {
            button.onClick.Add(() =>
            {
                PetFragmentConfig petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(rewardView.Id);
                if (petFragment != null)
                {
                    ClickAction?.Invoke(petFragment.petid);
                }
            });

        }
        int quality = 0;
        public void SetReward(Reward reward,bool isCompoundPet)
        {
            soundIndex = 0;
            rewardView = new RewardView(reward);
            commItem.SetData(rewardView);
            var config = GameDocument.Instance.PetViewManager.PetDebrisFindById(reward.Id);
            if (config != null)
            {
                quality = config.debrisrarity;
            }
            bool isNewPet = isCompoundPet;
            switch (quality)
            {
                case 1:
                case 2:
                    animation.clip = animation.GetClip(clip0);
                    soundIndex = 94;
                    break;
                case 3:
                case 4:
                    animation.clip = animation.GetClip(clip1);
                    soundIndex = 94;
                    break;
                case 5:
                case 6:
                    animation.clip = animation.GetClip(clip2);
                    soundIndex = 94;
                    break;
                case 7:
                case 8:
                    animation.clip = animation.GetClip(clip3);
                    if (isNewPet)
                    {
                        soundIndex = 47;
                    }
                    else
                    {
                        soundIndex = 46;
                    }
                    break;
                case 9:
                case 10:
                    animation.clip = animation.GetClip(clip4);
                    if (isNewPet)
                    {
                        soundIndex = 47;
                    }
                    else
                    {
                        soundIndex = 46;
                    }
                    break;
            }
            animation.Play();
        }
        public void PlaySound()
        {
            if (soundIndex > 0)
            {
                AudioManager.PlaySound(soundIndex);
            }
        }


        public void StopAnimation()
        {
            animation.Stop();
        }
        public void EnableClick(bool enable)
        {
            button.interactable = enable;
        }
    }
}