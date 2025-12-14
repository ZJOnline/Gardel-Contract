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
    public partial class PaymentControlItem : UIControllerBase,ILockPay
    {

        protected override void OnAwake()
        {
            LockPay();
        }
        protected override void OnShow()
        {
            LockPay();
        }

        public void LockPay()
        {
            if (GameDocument.Instance.GameConfig.islockpayment)
            {
                gameObject.SetActive(false);
            }
        }
    }
}