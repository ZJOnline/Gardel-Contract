using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Timer = ETModel.Timer;

namespace ETHotfix
{
    [UIViewModel("LuckRichManView", EnumUIType.Window)]
    public partial class LuckRichManView : UIViewModelBase
    {
        LuckRichManManager manager;
        LuckRichManActivity activity;
        /// <summary>
        /// 列表数量
        /// </summary>
        const int GRID_COUNT = 22;
        /// <summary>
        /// 后退判断常数
        /// </summary>
        const int GRID_BACKWARD = GRID_COUNT - 6;
        const int GRID_FORWARD = -GRID_BACKWARD;
        
        List<LuckRichManView_IconItem> luckItems;
        // List<IStagePoint> points;
        List<RichManBuffData> buffs = new List<RichManBuffData>();
        int lastSelectPos = -1;
        int goCurrentPos, goEndPos;
        bool isGoForward;
        
        public bool IsDicePlaying { get; set; }
        
        GPCommon.Timer goAnimTimer;
        GPCommon.Timer timeRemainTimer;
        GPCommon.Timer diceAnimTimer;

        public static void ShowView()
        {
            if (GameDocument.Instance.LuckRichManManager.RichManInfo != null)
            {
                GameDocument.Instance.UIManager.ShowUI<LuckRichManView>();
                return;
            } 
            GameDocument.Instance.LuckRichManManager.CS_ClaimRichManInfo();
        }
        protected override void OnAwake()
        {
            activity = GameDocument.Instance.ActivityManager.LuckRichManActivity;
            manager = GameDocument.Instance.LuckRichManManager;

            luckItems = new List<LuckRichManView_IconItem>();

            CloseBtn.onClick.Add(Hide);
            RandomDiceBtn_ButtonEx.onClick.Add(OnClickRandomDice);
            SelectDiceBtn_ButtonEx.onClick.Add(OnClickSelectDice);
            SelectDiceMask_ButtonEx.onClick.Add(OnClickSelectDiceMask);
            MoreBtn_ButtonEx.onClick.Add(OnClickRankMore);

            List<RichManPoint> topList = new List<RichManPoint>();
            List<RichManPoint> bottonList = new List<RichManPoint>();
            List<RichManPoint> leftList = new List<RichManPoint>();
            List<RichManPoint> rightList = new List<RichManPoint>();

            for (int i = 0; i < manager.RichManInfo.RichManPoints.Count; i++)
            {
                if (i >= 0 && i <= 7)
                {
                    topList.Add(manager.RichManInfo.RichManPoints[i]);
                }
                else if (i >= 8 && i <= 10)
                {
                    rightList.Add(manager.RichManInfo.RichManPoints[i]);
                }
                else if (i >= 11 && i <= 18)
                {
                    bottonList.Add(manager.RichManInfo.RichManPoints[i]);
                }
                else if (i >= 19 && i <= 21)
                {
                    leftList.Add(manager.RichManInfo.RichManPoints[i]);
                }
            }

            ListTop_UIControlPool.UpdateList<RichManPoint, LuckRichManView_IconItem>(topList, (it) => luckItems.Add(it));
            ListRight_UIControlPool.UpdateList<RichManPoint, LuckRichManView_IconItem>(rightList,(it) => luckItems.Add(it));
            ListBottom_UIControlPool.UpdateList<RichManPoint, LuckRichManView_IconItem>(bottonList,(it) => luckItems.Add(it));
            ListLeft_UIControlPool.UpdateList<RichManPoint, LuckRichManView_IconItem>(leftList,(it) => luckItems.Add(it));

            // MergeAllInOne(ListTop_UIControlPool, topList.Count);
            // MergeAllInOne(ListRight_UIControlPool, rightList.Count);
            // MergeAllInOne(ListBottom_UIControlPool, bottonList.Count);
            // MergeAllInOne(ListLeft_UIControlPool, leftList.Count);
            
            var dices = new List<int>() { 1, 2, 3, 4, 5, 6 };
            GridDice_UIControlPool.UpdateList<int, LuckRichManView_DiceItem>(dices);
        }

        private async void OnClickRankMore()
        {
            var rankIns = await GameDocument.Instance.HonorWallManager.GetRankInstanceByRankDataTypeAsync(EnumRankingType.ErtRichMan);
            if (rankIns != null)
            {
                rankIns.ActivityId = activity.ID;
                rankIns.SetRangeRewardList(activity.ClientActivityData.RankingReward);
                UniversalRankView.Invoke(EnumRankingType.ErtRichMan);
            }
        }

