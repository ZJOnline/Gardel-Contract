using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class ExchangeBatchView_Item : UIControllerBase, IUIPool<RewardView>
    {
        [UIFieldInit("CommItem")]
        public CommItem CommItem;

        private long baseNum;

        protected override void OnAwake()
        {
            EventManager.Regist(HotfixEventId.OnExchangeBatchViewChanged, OnBatchTimeChanged);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(HotfixEventId.OnExchangeBatchViewChanged, OnBatchTimeChanged);
        }

        private void OnBatchTimeChanged(object batchTime_obj)
        {
            if (batchTime_obj is long batchTime)
                CommItem.SetNumber(baseNum * batchTime);
        }

        public void PoolSetData(RewardView data)
        {
            CommItem.SetData(data);
            baseNum = data.Num;
        }

    }
}
