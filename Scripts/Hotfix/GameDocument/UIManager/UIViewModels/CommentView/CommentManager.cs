using ETHotfix.Proto;
using ETModel;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ExcelModelBase;
using System;

namespace ETHotfix.GameManager
{
    public class CommentClientData
    {
        public int AvatarId;
        public int AvatarBorderId;
        public int AvatarRankIndex;
        public string Name;
        public string CommentStr;
        public bool isAwesome;
        public int AwesomeNum;
        public PlayerBaseInfo PlayerInfo;
        public long time;
        public long CommentId;

        public CommentClientData(CommentContent comment)
        {
            time = comment.CommentTime;
            CommentId = comment.CommentId;
            CommentStr = comment.Content;
            AwesomeNum = comment.LikeCount;
            isAwesome = comment.Liked;
            if (comment.PlayerInfo != null)
            {
                PlayerInfo = comment.PlayerInfo;
                AvatarId = comment.PlayerInfo.Avatar;
                AvatarBorderId = comment.PlayerInfo.AvatarBorder;
                AvatarRankIndex = comment.PlayerInfo.AvatarBorderRank;
                Name = comment.PlayerInfo.PlayerName;
            }

        }

        public CommentClientData() { }
    }

    public struct IntIntKey
    {
        public CommentTypeEnum key1;
        public int key2;

        public override bool Equals(object obj)
        {
            if (obj is IntIntKey other)
            {
                return other.key1 == key1 && other.key2 == key2;
            }

            return false;
        }
        public override int GetHashCode()
        {
            return key1.GetHashCode() ^ key2.GetHashCode();
        }
    }

    public class CommentManager : GameDocManagerBase
    {
        public Dictionary<IntIntKey, List<CommentClientData>> HotCommnets;
        public Dictionary<IntIntKey, int> CommnetsCount;
        public Dictionary<IntIntKey, List<CommentClientData>> TimeCommnets;

        public Dictionary<IntIntKey, string> SelfCommnetsCount;

        public Dictionary<IntIntKey, DateTime> reqCommnetsTime;
        public Dictionary<IntIntKey, DateTime> reqTimeCommnetsTime;

        public static int ReqInterval = 2;

        public delegate void OnCommentUpdateHandle(CommentTypeEnum typeEnum, bool addComment);
        public event OnCommentUpdateHandle OnCommentUpdate;

        public delegate void OnCommentCountHandle(int commentCount);
        public event OnCommentCountHandle OnCommentCountUpdate;


        protected override void OnInit()
        {

            reqCommnetsTime = new Dictionary<IntIntKey, DateTime>();
            reqTimeCommnetsTime = new Dictionary<IntIntKey, DateTime>();
            HotCommnets = new Dictionary<IntIntKey, List<CommentClientData>>();
            CommnetsCount = new Dictionary<IntIntKey, int>();
            TimeCommnets = new Dictionary<IntIntKey, List<CommentClientData>>();
            SelfCommnetsCount = new Dictionary<IntIntKey, string>();

        }
        //请求评论
        public async void ClaimHotComment(CommentTypeEnum commentType, int linkId, bool loadmore = false, Action action = null, SortTypeEnum sortType = SortTypeEnum.SteLikeCount)
        {
            var key = new IntIntKey() { key1 = commentType, key2 = linkId };

            if (sortType == SortTypeEnum.SteLikeCount)
            {
                if (loadmore == false)
                {
                    if (reqCommnetsTime.ContainsKey(key) && (DateTime.Now - reqCommnetsTime[key]).TotalMinutes > ReqInterval)
                    {
                        HotCommnets[key].Clear();
                    }
                }
                if (!HotCommnets.ContainsKey(key))
                {
                    HotCommnets[key] = new List<CommentClientData>();
                    CommnetsCount[key] = 0;
                }
                var startIndex = HotCommnets[key].Count == 0 ? 0 : HotCommnets[key].Count - 1;
                bool needSelf = !SelfCommnetsCount.ContainsKey(key);
                if (startIndex == 0 || loadmore == true && HotCommnets[key].Count != CommnetsCount[key])
                {
                    var response = await MessageSendHelper.CsCommentdata(new CS_CommentData() { CommentType = commentType, LinkId = linkId, SortType = sortType, StartIndex = startIndex, Length = 15, NeedSelfComment = needSelf });
                    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                    {
                        if (loadmore == false)
                        {
                            if (!reqCommnetsTime.ContainsKey(key) || reqCommnetsTime.ContainsKey(key) && (DateTime.Now - reqCommnetsTime[key]).TotalMinutes > ReqInterval)
                            {
                                reqCommnetsTime[key] = DateTime.Now;
                            }
                        }
                        if (!SelfCommnetsCount.ContainsKey(key) && response.SelfComment.Length > 0)
                        {
                            SelfCommnetsCount[key] = response.SelfComment;
                        }
                        if (HotCommnets.ContainsKey(key) && CommnetsCount.ContainsKey(key))
                        {
                            var commentList = HotCommnets[key];
                            for (int i = 0; i < response.ContentData.count; i++)
                            {
                                var commentInfo = commentList.FirstOrDefault(s => s.CommentId == response.ContentData[i].CommentId);
                                if (commentInfo == null)
                                {
                                    commentList.Add(new CommentClientData(response.ContentData[i]));
                                }
                            }
                            CommnetsCount[key] = response.CommentCount;
                        }
                        else
                        {
                            foreach (var item in response.ContentData)
                            {
                                HotCommnets[key].Add(new CommentClientData(item));
                            }
                        }
                        OnCommentUpdate?.Invoke(commentType, false);
                        action?.Invoke();
                    }
                    else
                    {
                        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                    }
                }
            }
            else
            {
                if (loadmore == false)
                {
                    if (reqTimeCommnetsTime.ContainsKey(key) && (DateTime.Now - reqTimeCommnetsTime[key]).TotalMinutes > ReqInterval)
                    {
                        TimeCommnets[key].Clear();
                    }
                }
                if (!TimeCommnets.ContainsKey(key))
                {
                    TimeCommnets[key] = new List<CommentClientData>();
                    CommnetsCount[key] = 0;
                }
                var startIndex = TimeCommnets[key].Count == 0 ? 0 : TimeCommnets[key].Count - 1;

                if (startIndex == 0 || loadmore == true && TimeCommnets[key].Count != CommnetsCount[key])
                {
                    var response = await MessageSendHelper.CsCommentdata(new CS_CommentData() { CommentType = commentType, LinkId = linkId, SortType = sortType, StartIndex = startIndex, Length = 15 });
                    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                    {
                        if (loadmore == false)
                        {
                            if (!reqTimeCommnetsTime.ContainsKey(key) || reqTimeCommnetsTime.ContainsKey(key) && (DateTime.Now - reqTimeCommnetsTime[key]).TotalMinutes > ReqInterval)
                            {
                                reqTimeCommnetsTime[key] = DateTime.Now;
                            }
                        }
                        if (!SelfCommnetsCount.ContainsKey(key) && response.SelfComment.Length > 0)
                        {
                            SelfCommnetsCount[key] = response.SelfComment;
                        }
                        if (TimeCommnets.ContainsKey(key) && CommnetsCount.ContainsKey(key))
                        {
                            var commentList = TimeCommnets[key];
                            for (int i = 0; i < response.ContentData.count; i++)
                            {
                                var commentInfo = commentList.FirstOrDefault(s => s.CommentId == response.ContentData[i].CommentId);
                                if (commentInfo == null)
                                {
                                    TimeCommnets[key].Add(new CommentClientData(response.ContentData[i]));
                                }
                            }
                            CommnetsCount[key] = response.CommentCount;
                        }
                        OnCommentUpdate?.Invoke(commentType, false);
                        action?.Invoke();
                    }
                    else
                    {
                        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                    }
                }
            }

        }

