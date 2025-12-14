using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static CommonTools;

namespace ETHotfix.GameManager
{
    public class Broadcast
    {
        public BroadcastFlagType FlagType;

        public int Loops;

        public string Content;

        public EnumMarqueePriority enumMarqueePriority;

        public BroadcastType broadcastType;

        public float Duration;

        public Broadcast(int loops, string content, BroadcastFlagType flagType = BroadcastFlagType.None)
        {
            Loops = loops;
            Content = content;
            FlagType = flagType;

        }

        public Broadcast(int loops, string content, float duration, List<EnumMarqueeScene> enumMarqueeScenes, EnumMarqueePriority enumMarquee, BroadcastFlagType flagType = BroadcastFlagType.None)
        {
            Loops = loops;
            Content = content;
            FlagType = flagType;
            enumMarqueePriority = enumMarquee;
            Duration = duration;
            foreach (var item in enumMarqueeScenes)
            {
                broadcastType |= (BroadcastType)(1 << (int)item);
            }
        }
    }
    public class BroadcastManager : GameDocManagerBase
    {
        public List<Broadcast> broadcasts;
        protected override void OnInit()
        {
            broadcasts = new List<Broadcast>();
            GameDocument.Instance.UIManager.OnPageShow += UIManager_OnPageShow;
        }

        private void UIManager_OnPageShow(UIViewModelBase obj)
        {
            if (broadcasts.Count > 0)
            {
                var view = GameDoc.UIManager.GetUIViewModel<BroadcastView>();
                if ((view != null && view.UIState == UIObject.EnumViewState.Shown))
                {
                    if ((view.CurBroadcast.broadcastType & obj.broadcastType) == 0)
                    {
                        view.OnComplete();
                    }
                }
                else
                {
                    //RemoveBroadcast(null);
                }
            }
        }


        public override void Reset()
        {
            broadcasts.Clear();
        }

        [MessageHandler(MessageId.SC_Marquee)]
        void scMarquee(SC_Marquee response)
        {
            if (null != response)
            {
                //AddBroadCastTip(new Broadcast(response.CycleCount, response.Info));

                AddBroadCastTip(new Broadcast(response.CycleCount, response.Info, response.Duration, response.Scenes.ToList(), response.Priority));
            }
        }
        [MessageHandler(MessageId.SC_SpecialMarquee)]
        void scSpecialMarquee(SC_SpecialMarquee response)
        {
            if (null != response)
            {
                string str = string.Format(response.Info, response.Params.ToArray());
                for (int i = 0; i < response.Rewards.count; i++)
                {
                    var rewardView = new RewardView(response.Rewards[i]);
                    str = str.Replace($"%{i}%", rewardView.Name);
                }

                var broadcastTemp = new Broadcast(response.CycleCount, str, response.Duration, response.Scenes.ToList(), response.Priority);
                GameDocument.Instance.BroadcastManager.AddBroadCastTip(broadcastTemp);
            }
        }
        public void RemoveBroadcast(Broadcast broadcast)
        {
            if (broadcasts.Contains(broadcast))
            {
                broadcasts.Remove(broadcast);
            }
            if (broadcasts.Count > 0)
            {
                GPCommon.Timer.DelayAction(1, DelayBroadCast);
            }
        }

        private void DelayBroadCast()
        {
            var CurPage = GameDoc.UIManager.GetCurrentPage();
            if (CurPage != null && broadcasts.Count > 0)
            {
                if ((broadcasts[0].broadcastType & CurPage.broadcastType) != 0)
                {
                    var view = GameDoc.UIManager.ShowUI<BroadcastView>();
                    view.SetBroadcast(broadcasts[0]);
                }
                else
                {
                    RemoveBroadcast(broadcasts[0]);
                }
            }
        }

        public void AddBroadCastTip(Broadcast tipObject)
        {
            var CurPage = GameDoc.UIManager.GetCurrentPage();
            if (CurPage != null && tipObject != null && (tipObject.broadcastType & CurPage.broadcastType) != 0)
            {

                broadcasts.Add(tipObject);
                broadcasts = broadcasts.OrderByDescending(s => s.enumMarqueePriority).ToList();

                if (broadcasts.Count > 0)
                {
                    var view = GameDoc.UIManager.GetUIViewModel<BroadcastView>();
                    if (view == null || view != null && view.UIState == UIObject.EnumViewState.Hidden)
                    {
                        var view2 = GameDoc.UIManager.ShowUI<BroadcastView>();
                        view2.SetBroadcast(broadcasts[0]);
                    }
                    else if (tipObject.enumMarqueePriority == EnumMarqueePriority.EmpFour && view != null && view.UIState == UIObject.EnumViewState.Shown)
                    {
                        view.OnComplete();
                    }
                }
            }
        }

        public void RemoveCastByFlag(BroadcastFlagType tipFlag)
        {
            foreach (var cast in broadcasts.ToList())
            {
                if (cast.FlagType == tipFlag) broadcasts.Remove(cast);
            }

            var view = GameDoc.UIManager.GetUIViewModel<BroadcastView>();
            if (view != null && view.UIState == UIObject.EnumViewState.Shown)
            {
                if (view.CurBroadcast.FlagType == tipFlag)
                {
                    view.OnComplete();
                }
            }
        }
    }

}

