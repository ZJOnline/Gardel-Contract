using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using GPCommon;
using System;
using Excel;

namespace ETHotfix
{
    [UIViewModel("StoneRiftView", EnumUIType.Page)]
    public partial class StoneRiftView : UIViewModelBase
    {

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        private GPCommon.Timer timer;

        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(OnClick_Quite);
            ButtonEvent_ButtonEx.onClick.Add(OnClick_Event);
            ButtonShop_ButtonEx.onClick.Add(OnClick_Shop);
            ButtonChengjiu_ButtonEx.onClick.Add(OnClick_Chengjiu);
            ButtonKejishu_ButtonEx.onClick.Add(OnClick_Kejishu);
            ButtonChaozai_ButtonEx.onClick.Add(OnClick_Chaozai);
            ButtonChaozai_ButtonEx.OnInValidClick.Add(OnClick_ChaozaiDis);
            ButtonOneKey_ButtonEx.onClick.Add(OnClick_OneKey);
            ButtonWorldMap_ButtonEx.onClick.Add(OnClick_WorldMap);
            ButtonMsg_ButtonEx.onClick.Add(OnClick_Msg);
        }

        protected override void OnShow()
        {
            manager.action_ReConnect += OnReConnect;
            manager.action_Event += UpdateEventBtn;
            manager.action_OverLoad += UpdateChaoZai;
            manager.action_RoleInfo += UpdateRoleInfo;
            manager.action_StoneVo += OnUpdateStoneInfo;
            manager.action_RefreshTimes += OnUpdateTimes;
            InitUI();
        }

        private void OnReConnect()
        {
            InitUI();
        }

        private void InitUI()
        {
            if (manager.CurSelfView)
            {
                CurrencyBar0.SetType(MoneyType.Item, null, 666001);
                CurrencyBar1.SetType(MoneyType.Item, null, 666002);
                CurrencyBar2.SetType(MoneyType.Item, null, 666003);
                StoneNodes.SetPosMode(manager.SRMainData.MapId, manager.SelfStoneDic.Values.ToList());
                PlayerInfo.ShowPlayerInfo(manager.SRMainData.BorderId, manager.SRMainData.Header, manager.SRMainData.PlayerName,
                    manager.SRMainData.Level, manager.SRMainData.Exp, manager.Cfg_StoneLv.upexp);
                ResInfoLayout_UIControlPool.gameObject.SetActive(false);
                //ResInfoLayout_UIControlPool.UpdateList<RewardView, SRV_ResInfo>(manager.GetResInfo());
                StoneInfoLayout_UIControlPool.UpdateList<StoneRiftObjInfo, SRV_OutputInfo>(manager.SelfStoneDic.Values.ToList());
                MessageInfo.Init();
                UpdateEventBtn();
                UpdateChaoZai();
                ShowPrefab(true);
            }
            else
            {
                TextStealNum.text = string.Format(GameDocument.Instance.StrLib[1001853]/*"今日偷取次数  <color=#ffe99e>{0}</color>/{1}"*/, manager.StoneConfig.canstealtime - manager.StealTime_Free, manager.StoneConfig.canstealtime);
                var wpdata = manager.WorldPlayerInfo;
                StoneNodes.SetPosMode(wpdata.MapId, wpdata.StoneInfoList);
                PlayerInfo.ShowPlayerInfo(wpdata.HeadBroderId, wpdata.Header, wpdata.PlayerName, wpdata.RiftLv, wpdata.Exp, wpdata.Cfg_StoneLv.upexp);
                MessageInfo.Init();
                UpdateEventBtn();
                ShowPrefab(false);
            }
        }

        private void ShowPrefab(bool self)
        {
            CurrencyBar0.gameObject.transform.parent.gameObject.SetActive(self);
            TextStealNum.gameObject.SetActive(!self);
            ResInfo_PanelMove.gameObject.SetActive(self);
            ButtonShop_ButtonEx.gameObject.SetActive(self);
            ButtonChengjiu_ButtonEx.gameObject.SetActive(false);// (self);
            ButtonKejishu_ButtonEx.gameObject.SetActive(self);
            ButtonChaozai_ButtonEx.gameObject.SetActive(self);
            ButtonOneKey_ButtonEx.gameObject.SetActive(self);
            ButtonWorldMap_ButtonEx.gameObject.SetActive(self);
            ButtonMsg_ButtonEx.gameObject.SetActive(!self);
        }