        //点赞
        public async void LikeComment(SortTypeEnum sortType, CommentTypeEnum commentType, int linkId, long commentId, Action action)
        {
            var response = await MessageSendHelper.CsLikecomment(new CS_LikeComment() { CommentType = commentType, LinkId = linkId, CommentId = commentId });
            {
                var key = new IntIntKey() { key1 = commentType, key2 = linkId };
                if (!HotCommnets.ContainsKey(key))
                {
                    HotCommnets[key] = new List<CommentClientData>();
                }
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    if (HotCommnets.ContainsKey(key) && CommnetsCount.ContainsKey(key))
                    {
                        var commnet = HotCommnets[key].FirstOrDefault(s => s.CommentId == commentId);
                        commnet.isAwesome = true;
                        commnet.AwesomeNum = response.LikedCount;
                    }
                    if (TimeCommnets.ContainsKey(key) && CommnetsCount.ContainsKey(key))
                    {
                        var commnet = TimeCommnets[key].FirstOrDefault(s => s.CommentId == commentId);
                        commnet.isAwesome = true;
                        commnet.AwesomeNum = response.LikedCount;
                    }

                    action?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }

        //添加评论
        public async void AddComment(SortTypeEnum sortType, CommentTypeEnum commentType, int linkId, string content, Action action = null)
        {
            var key = new IntIntKey() { key1 = commentType, key2 = linkId };
            if (!HotCommnets.ContainsKey(key))
            {
                HotCommnets[key] = new List<CommentClientData>();
            }
            var response = await MessageSendHelper.CsAddcomment(new CS_AddComment() { CommentType = commentType, LinkId = linkId, CommentContent = content });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (HotCommnets.ContainsKey(key))
                {
                    HotCommnets[key].Add(new CommentClientData(response.Comment));
                }
                if (TimeCommnets.ContainsKey(key))
                {
                    TimeCommnets[key].Insert(0, new CommentClientData(response.Comment));
                }
                CommnetsCount[key] = response.CommentCount;
                if (!SelfCommnetsCount.ContainsKey(key))
                {
                    SelfCommnetsCount[key] = response.Comment.Content;
                }
                OnCommentUpdate?.Invoke(commentType, true);
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        //查询数量
        public async void CommentCount(CommentTypeEnum commentType, int linkId)
        {
            var response = await MessageSendHelper.CsCommentcount(new CS_CommentCount() { CommentType = commentType, LinkId = linkId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnCommentCountUpdate?.Invoke(response.CommentCount);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public async void CommentReport(CommentTypeEnum commentType, int linkId, long commentId, EnumReportType reportType,string reportMsg, Action action)
        {
            var response = await MessageSendHelper.CsCommentreport(new CS_CommentReport() { CommentType = commentType, LinkId = linkId, ReportType= reportType,  ReportMsg= reportMsg, CommentId= commentId });
            {
                var key = new IntIntKey() { key1 = commentType, key2 = linkId };
                if (!HotCommnets.ContainsKey(key))
                {
                    HotCommnets[key] = new List<CommentClientData>();
                }
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[594]);
                    action?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }



        public override void Reset()
        {
            HotCommnets.Clear();
            CommnetsCount.Clear();
            TimeCommnets.Clear();
            SelfCommnetsCount.Clear();
            reqCommnetsTime.Clear();
            reqTimeCommnetsTime.Clear();
        }
    }
}