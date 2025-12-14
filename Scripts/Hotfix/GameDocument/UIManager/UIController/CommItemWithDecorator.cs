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
    /// <summary>
    /// 带有装饰物的item
    /// </summary>
    public partial class CommItemWithDecorator : UIControllerBase, ICommItemWithDecorator
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Decorator")]
        public GameClass.UI.LocalizationImage Decorator;

        private bool hasOrnament;
        public bool HasOrnament
        {
            get => hasOrnament;
            set
            {
                hasOrnament = value;
                Decorator.gameObject.SetActive(hasOrnament);
            }
        }
        
        public void SetRewardView(RewardView view)
        {
            Decorator.gameObject.SetActive(false);
            CommItem_CommItem.SetRewardView(view);
        }

        public void PoolSetData(Reward data)
        {
            SetRewardView(new RewardView(data));
        }

        public void PoolSetData(RewardView data)
        {
            SetRewardView(data);
        }

        public void SetData(RewardView data)
        {
            SetRewardView(data);
        }

        public void SetDecorator(bool hasDecorator)
        {
            Decorator.gameObject.SetActive(hasDecorator);
        }
    }
}