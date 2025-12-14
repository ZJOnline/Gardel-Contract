using ETHotfix.Proto;
using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using System.Linq;
using System;

namespace ETHotfix
{
    [UIViewModel("ResourceBattleMessagebox", EnumUIType.Window)]
    public partial class ResourceBattleMessagebox : UIViewModelBase
    {
        private ResourceCopyConfig resourceCopyConfig;
        private ResCopy resCopy;

        private int buyrescopylimit => GameDocument.Instance.PlayerManager.VipAddition.buyrescopylimit + GameDocument.Instance.PlayerManager.GetPrivilegeTimes(PrivilegedCardFunction.PceResCopyBuyTime);
        protected override void OnAwake()
        {
            NumberAddBtn_ButtonEx.onClick.Add(() =>
            {
                //if (GameDocument.Instance.PlayerManager.VipLevel == 0)
                //{
                //    TipsView.ShowTipsView(GameDocument.Instance.StrLib[3035]);
                //}
                //else
                //{
                var BuyTimes = 0;
                if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(resourceCopyConfig.id))
                {
                    BuyTimes += GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[resourceCopyConfig.id].BuyTimes;
                }
                //foreach (var item in GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic)
                //{
                //    BuyTimes += item.Value.BuyTimes;
                //}
                var allVip = GameDocument.Instance.PlayerManager.VipList;
                if (GameDocument.Instance.PlayerManager.VipAddition.id == allVip[GameDocument.Instance.PlayerManager.VipList.Count - 1].id &&
                    buyrescopylimit == BuyTimes)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[3036]);//购买次数已用完
                }
                else if (buyrescopylimit == BuyTimes)
                {
                    if (GameDocument.Instance.GameConfig.islockvip)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[3036], MessageBox.MessageBoxStyleFlag.BTN_OK);
                    }
                    else
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[3037]), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                         {
                             if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                             {
                                 TargetManager.GoToView(TargetView.Vip);
                             }
                         }, GameDocument.Instance.StrLib[171]);
                    }
                }
                else
                {
                    //花费{0}{1}购买1次挑战次数
                    var cost = new RewardView(resourceCopyConfig.buytimesconsume);
                    //MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[3038], cost.Num, cost.Name), MessageBox.MessageBoxStyleFlag.BTN_OK, cost, (style) =>
                    //  {
                    //      if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    //      {
                    //          GameDocument.Instance.ResourceBattleManager.BuyTimes(resourceCopyConfig.id);
                    //      }
                    //  });
                    var Remaining = buyrescopylimit - GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[resourceCopyConfig.id].BuyTimes;
                    BuyMessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[3038], cost.Num, cost.Name),
                        string.Format(GameDocument.Instance.StrLib[1861], Remaining.ColorByCon(Remaining > 0)),
                        Remaining, MessageBox.MessageBoxStyleFlag.BTN_OK, resourceCopyConfig.buytimesconsume, (style, times) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            GameDocument.Instance.ResourceBattleManager.BuyTimes(resourceCopyConfig.id, times);
                        }
                    });
                }
                // }
            });

            Btn_Close.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ResourceBattleManager.OnResourceBattleUpdate += ResourceBattleManager_OnResourceBattleUpdate;
        }

        private void ResourceBattleManager_OnResourceBattleUpdate()
        {
            if (resourceCopyConfig != null)
            {
                SetData(resourceCopyConfig);
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ResourceBattleManager.OnResourceBattleUpdate -= ResourceBattleManager_OnResourceBattleUpdate;
        }


        public void SetData(ResourceCopyConfig config)
        {
            resourceCopyConfig = config;
            if (resourceCopyConfig != null)
            {
                Title_LocalizationText.text = GameDocument.Instance.StrLib[config.copyname];
                if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(config.id))
                {
                    resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[config.id];
                    var items = GameDocument.Instance.ResourceBattleManager.CustomResourceCopyDic[config.id];

                    var RemainingTimes = buyrescopylimit - GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[resourceCopyConfig.id].BuyTimes;
                    ScrollView_LoopListView.UpdateList<CustomResourceCopy, ResourceBattleBoxItem>(this, items, (item) =>
                    {
                        //item.SetCount(resCopy.BuyTimes + config.challengetimes - resCopy.ChallengeTimes);
                        item.SetCount(buyrescopylimit + config.challengetimes - resCopy.ChallengeTimes);
                        var cost = new RewardView(resourceCopyConfig.buytimesconsume);
                        item.ShowZuanshi(RemainingTimes > 0 && resCopy.ChallengeTimes >= (config.challengetimes + resCopy.BuyTimes), cost.Num, cost.Name);
                        item.Sweepingaction = SweepingOnclick;
                        item.Challengeaction = ChallengeOnclick;

                    });
                    Number_Text.text = $"{(resCopy.BuyTimes + config.challengetimes - resCopy.ChallengeTimes).ColorByCon(resCopy.BuyTimes + config.challengetimes - resCopy.ChallengeTimes > 0)}/{resCopy.BuyTimes + config.challengetimes}";
                    if (resCopy.Progress.count > 0)
                    {
                        var index = items.FindIndexEx(s => s.Copy.id == resCopy.Progress[resCopy.Progress.count - 1]);
                        ScrollView_LoopListView.MovePanelToItemIndex(index, 0);
                    }
                    else
                    {
                        ScrollView_LoopListView.MovePanelToItemIndex(0, 0);
                    }
                    VipLevel.text = GameDocument.Instance.PlayerManager.VipLevel.ToString();
                    VipTimes.text = $"{ColorStringUtil.ColorByCon(RemainingTimes, RemainingTimes > 0)}";
                }
            }

        }
        private async void SweepingOnclick(ResourceCopy resourceCopy)
        {
            //钻石消耗提醒处理
            ZuanshiNotic(async (times) =>
            {
                switch (times)
                {
                    case -1:

                        break;
                    case 0:
                        GameDocument.Instance.ResourceBattleManager.SweepCopy((ResourceCopyTypeEnum)resourceCopyConfig.id, resourceCopy.typepassindex);
                        break;
                    default:
                        var b = await GameDocument.Instance.ResourceBattleManager.BuyTimes(resourceCopyConfig.id, times);
                        if (b)
                        {
                            GameDocument.Instance.ResourceBattleManager.SweepCopy((ResourceCopyTypeEnum)resourceCopyConfig.id, resourceCopy.typepassindex);
                        }
                        break;
                }
            });
        }
        private async void ChallengeOnclick(ResourceCopy resourceCopy)
        {
            ZuanshiNotic(async (times) =>
            {
                switch (times)
                {
                    case -1:

                        break;
                    case 0:
                        GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(Proto.BattleSubTypeEnum.BsteResourceCopy, resourceCopy.fightmakeid, resourceCopyConfig.id.ToString(), resourceCopy.typepassindex.ToString());
                        break;
                    default:
                        var b = await GameDocument.Instance.ResourceBattleManager.BuyTimes(resourceCopyConfig.id, times);
                        if (b)
                        {
                            GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(Proto.BattleSubTypeEnum.BsteResourceCopy, resourceCopy.fightmakeid, resourceCopyConfig.id.ToString(), resourceCopy.typepassindex.ToString());
                        }
                        break;
                }
            });
        }

        private void ZuanshiNotic(Action<int> call)
        {
            if (resourceCopyConfig.challengetimes + resCopy.BuyTimes <= resCopy.ChallengeTimes)
            {
                var cost = new RewardView(resourceCopyConfig.buytimesconsume);
                var Remaining = buyrescopylimit - GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[resourceCopyConfig.id].BuyTimes;
                BuyMessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[3038], cost.Num, cost.Name),
                    string.Format(GameDocument.Instance.StrLib[1861], Remaining.ColorByCon(Remaining > 0)),
                    1, MessageBox.MessageBoxStyleFlag.BTN_OK, resourceCopyConfig.buytimesconsume, (style, times) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            call?.Invoke(times);
                        }
                        else
                        {
                            call?.Invoke(-1);
                        }
                    });
            }
            else
            {
                call?.Invoke(0);
            }
        }
    }
}

