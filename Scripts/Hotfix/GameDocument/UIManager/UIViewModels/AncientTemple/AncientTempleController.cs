using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;
using SuperScrollView;

namespace ETHotfix
{
    public class AncientTempleController : UIControllerBase
    {
        [UIFieldInit("BackBtn")]
        public ButtonEx backBtn;
        [UIFieldInit("CardPoolScrollView")]
        public SuperScrollView.LoopListView cardPoolScrollView;
        [UIFieldInit("drawBtnOne")]
        public ButtonEx drawBtnOne;
        [UIFieldInit("drawBtnTen")]
        public ButtonEx drawBtnTen;
        [UIFieldInit("CurrencyBar1")]
        public ETHotfix.CurrecyBar currencyBar1;
        [UIFieldInit("CurrencyBar2")]
        public ETHotfix.CurrecyBar currencyBar2;
        [UIFieldInit("countDownPlayer")]
        public ETHotfix.CountDownPlayerCtrl countDownPlayer;
        [UIFieldInit("useItemToggle")]
        public ETHotfix.CommToggle useItemToggle;
        [UIFieldInit("MapBtn")]
        public ButtonEx mapBtn;
        [UIFieldInit("Models")]
        public List<RawImage> listModelNode;
        [UIFieldInit("nextText")]
        public Text nextText;
        [UIFieldInit("consumeBarOne")]
        public ConsumeBar consumeBarOne;
        [UIFieldInit("consumeBarTen")]
        public ConsumeBar consumeBarTen;
        [UIFieldInit("arrowLeft")]
        public ButtonEx arrowLeft;
        [UIFieldInit("arrowRight")]
        public ButtonEx arrowRight;
        [UIFieldInit("probability")]
        public ETHotfix.UIControlPool probabilityPool;

        private AncientTempleManager manager;
        public bool isUseItem;
        private bool isReqing;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.AncientTempleManager;
            backBtn.onClick.Add(() => { GameDocument.Instance.UIManager.GetUIViewModel<AncientCallView>().Hide(); });
            currencyBar1.SetType(MoneyType.Coupon);
            currencyBar2.SetType(MoneyType.Item, null, (int)ItemIDEnum.AncientTempleKey);
            drawBtnOne.onClick.Add(() => { DrawCard(AncientTempleManager.DrawCount.One); });
            drawBtnTen.onClick.Add(() => { DrawCard(AncientTempleManager.DrawCount.Ten); });
            mapBtn.onClick.Add(ShowMapView);
            arrowLeft.onClick.Add(() => { ScrollItem(true); });
            arrowRight.onClick.Add(() => { ScrollItem(false); });
            useItemToggle.ChoesAction = OnToggleValueChanged;
        }

        private void ScrollItem(bool isLeft)
        {
            if (cardPoolScrollView.ShownItemCount <= 0) return;
            int count = cardPoolScrollView.ShownItemCount;
            LoopListViewItem closestItem = cardPoolScrollView.GetShownItemByIndex(0);
            //Debug.Log("shown item count:" + count);
            for (int i = 0; i < count; i++)
            {
                var currentItem = cardPoolScrollView.GetShownItemByIndex(i);
                //Debug.Log(String.Format("current item's index is {0},distance is {1}", currentItem.ItemIndex, currentItem.DistanceWithViewPortSnapCenter));
                if(Mathf.Abs(currentItem.DistanceWithViewPortSnapCenter) < Mathf.Abs(closestItem.DistanceWithViewPortSnapCenter))
                {
                    closestItem = currentItem;
                }
            }
            //Debug.Log("closest item index:" + closestItem.ItemIndex);
            if(isLeft)
            {
                cardPoolScrollView.MovePanelToItemIndex(Mathf.Clamp(closestItem.ItemIndex - 3, 0, manager.listCardPoolInfo.Count), 0);
            }
            else
            {
                cardPoolScrollView.MovePanelToItemIndex(Mathf.Clamp(closestItem.ItemIndex - 1, 0, manager.listCardPoolInfo.Count), 0);
            }
        }