        private void OnClickSelectDiceMask()
        {
            SetSelectDicePanel(false);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ActivityManager.LookActivity(activity);
            
            manager.OnRichManRollDice += OnRichManRollDice;
            manager.OnUpdateRichManInfo += OnUpdateRichManInfo;
            GameDocument.Instance.BagManager.OnBagUpdate += OnBagUpdate;

            RandomDiceBtn_ButtonEx.gameObject.SetActiveEx(true);
            DiceAniamtion.gameObject.SetActiveEx(false);
            AnimMask.gameObject.SetActiveEx(false);
            IsDicePlaying = false;
            
            InitPointBox();
            SetBuffList();

            RefreshView();
            SetSelectDicePanel(false);
            RefreshRankView();

            SetSelect(manager.RichManInfo.CurPoint);
            
            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
            timeRemainTimer = GPCommon.Timer.EndlessRepeat(1, RefreshActivityCdTime);            
        }

        /// <summary>
        /// 界面打开直接刷新数据
        /// </summary>
        public void RefreshAllView()
        {
            if (IsDicePlaying)
            {
                GoAnimFinish();
            }
            OnHide();
            OnShow();
            
        }
        protected override void OnHide()
        {
            manager.OnRichManRollDice -= OnRichManRollDice;
            manager.OnUpdateRichManInfo -= OnUpdateRichManInfo;
            GameDocument.Instance.BagManager.OnBagUpdate -= OnBagUpdate;
            
            timeRemainTimer?.TryKill();
            timeRemainTimer = null;   
            goAnimTimer?.TryKill();
            goAnimTimer = null;
            diceAnimTimer?.TryKill();
            diceAnimTimer = null;

            IsDicePlaying = false;
            AnimMask.gameObject.SetActiveEx(false);
        }
        private bool IsExistsBuff(int curPoint)
        {
            var pointInfo = manager.GetPointInfo(curPoint);
            foreach (var item in buffs)
            {
                if (pointInfo.PointType == RichManPointType.RmptRechargeRebate &&
                    item.BuffType == RichManBuffType.DiscountCharge)
                {
                    return true;
                }
                else if (pointInfo.PointType == RichManPointType.RmptDoubleReward &&
                    item.BuffType == RichManBuffType.DoubleReward)
                {
                    return true;
                }
                else if (pointInfo.PointType == RichManPointType.RmptStore &&
                    item.BuffType == RichManBuffType.DiscountStore)
                {
                    return true;
                }
            }
            return false;
        }
        private void RefreshView()
        {
            var rdItem = GameDocument.Instance.GameConfig.richmanrandomdicecost;
            var selItem = GameDocument.Instance.GameConfig.richmanoptionaldicecost;
            var rdItemId = rdItem[1];
            var selItemId = selItem[1];
            var bagRdNum = GameDocument.Instance.BagManager.GetItemNumber(rdItemId);
            var bagSelNum = GameDocument.Instance.BagManager.GetItemNumber(selItemId);


            RandomTimes.text = bagRdNum.ToString();
            SelectTimes.text = bagSelNum.ToString();
            RefreshActivityCdTime();
            RefreshProgressView();
            //RefreshBuffView();
        }

        private void RefreshActivityCdTime()
        {
            ActivityTimeText.text = manager.GetActivity().GetEndTimeStr();
        }
        private void RefreshBuffView()
        {
            BuffList_UIControlPool.UpdateList<RichManBuffData, LuckRichManView_BuffItem>(buffs);
        }
        private void SetBuffList()
        {
            buffs.Clear();
            if (manager.RichManInfo.DischargeRebate > 0)
            {
                buffs.Add(new RichManBuffData(RichManBuffType.DiscountCharge, manager.RichManInfo.DischargeRebate));
            }
            if (manager.RichManInfo.DoubleReward)
            {
                buffs.Add(new RichManBuffData(RichManBuffType.DoubleReward));
            }
            var pointInfo = manager.GetCurPointInfo();
            if (pointInfo.PointType == RichManPointType.RmptStore)
            {
                buffs.Add(new RichManBuffData(RichManBuffType.DiscountStore));
            }
            RefreshBuffView();
        }
        private void InitPointBox()
        {
            // points.Clear();
            //var list = manager.GetActivity().StageRewards.OrderBy(s => s.NeedDrawTimes);
            //foreach (var it in list)
            //{
            //    var point = new RuneStateRewardsPoint(it);
            //    points.Add(point);
            //}
            //0,1,2
            this.StageRewardPanel.Init(activity);
            //PointAndProgressPanel.InitAwards<IStagePoint, StageNodeControl>(manager.RichManInfo.Cycle, points, (s) => s.Init(activity, OnShowAward));
        }
        private void RefreshProgressView()
        {
            //PointAndProgressPanel.UpdateView<IStagePoint, StageNodeControl>(manager.RichManInfo.Cycle, points);
            this.StageRewardPanel.UpdateView();
        }
        private async void RefreshRankView()
        {
            List<RankActivity.RankPlayerData> rankList = await manager.GetRankDataList();
            RankScrollList_LoopListView.UpdateList<RankActivity.RankPlayerData, LuckRichManView_RankItem>(this, rankList);
        }
        private void OnShowAward(IStagePoint obj)
        {
            CommGetView.Invoke(obj.Rewards.ToList()).HideAction = () =>
            {
                RefreshProgressView();
            };
        }

