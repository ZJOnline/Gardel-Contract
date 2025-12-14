using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ETModel;
using ETHotfix;
using Google.Protobuf.Collections;
using System;

namespace ETHotfix.Proto
{
    public partial class FriendInfo
    {
        public bool isReadMessage = false;
    }
    public partial class FriendBaseInfo
    {
        public bool SendAddFriend = false;
    }
}
namespace ETHotfix.GameManager
{

    public class FriendManager : GameDocManagerBase
    {
        private List<FriendInfo> friends;
        private List<FriendBaseInfo> friendsapply;
        private List<FriendBaseInfo> friendRecommend;
        public List<FriendInfo> Friends { get => friends; }
        public List<FriendBaseInfo> Friendsapply { get => friendsapply; }

        public List<FriendBaseInfo> FriendRecommend { get => friendRecommend; }
        public int PointNum { get => pointNum; }
        private int pointNum;
        public delegate void OnFriendUpdateHandle(bool delete = false);
        public event OnFriendUpdateHandle OnFriendUpdate;


        public delegate void OnFriendApplyUpdateHandle();
        public event OnFriendApplyUpdateHandle OnFriendApplyUpdate;

        public delegate void OnFriendRecommendUpdateHandle();
        public event OnFriendRecommendUpdateHandle OnFriendRecommendUpdate;

        public delegate void OnUpdateFriendStateUpdateHandle();
        public event OnUpdateFriendStateUpdateHandle OnFriendStateUpdate;

        public Action OnFriendPointUpdate;

        public DateTime OneKeyAddTime = DateTime.MaxValue;

        public DateTime ChangeBatchTime = DateTime.MaxValue;
        protected override void OnInit()
        {
            friends = new List<FriendInfo>();
            friendsapply = new List<FriendBaseInfo>();
            friendRecommend = new List<FriendBaseInfo>();
        }
        public override void Reset()
        {
            Friends.Clear();
            Friendsapply.Clear();
            friendRecommend.Clear();
            pointNum = 0;
            OneKeyAddTime = DateTime.MaxValue;
            ChangeBatchTime = DateTime.MaxValue;
        }

        public FriendInfo FindFriendByIdx(string idx)
        {
            var friend = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == idx);
            return friend;
        }

