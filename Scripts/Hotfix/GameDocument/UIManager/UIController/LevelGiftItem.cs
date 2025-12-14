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
    public partial class LevelGiftItem : UIControllerBase
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Lock")]
        public UnityEngine.UI.Image Lock;
        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText_LocalizationText;
        [UIFieldInit("LocalText")]
        public UnityEngine.UI.Outline LocalText_Outline;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("LevelGiftItem")]
        public ButtonEx LevelGiftItem_ButtonEx;
        [UIFieldInit("LevelGiftItem")]
        public SimpleRaycast LevelGiftItem_SimpleRaycast;
        [UIFieldInit("target")]
        public UnityEngine.GameObject target;
        [UIFieldInit("raycast")]
        public SimpleRaycast raycast;
        [UIFieldInit("animation")]
        public UnityEngine.UI.Image animation_Image;
        [UIFieldInit("animation")]
        public UnityEngine.Animation animation_Animation;
        [UIFieldInit("effect1")]
        public UnityEngine.GameObject effect1;




        public const int levelGiftType = 7;
        bool isLock = false;
        protected override void OnAwake()
        {
            LevelGiftItem_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            if (!isLock)
            {
                if (item != null)
                {
                    GameDocument.Instance.BagManager.UseItem(item.ConfigItem.id, 1);
                }
            }
        }

        protected override void OnShow()
        {
            BagManager_OnBagUpdate();
            GameDocument.Instance.BagManager.OnBagUpdate += BagManager_OnBagUpdate;
            GameDocument.Instance.PlayerManager.OnLevelUpdate += PlayerManager_OnLevelUpdate;
        }

     
        protected override void OnHide()
        {
            GameDocument.Instance.BagManager.OnBagUpdate -= BagManager_OnBagUpdate;
            GameDocument.Instance.PlayerManager.OnLevelUpdate -= PlayerManager_OnLevelUpdate;
        }
        private void PlayerManager_OnLevelUpdate()
        {
            UpdateView();
        }

        BagItem item;

        private void UpdateView()
        {
            item = GameDocument.Instance.BagManager.BagItems.FirstOrDefault((bagItem) => bagItem.ConfigItem.specialtype == levelGiftType);
            if (item != null)
            {
                target.gameObject.SetActive(true);
                Show();
                CommItem_CommItem.SetData(new RewardView((int)RewardTypeEnum.RteItem, item.ConfigItem.id, 0));
                if (GameDocument.Instance.PlayerManager.PlayerLv >= item.ConfigItem.useneedlv)
                {//已解锁
                    isLock = false;
                    Lock.gameObject.SetActive(false);
                    effect.gameObject.SetActive(true);
                    effect1.gameObject.SetActive(true);
                    animation_Animation.Play();
                    LocalText_LocalizationText.text = GameDocument.Instance.StrLib[2607];
                    raycast.gameObject.SetActive(true);
                }
                else
                {//未解锁
                    isLock = true;
                    Lock.gameObject.SetActive(true);
                    effect.gameObject.SetActive(false);
                    effect1.gameObject.SetActive(false);
                    animation_Animation.Stop();
                    LocalText_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[1792], item.ConfigItem.useneedlv);
                    raycast.gameObject.SetActive(false);
                }
            }
            else
            {
                target.gameObject.SetActive(false);
            }
        }

        private void BagManager_OnBagUpdate()
        {
            UpdateView();

        }


    }
}