        private void SetSelect(int pos)
        {
            if (!(pos < luckItems.Count) || pos < 0 || lastSelectPos == pos)
            {
                return;
            }
            for (int i = 0; i < luckItems.Count; i++)
            {
                var item = luckItems[i];
                item.SetSelect(i == pos);
            }
            lastSelectPos = pos;
        }
        private void PointShowStore()
        {
            GameDocument.Instance.UIManager.ShowUI<LuckRichManDiscountStore>().SetData(manager.RichManInfo.CurPoint);
        }
        private void PointShowRechargeRebate()
        {
            if (IsExistsBuff(manager.RichManInfo.CurPoint))
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[8709], SystemMessageBox.MessageBoxStyleFlag.BTN_OK);
            }
            else
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], 
                    string.Format(GameDocument.Instance.StrLib[8708],manager.RichManInfo.DischargeRebate), 
                    SystemMessageBox.MessageBoxStyleFlag.BTN_OK| SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL,(style)=>{
                        if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            //充值
                            GameDocument.Instance.UIManager.ShowUI<RechargeNewView>().SetData(RechargeSelectType.Recharge);
                        }
                    }, GameDocument.Instance.StrLib[8], GameDocument.Instance.StrLib[8727]);
            }
        }
        private void PointShowDoubleReward()
        {
            if (IsExistsBuff(manager.RichManInfo.CurPoint))
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[8710], SystemMessageBox.MessageBoxStyleFlag.BTN_OK);
            }
            else
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[8712], SystemMessageBox.MessageBoxStyleFlag.BTN_OK);
                //播放活动动画
            }
        }
        private void GoAnimFinish()
        {
            manager.RemoveDelayShowState();
            IsDicePlaying = false;
            AnimMask.gameObject.SetActiveEx(false);
            
            var pointInfo = manager.GetCurPointInfo();
            switch (pointInfo.PointType)
            {
                case RichManPointType.RmptStore:
                    PointShowStore();
                    break;
                case RichManPointType.RmptRechargeRebate:
                    PointShowRechargeRebate();
                    break;
                case RichManPointType.RmptDoubleReward:
                    PointShowDoubleReward();
                    break;
                case RichManPointType.RmptFreeReward:
                case RichManPointType.RmptBigReward:
                    manager.ShowLastReward();
                    break;
            }
            SetBuffList();
        }
        #region 前进动画
        /// <summary>
        /// 是否前进
        /// </summary>
        /// <returns>ture:前进.false:后退</returns>
        private bool isForwardOrBackward(int startPos, int endPos)
        {
            var pos = endPos - startPos;
            if (pos > 0 && pos <= 6 || pos <= GRID_FORWARD)
            {
                return true;
            }
            return false;
        }
        private void GoAnim(int startPos,int endPos, int backEndPos = -1, int backPoint = 0)
        {
            isGoForward = isForwardOrBackward(startPos, endPos);
            goCurrentPos = startPos;
            goEndPos = endPos;
            goAnimTimer?.TryKill();
            goAnimTimer = GPCommon.Timer.EndlessRepeat(0.3f, () =>
            {
                if (isGoForward)
                {
                    goCurrentPos++;
                    if (goCurrentPos >= GRID_COUNT)
                    {
                        goCurrentPos = 0;
                    }
                }
                else
                {
                    goCurrentPos--;
                    if (goCurrentPos < 0)
                    {
                        goCurrentPos = GRID_COUNT - 1;
                    }
                }
                SetSelect(goCurrentPos);

                if (goCurrentPos == goEndPos)
                {
                    goAnimTimer?.TryKill();
                    goAnimTimer = null;
                    manager.RichManInfo.CurPoint = endPos;
                    if (backEndPos > -1)
                    {
                        TipsView.ShowTipsView(8724, Mathf.Abs(backPoint));
                        GoAnim(goCurrentPos,backEndPos);
                    }
                    else
                    {
                        GoAnimFinish();
                    }
                }
            });
        }

        #endregion

        private void StartSelectDice()
        {
            if (IsDicePlaying)
            {
                TipsView.ShowTipsView(8730);
                return;
            }            
            var item = GameDocument.Instance.GameConfig.richmanoptionaldicecost;
            var itemId = item[1];
            var itemNum = item[2];
            var bagItemNum = GameDocument.Instance.BagManager.GetItemNumber(itemId);
            if (bagItemNum > 0 && bagItemNum >= itemNum)
            {
                SetSelectDicePanel(true);
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1719]);
            }
        }
        private void StartRandomDice()
        {
            if (IsDicePlaying)
            {
                TipsView.ShowTipsView(8730);
                return;
            }            
            var item = GameDocument.Instance.GameConfig.richmanrandomdicecost;
            var itemId = item[1];
            var itemNum = item[2];
            var bagItemNum = GameDocument.Instance.BagManager.GetItemNumber(itemId);
            if (bagItemNum > 0 && bagItemNum >= itemNum)
            {
                manager.CS_RichManRollDice(1);
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1719]);
            }
        }
        private void OnClickSelectDice()
        {
            if (activity.IsStillUnpurchasedStore())
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333],
                    GameDocument.Instance.StrLib[8707],
                    SystemMessageBox.MessageBoxStyleFlag.BTN_OK | SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            GameDocument.Instance.UIManager.ShowUI<LuckRichManDiscountStore>().SetData(manager.RichManInfo.CurPoint);
                        }
                        else
                        {
                            StartSelectDice();
                        }
                    }, GameDocument.Instance.StrLib[2100], GameDocument.Instance.StrLib[8728]);
                return;
            }
            StartSelectDice();
        }

        private void OnClickRandomDice()
        {
            if (activity.IsStillUnpurchasedStore())
            {
                SystemMessageBox.Invoke(GameDocument.Instance.StrLib[333],
                    GameDocument.Instance.StrLib[8707],
                    SystemMessageBox.MessageBoxStyleFlag.BTN_OK | SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                    {
                        if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            GameDocument.Instance.UIManager.ShowUI<LuckRichManDiscountStore>().SetData(manager.RichManInfo.CurPoint);
                        }else if (style == SystemMessageBox.MessageBoxStyleFlag.BTN_CANCEL)
                        {
                            StartRandomDice();
                        }
                    }, GameDocument.Instance.StrLib[2100], GameDocument.Instance.StrLib[8728]);
                return;
            }
            StartRandomDice();
        }
        
        private void DicePlayAndGo(SC_RichManRollDice msg)
        {
            var point = msg.RollPoint[0];
            
            DiceAniamtion.gameObject.SetActiveEx(true);
            RandomDiceBtn_ButtonEx.gameObject.SetActiveEx(false);
            AnimMask.gameObject.SetActiveEx(true);
            IsDicePlaying = true;
            
            DiceAniamtion.AnimationState.SetAnimation(0, "Dice_" + point, false);

            goCurrentPos = manager.RichManInfo.CurPoint;
            diceAnimTimer?.TryKill();
            diceAnimTimer = null;
            diceAnimTimer = GPCommon.Timer.DelayAction(1.33f, () =>
            {
                RandomDiceBtn_ButtonEx.gameObject.SetActiveEx(true);
                DiceAniamtion.gameObject.SetActiveEx(false);
                StartRollDice(msg);
            });
        }
        private void StartRollDice(SC_RichManRollDice msg)
        {
            var pos = msg.ReachPoint[0];
            var point = msg.RollPoint[0];
            if (msg.ReachPoint.Count > 1)
            {
                //回退
                var backAfterPos = msg.ReachPoint[msg.ReachPoint.Count - 1];
                var afterPoint = 0; 
                for (int i = 1; i < msg.RollPoint.Count; i++)
                {
                    afterPoint += msg.RollPoint[i];
                }
                GoAnim(goCurrentPos,pos, backAfterPos, afterPoint);
            }
            else
            {
                GoAnim(goCurrentPos,pos);
            }
            
            RandomDiceBtn_Image.SetSprite(UISpriteLoader.LuckRichManView._dafuwong_touzi_1.Replace("_1", "_" + point));            
        }
        #region 消息返回
        private void OnRichManRollDice(SC_RichManRollDice msg)
        {
            DicePlayAndGo(msg);
        }
        private void OnBagUpdate()
        {
            RefreshView();
        }
        private void OnUpdateRichManInfo(SC_UpdateRichManInfo msg)
        {
            RefreshProgressView();
            if (!manager.IsCurrentDelayShow())
            {
                SetBuffList();
            }
            // RefreshBuffView();
        }

        #endregion
        internal void SetSelectDicePanel(bool isAct)
        {
            SelectDice.SetActiveEx(isAct);
        }
    }
}