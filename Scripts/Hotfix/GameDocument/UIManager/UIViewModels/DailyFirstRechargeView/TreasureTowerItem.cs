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
    public partial class TreasureTowerItem : UIControllerBase, IUIPool<RewardView>, ILaoHuJiEffectItem
    {
        [UIFieldInit("Mask")]
        public UnityEngine.UI.Image Mask;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Received")]
        public UnityEngine.UI.Image Received;
        [UIFieldInit("Choes")]
        public UnityEngine.UI.Image Choes;

        public bool IsAlreadyOwned
        {
            set
            {
                Received.gameObject.SetActive(value);
                if (value)
                {
                    CommItem_CommItem.CloesEffect();
                    Mask.gameObject.SetActive(false);
                }
                else
                {
                    CommItem_CommItem.OpenEffectByActivity();
                }
            }
        }

        DailyFirstRechargeManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.DailyFirstRechargeManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(RewardView data)
        {
            CommItem_CommItem.SetData(data);
            Choes.gameObject.SetActive(false);
        }

        public void ChoesItem(bool isChoes)
        {
            Choes.gameObject.SetActive(isChoes);
            Mask.gameObject.SetActive(!isChoes);
        }
        public void SetMaskEnable(bool enable)
        {
            Mask.gameObject.SetActive(enable);
        }
        public void HideEffect()
        {
            Mask.gameObject.SetActive(false);
            Choes.gameObject.SetActive(false);
        }
        public async ETTask ShowGetAwardEffect()
        {

        }
    }
}