        /// <summary>
        /// 随机事件按钮显示处理
        /// </summary>
        private void UpdateEventBtn()
        {
            if (!manager.CurSelfView)
            {
                ButtonEvent_ButtonEx.gameObject.SetActive(false);
            }
            else
            {
                if (manager.SRMainData.EventVo == null || manager.SRMainData.EventVo.Event == StoneRiftEvent.SreNull)
                {
                    ButtonEvent_ButtonEx.gameObject.SetActive(false);
                }
                else
                {
                    ButtonEvent_ButtonEx.gameObject.SetActive(true);
                }
            }
        }

        /// <summary>
        /// 超载按钮的处理
        /// </summary>
        private void UpdateChaoZai()
        {
            if (!manager.CurSelfView) return;
            var state = manager.OLState;
            timer?.TryKill();
            switch (state)
            {
                case StoneRiftManager.OverLoadState.UNLOCK:
                    ButtonChaozai_ButtonEx.interactable = false;
                    TextChaozai_LocalizationText.text = GameDocument.Instance.StrLib[7770005];
                    break;
                case StoneRiftManager.OverLoadState.CANOVERLOAD:
                    ButtonChaozai_ButtonEx.interactable = true;
                    TextChaozai_LocalizationText.text = GameDocument.Instance.StrLib[7770005];
                    break;
                case StoneRiftManager.OverLoadState.OVERLOADING:
                    {
                        ButtonChaozai_ButtonEx.interactable = true;
                        TimeSpan ts = CommonTools.TimestampToDateTime(manager.SRMainData.Overload.EndTime) - CommonTools.ServerTime;
                        TextChaozai_LocalizationText.text = ts.ToStr(ShowTimeType.AutoHourMinuteSecond);
                        timer = GPCommon.Timer.EndlessRepeat(1, () =>
                        {
                            ts = CommonTools.TimestampToDateTime(manager.SRMainData.Overload.EndTime) - CommonTools.ServerTime;
                            TextChaozai_LocalizationText.text = ts.ToStr(ShowTimeType.AutoHourMinuteSecond);
                            if (ts.TotalSeconds < 0)
                            {
                                UpdateChaoZai();
                            }
                        });
                    }
                    break;
                case StoneRiftManager.OverLoadState.OVERLOADCD:
                    {
                        ButtonChaozai_ButtonEx.interactable = false;
                        TimeSpan ts = CommonTools.TimestampToDateTime(manager.SRMainData.Overload.NextCanUseTime) - CommonTools.ServerTime;
                        TextChaozai_LocalizationText.text = ts.ToStr(ShowTimeType.AutoHourMinuteSecond);
                        timer = GPCommon.Timer.EndlessRepeat(1, () =>
                        {
                            ts = CommonTools.TimestampToDateTime(manager.SRMainData.Overload.NextCanUseTime) - CommonTools.ServerTime;
                            TextChaozai_LocalizationText.text = ts.ToStr(ShowTimeType.AutoHourMinuteSecond);
                            if (ts.TotalSeconds < 0)
                            {
                                UpdateChaoZai();
                            }
                        });
                    }
                    break;
            }
        }

        private void UpdateRoleInfo()
        {
            if (!manager.CurSelfView) return;
            PlayerInfo.ShowPlayerInfo(manager.SRMainData.BorderId, manager.SRMainData.Header, manager.SRMainData.PlayerName,
                    manager.SRMainData.Level, manager.SRMainData.Exp, manager.Cfg_StoneLv.upexp);
        }