        protected override void OnShow()
        {
            manager.RefreshViewHandle += RefreshView;
            manager.DrawCardHandle += OnDrawCard;

            manager.RequestRollCardPanel();
        }

        protected override void OnHide()
        {
            manager.RefreshViewHandle -= RefreshView;
            manager.DrawCardHandle -= OnDrawCard;
        }

        private async void ShowMapView()
        {
            if (isReqing) return;
            isReqing = true;
            await GameDocument.Instance.ThatCardManager.ReqDrawRateInfo();
            isReqing=false;
            //不显示普通魔灵
            GameDocument.Instance.UIManager.ShowUI<DrawcardMapView>().SetData(DrawCardMapPetType.ElitePet|DrawCardMapPetType.EpicPet|DrawCardMapPetType.AncientPet);
        }

        private void RefreshView()
        {
            cardPoolScrollView.UpdateList<RollCard, AncientTempleCardPoolItem>(this, manager.listCardPoolInfo);
            int moveIndex = manager.activetyPoolIndex - 1 - 2 < 0 ? 0 : manager.activetyPoolIndex - 1 - 2;
            cardPoolScrollView.MovePanelToItemIndex(moveIndex, 0);
            //Debug.Log("next refresh time :" + manager.NextRefreshTime);
            long nextTimeStamp = manager.NextRefreshTime == default(long) ? CommonTools.WeeklyRefreshTime.DateTimeToTimestamp() : manager.NextRefreshTime;//后面会改
            countDownPlayer.SetEndTime(nextTimeStamp, (timeCount) =>
             {
                 string showString = String.Empty;

                 if (timeCount >= 0)
                 {
                     showString = TimeSpan.FromMilliseconds(timeCount).ToAutoDHMS();
                 }
                 return showString;
             });

            List<int> showModelIds = manager.activityPool.showmodel;
            List<List<int>> modelPosition = manager.activityPool.modelposition;
            for (int i = 0, count = showModelIds.Count; i < count; i++)
            {
                RawImage currentModel = listModelNode[i];
                currentModel.ShowUIModel(showModelIds[i]);
                currentModel.transform.SetLocalPos(modelPosition[i][0], modelPosition[i][1], 0);
                if (currentModel.color.a < 1f)
                {
                    currentModel.color = Color.white;
                }
            }

            //var nextInfo = manager.GetActivityNextInfo();
            //if(nextInfo != null)
            //{
            //    nextText.text = String.Format(GameDocument.Instance.StrLib[7937], nextInfo.Need - nextInfo.Num);
            //}
            nextText.text = String.Format(GameDocument.Instance.StrLib[7937], manager.LuckTimesRemaining);

            useItemToggle.ChoesAction?.Invoke(null, useItemToggle.IsOn);

            probabilityPool.UpdateList<List<int>, DrawProbabilityItem>(manager.activityPool.probabilitydesc);
        }

        /// <summary>
        /// 抽卡
        /// </summary>
        /// <param name="count"></param>
        private void DrawCard(AncientTempleManager.DrawCount count)
        {
            manager.isOnlyUseReplaceRes = useItemToggle.IsOn ? false : true;
            manager.RequestDrawCard(count);
        }

        private void OnDrawCard(List<Reward> rewards)
        {
            //foreach (var reward in rewards)
            //{
            //    Debug.Log("recieve pet :" + reward.Id);
            //}
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<BigDrawCardPanel>())
            {
                GameDocument.Instance.UIManager.ShowUI<BigDrawCardPanel>().PlayAnimation(rewards, DrawCardType.AncientTemple, false);
            }
        }

        private void OnToggleValueChanged(object args1,bool isOn)
        {
            if (isOn)
            {
                //使用抽卡道具
                consumeBarOne.SetCfgInfo(manager.activityPool.othercost1);
                consumeBarTen.SetCfgInfo(manager.activityPool.othercost10);
            }
            else
            {
                //使用魔晶
                consumeBarOne.SetCfgInfo(manager.activityPool.cost1);
                consumeBarTen.SetCfgInfo(manager.activityPool.cost10);
            }
        }

    }
}
