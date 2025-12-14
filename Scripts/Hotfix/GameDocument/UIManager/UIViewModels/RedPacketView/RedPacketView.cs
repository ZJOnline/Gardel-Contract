using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("RedPacketView", EnumUIType.Window)]
    public partial class RedPacketView : UIViewModelBase
    {
        private RectTransform rectTf;
        UIPoolItem poolItem;

        private GPCommon.Timer m_checkStateTimer;

        private List<RedPacketItem> allItemList = new List<RedPacketItem>();

        private int xMin;
        private int xMax;
        List<int> posList = new List<int>();
        private float timeRepeat = 1f;


        
        protected override void OnAwake()
        {
            Mask.Alpha = 0.8f;
            poolItem = CreateChildController<UIPoolItem>(UIControllerBase.AssetList.UIPoolItem, VisualRoot.transform);
            poolItem.GetPrfabNameFunc = OnGetName;
            poolItem.gameObject.transform.localScale = Vector3.zero;
            Btn_Blue_ButtonEx.onClick.Add(() =>
            {
                Btn_Blue_ButtonEx.gameObject.transform.parent.gameObject.SetActive(false);
                Info.gameObject.transform.parent.gameObject.SetActive(true);
                m_checkStateTimer.TryKill();
                m_checkStateTimer = GPCommon.Timer.Repeat(GameDocument.Instance.GloryRoadManager.gloryRoadConfig.redbagdropduration, timeRepeat, _updateUI);
                cdtime_RemainTimeCounter.StartCount(GameDocument.Instance.GloryRoadManager.gloryRoadConfig.redbagdropduration);
            });
            cdtime_RemainTimeCounter.OnTimeCounterOver += Cdtime_RemainTimeCounter_OnTimeCounterOver;
        }

        private void Cdtime_RemainTimeCounter_OnTimeCounterOver()
        {
            GameDocument.Instance.GloryRoadManager.Claimredbagrewards();
            while (allItemList.Count > 0)
            {
                allItemList[0].OnKill();
            }
            OnClickMask();
        }

        protected override void OnClickMask()
        {
            if (allItemList.Count == 0)
            {
                base.OnClickMask();
            }
        }


        protected override void OnShow()
        {
            Btn_Blue_ButtonEx.gameObject.transform.parent.gameObject.SetActive(true);
            Info.gameObject.transform.parent.gameObject.SetActive(false);
            rectTf = gameObject.transform as RectTransform;
            xMin = (int)(rectTf.rect.xMin / 100 + 1);
            xMax = (int)(rectTf.rect.xMax / 100 - 1);
            m_checkStateTimer.TryKill();
            cdtime_Text.text = TimeSpan.FromSeconds(GameDocument.Instance.GloryRoadManager.gloryRoadConfig.redbagdropduration).ToStr( ShowTimeType.AutoHourMinuteSecond);
            timeRepeat= GameDocument.Instance.GloryRoadManager.gloryRoadConfig.redbagdropduration * 1.0f / GameDocument.Instance.GloryRoadManager.gloryRoadConfig.redbagmaxcount;
            NumText.text = $"x{GameDocument.Instance.GloryRoadManager.RedPacketCount}";
            // GameDocument.Instance.GloryRoadManager.gloryRoadConfig.redbagdropduration
            // m_checkStateTimer = GPCommon.Timer.Repeat(10, 1, _updateUI);
        }
        private string OnGetName(Type arg, object parameter)
        {
            if (arg == typeof(RedPacketItem))
                return UIControllerBase.AssetList.RedPacketItem;
            return string.Empty;

            //  poolItem.ReleaseItem(newFlyMessage, this);
        }
        private void _updateUI()
        {
            RandPackItem();
        }

        private void RandPackItem()
        {
            posList.Clear();
           // UnityEngine.Random.Range(3, 7)
            for (int i = 0; i <1 ; i++)
            {
                var x = 0;
                do
                {
                    x = UnityEngine.Random.Range(xMin, xMax);
                } while (posList.Contains(x));
                posList.Add(x);
                var newFly = poolItem.CreateItem<RedPacketItem>(this, Node.transform);
                allItemList.Add(newFly);
                (newFly.gameObject.transform as RectTransform).SetLocalPos(x * 100, rectTf.rect.yMax + 50, 0);
                newFly.ClickAction = ClickrRedItem;
                newFly.SetData(rectTf.rect.yMin - 50, UnityEngine.Random.Range(2, 8), () =>
                {
                    allItemList.Remove(newFly);
                    poolItem.ReleaseItem(newFly, poolItem);
                });
            }
        }

        protected override async ETTask OnWillHide()
        {
            while (allItemList.Count > 0)
            {
                allItemList[0].OnKill();
            }
            await Awaiters.Until(() => allItemList.Count == 0);
        }

        private async void ClickrRedItem(RedPacketItem packetItem)
        {
            GameDocument.Instance.GloryRoadManager.RedPacketCount++;
            TipsView.ShowTipsView($"{GameDocument.Instance.StrLib[9229]}+1");
            var start = packetItem.gameObject.transform.position;
            packetItem.OnKill();
            //var uIEffectObject = CreateUIEffect(UIEffectloader.ui_zjm_baoxiang_01, Node.transform);
            //uIEffectObject.gameObject.transform.SetLocalPos(x, y, 0);
            //await Awaiters.Seconds(0.3f);
            //ReleaseUIEffect(uIEffectObject);
            var end = Info.gameObject.transform.position;
            RedPackEffectView.Invok(start, end,()=> 
            {
                NumText.text = $"x{GameDocument.Instance.GloryRoadManager.RedPacketCount}";
            });
        }


        protected override void OnHide()
        {
            m_checkStateTimer.TryKill();
        }
    }
}
