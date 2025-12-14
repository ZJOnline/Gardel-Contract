using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
namespace ETHotfix
{
    public partial class PetMapCenter : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("propProcessItem")]
        public ETHotfix.BallProgressItem propProcessItem_BallProgressItem;
        [UIFieldInit("propProcessItem")]
        public ButtonEx propProcessItem_ButtonEx;
        [UIFieldInit("propProcessItem")]
        public SimpleRaycast propProcessItem_SimpleRaycast;
        [UIFieldInit("petNumber")]
        public GameClass.UI.LocalizationText petNumber;
        [UIFieldInit("collocetLvl")]
        public GameClass.UI.LocalizationText collocetLvl;
        [UIFieldInit("exp")]
        public GameClass.UI.LocalizationText exp;
        [UIFieldInit("qiuman")]
        public UnityEngine.GameObject qiuman;
        [UIFieldInit("fly")]
        public UnityEngine.Animation fly_Animation;
        [UIFieldInit("fly")]
        public AudioPlayer fly_AudioPlayer;
        [UIFieldInit("maxLvl")]
        public GameClass.UI.LocalizationText maxLvl;



        float flyTime = 0.3f;
        float hitTime = 0.2f;
        Vector3 startPos = new Vector3(-516, -269, 0);

        PetMapManager mapManager;
        bool isPlayingAnimation = false;
        protected override void OnAwake()
        {
            mapManager = GameDocument.Instance.PetMapManager;
            propProcessItem_ButtonEx.onClick.Add(OnLvlUp);
            AnimationEventUtil eventUtil = fly_Animation.AddAnimationEventUtil();
            eventUtil.PlayeEnd = OnFlyEnd;
            fly_Animation.clip.AddPlayEndEvent();
            RestAnimation();
        }

        private void OnLvlUp()
        {
            GameDocument.Instance.UIManager.ShowUI<PetMapLvlUpView>();
        }

        protected override void OnShow()
        {
            mapManager.UpdatePetCollectAction += OnUpdatePetCollect;
            mapManager.CollectionLvlUpAction += OnCollectionLvlUpAction;
            mapManager.CollectExpAction += MapManager_CollectExpAction;
            RefreshPetCollectInfo();
        }
        protected override void OnHide()
        {
            mapManager.UpdatePetCollectAction -= OnUpdatePetCollect;
            mapManager.CollectionLvlUpAction -= OnCollectionLvlUpAction;
            mapManager.CollectExpAction -= MapManager_CollectExpAction;
            RestAnimation();
        }
        void OnCollectionLvlUpAction()
        {
        }

        private void OnUpdatePetCollect()
        {
            RefreshPetCollectInfo();
        }
        void RefreshPetCollectInfo()
        {
            if (isPlayingAnimation)//播放动画时，不刷新view
                return;
            petNumber.text = string.Format("{0}/{1}", mapManager.CollectedPetCount, GameDocument.Instance.PetViewManager.PetBasePropertyList.Where((it) => it.showmap == 1).Count());
            var currentLvlCollect = mapManager.GetCurrentCollectConfig();
       

            collocetLvl.text = mapManager.CollectLvl.ToString();
            if (mapManager.IsMaxLvl)
            {
                maxLvl.gameObject.SetActive(true);
                exp.gameObject.SetActive(false);
                propProcessItem_BallProgressItem.SetProgress(1);
            }
            else
            {
                maxLvl.gameObject.SetActive(false);
                exp.gameObject.SetActive(true);
                exp.text = string.Format("{0}/{1}", mapManager.CurExp, currentLvlCollect.upexp);
                float progress = (float)mapManager.CurExp / currentLvlCollect.upexp;
                qiuman.gameObject.SetActive(progress >= 1);
                propProcessItem_BallProgressItem.SetProgress(progress);
            }
         
        }

        private void MapManager_CollectExpAction()
        {
            if (fly_Animation.isPlaying)
                fly_Animation.Stop();
            isPlayingAnimation = true;
            fly_Animation.gameObject.SetActive(true);
            fly_Animation.Play();
        }
        void OnFlyEnd(string clip)
        {
            isPlayingAnimation = false;
            fly_Animation.gameObject.SetActive(false);
            RefreshPetCollectInfo();
        }
        void RestAnimation()
        {
            isPlayingAnimation = false;
            fly_Animation.gameObject.SetActive(false);
            qiuman.gameObject.SetActive(false);
        }

        public void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                MapManager_CollectExpAction();
            }
        }
    }
}