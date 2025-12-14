using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GPCommon;
using Excel;
using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class DrawCardAwardItem : UIControllerBase, ILaoHuJiEffectItem
    {
        [UIFieldInit("AlreadyOwned")]
        public GameObject AlreadyOwned;
        [UIFieldInit("CommItem")]
        public CommItemWithName CommItem;
        [UIFieldInit("ChoesFrame")]
        public GameObject ChoesFrame;
        [UIFieldInit("Button")]
        public ButtonEx ButtonEx;
        [UIFieldInit("animation")]
        public Animation animation;
        [UIFieldInit("yellowEffect")]
        public GameObject yellowEffect;
        [UIFieldInit("redEffect")]
        public GameObject redEffect;
        const string clip0 = "ui_chouka_null";
        const string clip1 = "ui_chouka_blue";
        const string clip2 = "ui_chouka_purple";
        const string clip3 = "ui_chouka_orange";
        const string clip4 = "ui_chouka_red";
        const string clip5 = "ui_chouka_disable";
        ThatCardManager manager;
        public int Id;
        /// <summary>
        /// 奖励
        /// </summary>
        public Reward petReward;
        private bool isAlreadyOwned;
        /// <summary>
        /// 由于版本更替 之前表示的已拥有， 现在表示的是已放弃
        /// </summary>
        public bool IsAlreadyOwned
        {
            get { return isAlreadyOwned; }
            set
            {
                isAlreadyOwned = value;
                if (isAlreadyOwned)
                {
                    CommItem.SetUIGray();
                }
                else
                {
                    CommItem.Recovery();
                }
            }
        }
        PetFragmentConfig petFragment;
        protected override void OnAwake()
        {
            ButtonEx.onClick.Add(OnShowPet);
        }
        protected override void OnShow()
        {
            HideGetImage();
            //animation.Play(clip5);
        }
        private void OnShowPet()
        {
            if (petReward != null)
            {
                PetFragmentConfig petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(petReward.Id);
                if (petFragment != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(petFragment.petid);
                }
            }
        }

        public void SetInfo(HighDrawCardAward highPoolReward)
        {
            HideAllState();
            CommItem.SetRes(highPoolReward.Reward);
            IsAlreadyOwned = highPoolReward.Owend;
            Id = highPoolReward.Id;
            //gameObject.name = Id.ToString();
            petReward = highPoolReward.Reward;
            petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(petReward.Id);
            //yellowEffect.SetActive(IsAlreadyOwned && petFragment.debrisrarity == ThatCardManager.NeedShowQuilty);
            //redEffect.SetActive(IsAlreadyOwned && petFragment.debrisrarity > ThatCardManager.NeedShowQuilty);
        }
        public void HideAllState()
        {
            HideGetImage();
            ChoesItem(false);
            HideGetAwardEffect();
            yellowEffect.SetActive(false);
            redEffect.SetActive(false);
        }
        public void ShowGetImage()
        {
            AlreadyOwned.gameObject.SetActive(true);
        }
        public void HideGetImage()
        {
            AlreadyOwned.gameObject.SetActive(false);
        }
        float time = 0.2f;
        private int soundIndex;

        public void ChoesItem(bool choes)
        {
            ChoesFrame.SetActive(choes);
        }
        public async ETTask ShowGetAwardEffect()
        {
            //ChoesFrame.SetActive(false);
            PlayAniamtion();
            if (petFragment != null)
            {
                yellowEffect.SetActive(petFragment.debrisrarity == ThatCardManager.NeedShowQuilty);
                redEffect.SetActive(petFragment.debrisrarity > ThatCardManager.NeedShowQuilty);
            }
            await time;
            if (soundIndex > 0)
            {
                AudioManager.PlaySound(soundIndex);
            }
            HideGetAwardEffect();
        }
        public void ShowEffect() {
            if (petFragment != null)
            {
                yellowEffect.SetActive(petFragment.debrisrarity == ThatCardManager.NeedShowQuilty);
                redEffect.SetActive(petFragment.debrisrarity > ThatCardManager.NeedShowQuilty);
            }
            ChoesFrame.SetActive(true);
        }
        public void HideChoesEffect()
        {
            ChoesFrame.SetActive(false);
        }
        public void PlayAniamtion()
        {
            StopAnimation();
            soundIndex = 0;
            int quality = 0;
            if (petFragment != null)
            {
                quality = petFragment.debrisrarity;
            }
            bool isNewPet = GameDocument.Instance.PetViewManager.IsCompoundNewPet(petReward.Id);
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
            Debug.Log("播放动画");
            animation.Play();
        }
        public void StopAnimation()
        {
            animation.Stop();
        }
        public void HideGetAwardEffect()
        {
            animation.Play(clip5);
        }
        protected override void OnHide()
        {
            StopAnimation();
        }
    }

}