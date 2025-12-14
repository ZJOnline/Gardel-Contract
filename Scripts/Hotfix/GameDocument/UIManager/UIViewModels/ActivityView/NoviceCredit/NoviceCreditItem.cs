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
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public partial class NoviceCreditItem : UIControllerBase
    {
        [UIFieldInit("AwardItem")]
        private SimpleRaycast AwardItem;
        [UIFieldInit("Number")]
        private Text Number;
        [UIFieldInit("HasGet")]
        private GameObject HasGet;
        [UIFieldInit("CommItem")]
        private CommItem CommItem;
        [UIFieldInit("Effect")]
        private GameObject Effect;
        [UIFieldInit("KeDu")]
        private Image KeDu;
        [UIFieldInit("Sufficient")]
        private GameObject Sufficient;
        NoviceCreditManager manager;
        int key;
        protected override void OnAwake()
        {
            base.OnAwake();
            manager = GameDocument.Instance.NoviceCreditManager;
            AwardItem.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnClick);
        }

        private void OnClick(BaseEventData obj)
        {
            if (manager.CurrentCredit >= key)
                manager.RequestClaimNoviceReward(2, key);
        }

        protected override void OnShow()
        {
            base.OnShow();
            manager.UpdateProgress += OnUpdateView;
            OnUpdateView();
        }
        protected override void OnHide()
        {
            base.OnHide();
            manager.UpdateProgress -= OnUpdateView;
        }
        private void OnUpdateView()
        {
            HasGet.SetActive(manager.HasGetViewCredit.Contains(key));
            Effect.SetActive(!manager.HasGetViewCredit.Contains(key) && manager.CurrentCredit >= key);//可领取的奖励
            if (manager.CurrentCredit >= key)
            {
                KeDu.SetSprite(UISpriteLoader.ActivityNoviceCreditView._qrmb_jdt4);
            }
            else
            {
                KeDu.SetSprite(UISpriteLoader.ActivityNoviceCreditView._qrmb_jdt3);
            }
        }

        public void SetInfo(int credit, RewardView reward)
        {
            key = credit;
            Number.text = credit.ToString();
            CommItem.SetData(reward);
            Effect.SetActive(!manager.HasGetViewCredit.Contains(credit) && manager.CurrentCredit >= credit);//可领取的奖励
            Sufficient.SetActive(manager.CurrentCredit >= credit);
            KeDu.gameObject.SetActive(credit < manager.NoviceCreditCfg.Last().points);
            OnUpdateView();
        }
    }
}