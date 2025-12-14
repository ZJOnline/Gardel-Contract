using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;
using System.Collections.Generic;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("FarmView", EnumUIType.Page)]
    public partial class FarmView : UIViewModelBase
    {
        FarmManager manager => GameDocument.Instance.FarmManager;
        GPCommon.Timer timer;

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(async () =>
            {
                //使用场景切换逻辑,释放矿区资源
                manager.QuitFarmMine();
                await SceneSwitcher.BeginSwitchPagebackUIOnly(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None,
                async (setProgress) =>
                {
                    setProgress(1f);
                    await Awaiters.NextFrame;
                });
            });
            Btn_Enter_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<FarmBiddingView>();
            });
            MyMine_ButtonEx.onClick.Add(OnClick_MyMine);
            CurrencyBar.SetType(MoneyType.Item, null, manager.MineConfig.offerpriceconsume[1]);
            CurrencyBar1.SetType(MoneyType.Item, null, manager.MineConfig.offerpricitem[1]);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.BagManager.OnBagUpdate += ShowSpeedAddItems;
            manager.action_StateChange += OnStateChange;
            manager.action_UISteal += OnShowUISteal;
            manager.action_Auction += OnAuctionUpdate;
            manager.action_MyMine += UpdateMyMine;
            manager.action_MineHarvest += ShowAwardTime;
            UpdateUI();
        }

        private async void UpdateUI()
        {
            //先初始化地图
            MapNode_FarmMap.InitMapUI();

            ShowSpeedAddItems();

            if (manager.MyMineInfo.Idx != 0)
            {
                //切换到我的矿位置
                await MapNode_FarmMap.SetViewportTarget(manager.MyMineInfo.Idx, true);
            }

            OnStateChange();
        }

        //加速道具显示处理
        private void ShowSpeedAddItems()
        {
            var list = manager.SpeedAddList();
            for (int i = 0; i < CommItem.Count; i++)
            {
                if (i < list.Count)
                {
                    CommItem[i].SetData(list[i].Reward);
                    TextNum[i].text = "x" + list[i].Reward.Num;
                    CommItem[i].gameObject.SetActive(true);
                }
                else
                {
                    CommItem[i].gameObject.SetActive(false);
                }
            }
        }

        //我的矿图标处理
        private void ShowMyMineInfo()
        {
            var MineInfo = GameDocument.Instance.FarmManager.MineDic[manager.MyMineInfo.Idx];
            FarmMineAward config = GameDocument.Instance.ExcelLoader.GetExcelData<FarmMineAward>()["id"][MineInfo.BaseProduceId];
            MyMine_Image.SetSprite(CommonTools.Farm_QualityBorder(config.quality));
            Icon.SetSprite(CommonTools.Farm_MineIcon(config.quality, config.minetype));
            Text_Name_Text.text = CommonTools.Farm_MineName(config.quality, config.minetype, MineInfo.Idx);
            Text_Time_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[3490], GameDocument.Instance.FarmManager.MineConfig.harvesttimemax);
            TimeSpan ts_max = new TimeSpan(GameDocument.Instance.FarmManager.MineConfig.harvesttimemax, 0, 0);
            ShowMyMineInfo_Progress(ts_max.TotalSeconds);
            if (timer == null)
            {
                timer = Timer_EndlessRepeat(1, () =>
                {
                    ShowMyMineInfo_Progress(ts_max.TotalSeconds);
                });
            }
        }

        private void ShowMyMineInfo_Progress(double maxSeconds)
        {
            TimeSpan ts_currentUse = CommonTools.ServerTime - CommonTools.TimestampToDateTime(manager.MyMineInfo.LastHarvestTime);
            var progress = Convert.ToSingle(ts_currentUse.TotalSeconds / maxSeconds);
            Image_Progress_Image.fillAmount = Mathf.Clamp01(progress);
        }

        //奖励处理
        private void ShowAwardTime()
        {
            var list = manager.AwardTimeList();
            TimeSpan ts = new TimeSpan(Convert.ToInt32(manager.MyMineInfo.MyTotalTime / 3600000), 0, 0);   //返回的总的毫秒数
            AwardTip.text = string.Format(GameDocument.Instance.StrLib[8904], ts.Hours);
            var maxWidth = (Grid.gameObject.transform as RectTransform).rect.width;
            var max = new TimeSpan(list[list.Count - 1].Time, 0, 0).TotalSeconds;
            Grid.ReleaseAll();
            for (int i = 0; i < list.Count; i++)
            {
                var awardbtn = Grid.GetItem<FarmAwardBtn>();
                var awardts = new TimeSpan(list[i].Time, 0, 0).TotalSeconds;
                awardbtn.rectTransform.anchoredPosition = new Vector2(Convert.ToSingle(awardts / max * maxWidth), -45);
                awardbtn.SetData(list[i], manager.MyMineInfo.InsSward.Contains(list[i].Time), ts.TotalHours >= list[i].Time);
            }
            Progress_Image.fillAmount = Convert.ToSingle(ts.TotalSeconds / max);
        }

        private void OnShowUISteal(List<FarmUIStealInfo> list)
        {
            StealNode.ReleaseAll();
            for (int i = 0; i < list.Count; i++)
            {
                var item = StealNode.GetItem<FarmStealBtn>();
                item.SetData(list[i], GetAnchorPos(ref list[i].Pos, item.mRect));
            }
        }

        //竞拍信息更新  刷新一下时间显示
        private void OnAuctionUpdate()
        {
            MapNode_FarmMap.InitMapUI();
            if (manager.State == 1)
            {
                if (manager.Auction.Loop == 0)
                {
                    TipInfo.text = GameDocument.Instance.StrLib[8930];
                    ReadyTime_CountDownPlayerCtrl.gameObject.SetActive(true);
                    ReadyTime_CountDownPlayerCtrl.SetEndTime(manager.Auction.NextTime, (s) => System.TimeSpan.FromMilliseconds(s).ToAutoHourMinuteSecondString());
                    TextTimes.text = "";
                    Text_TimeSection.text = "";
                    Btn_Enter_ButtonEx.gameObject.SetActive(false);
                }
                else
                {
                    ReadyTime_CountDownPlayerCtrl.gameObject.SetActive(false);
                    TipInfo.text = GameDocument.Instance.StrLib[8926];
                    TextTimes.text = string.Format(GameDocument.Instance.StrLib[8903], manager.Auction.Loop);
                    Text_TimeSection.text = manager.AuctionTimeInterval();
                    Btn_Enter_ButtonEx.gameObject.SetActive(true);
                }
                BiddingTips.SetActive(true);
                Bottom.SetActive(false);
            }
        }

        private void UpdateMyMine()
        {
            if (Bottom.activeInHierarchy)
            {
                ShowMyMineInfo();
            }
        }

        private Vector2 GetAnchorPos(ref Vector3 _pos, RectTransform rect)
        {
            RectTransform nodeRect = StealNode.gameObject.transform as RectTransform;
            _pos = _pos + new Vector3(nodeRect.rect.width / 2, nodeRect.rect.height / 2, 0);
            float x;
            float y;
            if (_pos.x <= 0)
            {
                x = 0;
            }
            else if (_pos.x >= nodeRect.rect.width - rect.rect.width)
            {
                x = nodeRect.rect.width - rect.rect.width;
            }
            else
            {
                x = _pos.x;
            }
            if (_pos.y <= 0)
            {
                y = 0;
            }
            else if (_pos.y >= nodeRect.rect.height - rect.rect.height)
            {
                y = nodeRect.rect.height - rect.rect.height;
            }
            else
            {
                y = _pos.y;
            }
            return new Vector2(x, y);
        }

        private void OnStateChange()
        {
            OnAuctionUpdate();
            if (manager.State == 1)
            {
                if (manager.Auction.Loop != 0)
                {
                    //竞拍阶段默认打开界面
                    GameDocument.Instance.UIManager.ShowUI<FarmBiddingView>();
                }
            }
            else
            {
                if (GameDocument.Instance.UIManager.IsUIViewShowing<FarmBiddingView>())
                {
                    GameDocument.Instance.UIManager.GetUIViewModel<FarmBiddingView>().Hide();
                }
                if (manager.MyMineInfo.Idx != 0)
                {
                    ShowMyMineInfo();
                    ShowAwardTime();
                    Bottom.SetActive(true);
                }
                else
                {
                    Bottom.SetActive(false);
                }
                BiddingTips.SetActive(false);
            }
        }

        private async void OnClick_MyMine()
        {
            //FarmTipView.Invoke(FarmTipView.FramTipType.TEXTONLY, MyMine_ButtonEx.transform.position, "参考价格: 上周价格/平均价格");
            await MapNode_FarmMap.SetViewportTarget(manager.MyMineInfo.Idx, true);
            //手动刷一下自己的矿信息
            await manager.Send_CS_FarmMineRefOneInfo(manager.MyMineInfo.Idx);
            GameDocument.Instance.UIManager.ShowUI<FarmOwnView>();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.BagManager.OnBagUpdate -= ShowSpeedAddItems;
            manager.action_StateChange -= OnStateChange;
            manager.action_UISteal -= OnShowUISteal;
            manager.action_Auction -= OnAuctionUpdate;
            manager.action_MyMine -= UpdateMyMine;
            manager.action_MineHarvest -= ShowAwardTime;
            timer.TryKill();
        }
    }
}