        private void OnUpdateStoneInfo(StoneRiftObjInfo vo)
        {
            //矿数据更新，这里信息界面也需要更新
            if (manager.CurSelfView)
            {
                ResInfoLayout_UIControlPool.UpdateList<RewardView, SRV_ResInfo>(manager.GetResInfo());
                StoneInfoLayout_UIControlPool.UpdateList<StoneRiftObjInfo, SRV_OutputInfo>(manager.SelfStoneDic.Values.ToList());
            }
        }

        private void OnUpdateTimes()
        {
            if (!manager.CurSelfView)
            {
                TextStealNum.text = string.Format(GameDocument.Instance.StrLib[1001853]/*"今日偷取次数  <color=#ffe99e>{0}</color>/{1}"*/, manager.StoneConfig.canstealtime - manager.StealTime_Free, manager.StoneConfig.canstealtime);
            }
        }

        protected override void OnHide()
        {
            manager.action_ReConnect -= OnReConnect;
            manager.action_Event -= UpdateEventBtn;
            manager.action_OverLoad -= UpdateChaoZai;
            manager.action_RoleInfo -= UpdateRoleInfo;
            manager.action_StoneVo -= OnUpdateStoneInfo;
            manager.action_RefreshTimes -= OnUpdateTimes;
            timer?.TryKill();
        }

        #region 按钮事件
        private void OnClick_Quite()
        {
            if (manager.CurSelfView)
            {
                manager.Quit();
                Hide();
            }
            else
            {
                manager.QuitWorldPlayerView();
            }
        }

        private async void OnClick_Event()
        {
            //需要判断是否这里开始触发
            if(manager.SRMainData.EventVo.Event == StoneRiftEvent.SreReward)
            {
                GameDocument.Instance.UIManager.ShowUI<StoneRiftEventView>();
            }
            else if(manager.SRMainData.EventVo.Event != StoneRiftEvent.SreNull)
            {
                var b = await manager.Send_CS_TriggerStoneRiftEvent();
                if (b)
                {
                    GameDocument.Instance.UIManager.ShowUI<StoneRiftEventView>();
                }
            }
        }

        private void OnClick_Shop()
        {
            ShopView.ShowShopByID(ShopTypeEnum.SteStoneRiftS, 2);
        }

        private async void OnClick_Chengjiu()
        {
            var b = await manager.Send_CS_ClaimStoneAchievement();
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<StoneRiftMissionView>();
            }
        }

        private void OnClick_Kejishu()
        {
            GameDocument.Instance.UIManager.ShowUI<StoneRiftSkillView>();
        }

        private void OnClick_Chaozai()
        {
            var state = manager.OLState;
            if (state == StoneRiftManager.OverLoadState.CANOVERLOAD)
            {
                Debug.Log("超载");
            }
        }

        private void OnClick_ChaozaiDis()
        {
            var state = manager.OLState;
            if (state == StoneRiftManager.OverLoadState.UNLOCK)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001854]/*"科技树“超载”科技解锁"*/);
            }
            else if (state == StoneRiftManager.OverLoadState.OVERLOADCD)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1001855]/*"超载功能冷却中"*/);
            }
        }

        private async void OnClick_OneKey()
        {
            var b = await manager.Send_CS_ClaimAllStone();
            if (b)
            {

            }
            //var list = await manager.Send_CS_QueryStoneRiftCanClaimReward(0);
            //if(list != null)
            //{
            //    if(list.Count == 0)
            //    {
            //        TipsView.ShowTipsView("当前无任何可收取资源");
            //    }
            //    else
            //    {
            //        GameDocument.Instance.UIManager.ShowUI<StoneRiftOneKeyView>().Init(list, OnSureOneKey);
            //    }
            //}
        }

        private async void OnSureOneKey()
        {
            var b = await manager.Send_CS_ClaimAllStone();
            if (b)
            {

            }
        }

        private void OnClick_WorldMap()
        {
            manager.EnterWorldMap();
        }

        private void OnClick_Msg()
        {
            //自己的矿区不能对自己留言
            if (!manager.CurSelfView)
            {
                GameDocument.Instance.UIManager.ShowUI<StoneRiftMessageView>();
            }
        }
        #endregion
    }
}