        public FriendInfo FindFriendByUserId(string userId)
        {
            var friend = friends.FirstOrDefault(s => s.BaseInfo.UserId == userId);
            return friend;
        }
        public FriendInfo FindFriendByRoleId(string roleid)
        {
            var friend = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == roleid);
            return friend;
        }

        public async ETTask GetFriendInfo()
        {
            var response = await MessageSendHelper.CsClaimfriendinfo(new CS_ClaimFriendInfo());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                friends = response.Owned.ToList();
                friendsapply = response.Apply.ToList();
                //pointNum = response.TodayGainItem;
                OnFriendUpdate?.Invoke();
            }

        }


        public async ETTask GetFriendPointDailyCount()
        {
            var response = await MessageSendHelper.CsFriendpointdailycount(new CS_FriendPointDailyCount());
            pointNum = response.DailyGainCount;
            OnFriendUpdate?.Invoke();

        }



        public async void ClaimAndSendPoint()
        {
            var response = await MessageSendHelper.CsClaimallpointandsend(new CS_ClaimAllPointAndSend());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess ||
                response.RetCode.RetCode_ == RetCodeEnum.RceFriendFriendItemGainLimit)
            {
                foreach (var item in response.Send)
                {
                    var friend = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == item);
                    if (friend != null)
                    {
                        friend.SendPoint = false;
                    }
                }
                foreach (var claimItem in response.Claim)
                {
                    var friend = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == claimItem);
                    if (friend != null)
                    {
                        friend.RecvPoint = false;
                    }
                }
                pointNum = response.TodayGainItem;
                OnFriendUpdate?.Invoke();
                if (response.RetCode.RetCode_ == RetCodeEnum.RceFriendFriendItemGainLimit)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[74]);
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public void RaiseOnFriendUpdate()
        {
            OnFriendUpdate?.Invoke();
        }

        public async void FindFriendByStr(string str)
        {
            var response = await MessageSendHelper.CsFindfriend(new CS_FindFriend() { FindStr = str });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                friendRecommend = response.FindResult.ToList();
                OnFriendRecommendUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public async void GetRecommendFriend(bool isGet = false, Action action = null)
        {
            if (isGet == false && friendRecommend.Count <= 0 || isGet)
            {
                var response = await MessageSendHelper.CsFriendrecommend(new CS_FriendRecommend());
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    friendRecommend = response.Recommand.ToList();
                    OnFriendRecommendUpdate?.Invoke();
                    action?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }

        public async void ApplyAddFriend(List<string> idList, Action action)
        {
            var idxList = new RepeatedField<string>();
            idxList.Add(idList);
            var response = await MessageSendHelper.CsApplyaddfriend(new CS_ApplyAddFriend() { TargetPlayerIdx = idxList });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[814]);
                foreach (var item in idList)
                {
                    var recommendInfo = friendRecommend.FirstOrDefault(s => s.PlayerIdx == item);
                    if (recommendInfo != null)
                    {
                        recommendInfo.SendAddFriend = true;
                    }
                }
                OnFriendRecommendUpdate?.Invoke();
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                action?.Invoke();
                OnFriendRecommendUpdate?.Invoke();
            }

        }

        public void OneKeyRecommendList(Action action = null)
        {
            var recommendList = friendRecommend.Select(s => s.PlayerIdx).ToList();
            if (recommendList != null)
            {
                ApplyAddFriend(recommendList, () =>
                 {
                     foreach (var item in friendRecommend)
                     {
                         item.SendAddFriend = true;
                     }
                     action?.Invoke();
                 });
            }
        }

        public void OneKeyRespondAddFriend(bool agree)
        {
            var idxList = friendsapply.Select(s => s.PlayerIdx).ToList();
            RespondAddFriend(agree, idxList);
        }

        public async void RespondAddFriend(bool agree, List<string> idxs)
        {
            var idxList = new RepeatedField<string>();
            idxList.Add(idxs);
            var response = await MessageSendHelper.CsRespondaddfriend(new CS_RespondAddFriend() { Agree = agree, RespondPlayerIdx = idxList });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess ||
                response.RetCode.RetCode_ == RetCodeEnum.RceFriendTargetFriendUpperLimit ||
                response.RetCode.RetCode_ == RetCodeEnum.RceFriendFriendUpperLimit)
            {
                if (agree)
                {
                    friends.AddRange(response.AddFriend.ToList());
                    OnFriendUpdate?.Invoke();
                    foreach (var item in response.AddFriend)
                    {
                        var temp = friendsapply.FirstOrDefault(s => s.PlayerIdx == item.BaseInfo.PlayerIdx);
                        if (temp != null)
                        {
                            friendsapply.Remove(temp);
                        }
                    }
                }
                else
                {
                    foreach (var item in idxList)
                    {
                        var temp = friendsapply.FirstOrDefault(s => s.PlayerIdx == item);
                        if (temp != null)
                        {
                            friendsapply.Remove(temp);
                        }
                    }
                }
             
                OnFriendApplyUpdate?.Invoke();

                if (response.RetCode.RetCode_ == RetCodeEnum.RceFriendTargetFriendUpperLimit ||
                    response.RetCode.RetCode_ == RetCodeEnum.RceFriendFriendUpperLimit)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_);
                }
            }
        }

        public async void FriendShipPoint(string idx, Action actin)
        {
            var response = await MessageSendHelper.CsClaimandsendfriendshippoint(new CS_ClaimAndSendFriendShipPoint() { TargetIdx = idx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess ||
                response.RetCode.RetCode_ == RetCodeEnum.RceFriendFriendItemGainLimit)
            {
                var friend = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == idx);
                if (friend != null)
                {
                    friend.RecvPoint = response.Claim;
                    friend.SendPoint = response.Send;

                }
                pointNum = response.TodayGainItem;
                OnFriendUpdate?.Invoke();

                if (response.RetCode.RetCode_ == RetCodeEnum.RceFriendFriendItemGainLimit)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    actin?.Invoke();
                }
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public async void DeleteFriend(string idx, Action action)
        {
            var response = await MessageSendHelper.CsDeletefriend(new CS_DeleteFriend() { DeletePlayerIdx = idx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var removeF = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == idx);
                if (removeF != null)
                {
                    friends.Remove(removeF);
                    OnFriendUpdate?.Invoke(true);
                }
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        [MessageHandler(MessageId.SC_AddFriend)]
        private void addFriend(SC_AddFriend response)
        {
            if (response != null)
            {
                friends.Add(response.Friend);
                OnFriendUpdate?.Invoke();
            }
        }

        [MessageHandler(MessageId.SC_RemoveFriend)]
        private void removeFriend(SC_RemoveFriend response)
        {
            if (response != null)
            {
                var removeF = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == response.RemovePlayerIdx);
                if (removeF != null)
                {
                    friends.Remove(removeF);
                    OnFriendUpdate?.Invoke();
                }
            }
        }

        [MessageHandler(MessageId.SC_AddFriendApply)]
        private void addFriendApply(SC_AddFriendApply response)
        {
            if (response != null)
            {
                friendsapply.Add(response.AddFriednApply);
                OnFriendApplyUpdate?.Invoke();
            }
        }

        [MessageHandler(MessageId.SC_RecvPoint)]
        private void recvPoint(SC_RecvPoint response)
        {
            if (response != null)
            {
                var findFriend = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == response.SenderPlayerIdx);
                if (findFriend != null)
                {
                    findFriend.RecvPoint = true;
                }
                OnFriendUpdate?.Invoke();
            }
        }

        [MessageHandler(MessageId.SC_UpdateFriendState)]
        private void scUpdateFriendState(SC_UpdateFriendState response)
        {
            if (response != null)
            {
                var findFriend = friends.FirstOrDefault(s => s.BaseInfo.PlayerIdx == response.PlayerIdx);
                if (findFriend != null)
                {
                    findFriend.BaseInfo.OnlineStatus = (response.NewState == FriednStateEnum.FstOnLine);
                }
                OnFriendStateUpdate?.Invoke();
            }
        }

        public void RestPoint()
        {
            pointNum = 0;
            if (friends != null && friends.Count > 0)
            {
                foreach (var item in friends)
                {
                    item.SendPoint = true;
                }
                OnFriendUpdate?.Invoke();
            }

        }

    }
}

