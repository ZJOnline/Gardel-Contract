using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.Proto;
using System;
using Excel;
using ExcelModelBase;
using GameClass.UI;
using ETModel;
using GPPlatform;
using LitJson;
using GPCommon;
using System.Text;
using Google.Protobuf;
using GameClass;
using IMModel;
using UnityEditor;
using System.Linq;

namespace ETHotfix.GameManager
{

    public class Message
    {
        public PlayerChatBaseInfo sender;
        public PlayerChatBaseInfo recreceive;
        public string sendText;
        public DateTime sendTime;
        public bool isShow;
        public FriendFormRequestData friendMessage;
        public long id;
        public string channelId;

    }

    public class SystemMessage
    {
        public string receiveText;
        public DateTime receiveTime;
        public bool isShow;
    }

    public interface IChatChannel
    {
        string ChannelId { get; }
        int ChannelName { get; }
        string ToggleOnChoesSprite { get; }
        string ToggleOffChoesSprite { get; }
        /// <summary>
        /// 是否是跨服
        /// </summary>
        bool IsCrossServer { get; }
        string ChannelDesc { get; }
        bool redPoint { get; }
    }
    /// <summary>
    /// 主擂台赛大厅频道
    /// </summary>
    public class LeiTaiChatChannel : IChatChannel
    {
        public string ChannelId { get => ChatManager.LeiTaiIdx; }
        public int ChannelName { get => 7715; }
        public string ToggleOnChoesSprite { set; get; }
        public string ToggleOffChoesSprite { set; get; }
        public bool IsCrossServer { get => true; }
        public const string Desc = "主擂台赛大厅";

        public string ChannelDesc => Desc;

        public bool redPoint => true;
    }
    /// <summary>
    /// 擂台赛编队频道
    /// </summary>
    public class CpTeamCopyChannel : IChatChannel
    {
        public string ChannelId
        {
            get
            {
                return GameDocument.Instance.CrossArenaCPManager.HasTeam ? ChatManager.CpTeamChannelPrefix + GameDocument.Instance.CrossArenaCPManager.MyTeam.TeamId.ToString() : string.Empty;
            }
        }
        public int ChannelName => 80043;
        public string ToggleOnChoesSprite { set; get; }
        public string ToggleOffChoesSprite { set; get; }
        public bool IsCrossServer => true;

        public const string Desc = "擂台赛组队";

        public string ChannelDesc => Desc;

        public bool redPoint => false;
    }
    /// <summary>
    ///  主擂台赛战斗频道
    /// </summary>
    public class CrossArenaBattleChannel : IChatChannel
    {
        public string ChannelId => ChatManager.BattleChannelPrefix + GameDocument.Instance.FightManager.BattleId;
        public int ChannelName { get => 29; }
        public string ToggleOnChoesSprite { set; get; }
        public string ToggleOffChoesSprite { set; get; }
        public bool IsCrossServer => true;
        public const string Desc = "战斗聊天";

        public string ChannelDesc => Desc;

        public bool redPoint => false;
    }
    public class ChatManager : GameDocManagerBase
    {
        public static readonly string HYZ_IM_UNSCREENED  = "HYZ_IM_UNSCREENED ";

        public Dictionary<string, List<Message>> messageDic;
        public const string CpTeamChannelPrefix = "CpTeam_";
        public const string BattleChannelPrefix = "Battle_";
        public readonly static string WordIdx = "1000";
        public readonly static string LeiTaiIdx = "LeiTai1000";
        public readonly static int MessageCount = 50;
        public readonly static float MessageInterval = 3f;
        private DateTime SendMessageTime = DateTime.MinValue;
        public List<SystemMessage> SysMessageList;

        private string copyString = string.Empty;
        public string CopyString { get => copyString; }

        private string extInfos = string.Empty;

        private string thewarcopyString = string.Empty;
        public string TheWarCopyString { get => thewarcopyString; }
        //已加入的渠道
        public List<ChannelInfo> ChannelIdList { get => channelIdList; }
        private List<ChannelInfo> channelIdList;

        public List<IChatChannel> ChatChannels { get => chatChannels; }
        private List<IChatChannel> chatChannels;

        public delegate void OnFriendMessageUpdateHandle(string idx);
        public event OnFriendMessageUpdateHandle OnFriendMessageUpdate;

        public delegate void OnWorldMessageUpdateHandle(string ChannelId);
        public event OnWorldMessageUpdateHandle OnWorldMessageUpdate;

        public delegate void OnSystemUpdateHandle();
        public event OnSystemUpdateHandle OnSystemMessageUpdate;

        public delegate void OnMessageUpdateHandle(string ChannelId, string idx, string content, string playerName);
        public event OnMessageUpdateHandle OnMessageUpdate;

        public bool NewWordMessage;
        public bool NewSystemMessage;
        private MultiKeyDictionary<EmojiConfig> EmojiConfig;

        private bool LoginSucess;
        public Action SendSucess;
        /// <summary>
        /// 主擂台赛频道
        /// </summary>
        public IChatChannel LeiTaiChannel;
        /// <summary>
        /// 组队副本频道
        /// </summary>
        public IChatChannel CpTeamCopyChannel;
        public IChatChannel CrossArenaBattleChannel;
        protected override void OnInit()
        {
            messageDic = new Dictionary<string, List<Message>>();
            SysMessageList = new List<SystemMessage>();
            EmojiConfig = GameDoc.ExcelLoader.GetExcelData<EmojiConfig>();
            channelIdList = new List<ChannelInfo>();
            chatChannels = new List<IChatChannel>();
            IMMsgHandler.ConnectCallBack = RecConnectCallBack;
            IMMsgHandler.LoginResponse = RecvLoginResponse;
            IMMsgHandler.JoinChannelResponse = RecvJoinChannelResponse;
            IMMsgHandler.ExitChannelResponse = RecvExitChannelResponse;
            IMMsgHandler.SendMsgResponse = RecvSendMsgResponse;
            IMMsgHandler.GetMsgListResponse = RecvGetMsgListResponse;
            IMMsgHandler.MarkReadResponse = RecvMarkReadResponse;
            IMMsgHandler.Disconnection = OnDisconnection;
            IMMsgHandler.PushMsgNotice = RecvPushMsgNotice;

            GameDoc.OnGameExit += OnGameExit;
            InitChannels();
        }

        private void InitChannels()
        {
            LeiTaiChannel = new LeiTaiChatChannel() { ToggleOffChoesSprite = UISpriteLoader.ChatMessageView._lt_xitongxiaoxi1, ToggleOnChoesSprite = UISpriteLoader.ChatMessageView._lt_xitongxiaoxi2 };
            CpTeamCopyChannel = new CpTeamCopyChannel() { ToggleOffChoesSprite = UISpriteLoader.ChatMessageView._lt_xitongxiaoxi1, ToggleOnChoesSprite = UISpriteLoader.ChatMessageView._lt_xitongxiaoxi2 };
            CrossArenaBattleChannel = new CrossArenaBattleChannel() { ToggleOffChoesSprite = UISpriteLoader.ChatMessageView._lt_xitongxiaoxi1, ToggleOnChoesSprite = UISpriteLoader.ChatMessageView._lt_xitongxiaoxi2 };
            chatChannels.Add(LeiTaiChannel);
            chatChannels.Add(CpTeamCopyChannel);
            chatChannels.Add(CrossArenaBattleChannel);
        }

        private string GetSenderInfo(string extInfo = "")
        {
            var sender = new PlayerChatBaseInfo()
            {
                Name = GameDoc.PlayerManager.PlayerName,
                AvatarBorder = GameDoc.PlayerManager.AvatarBorderId,
                AvatarId = GameDoc.PlayerManager.AvatarId,
                Lv = GameDoc.PlayerManager.PlayerLv,
                PlayerIdx = GameDoc.PlayerManager.PlayerId,
                VIPLv = GameDoc.PlayerManager.VipLevel,
                AvatarBorderRank = GameDoc.ArenaManager.PlayerRanking,
                TitleId = GameDoc.PlayerManager.PlayerTitle,
                ExtInfo = extInfo
            };
            ChatContentObj chatContentObj = new ChatContentObj();
            chatContentObj.content = sender.ToByteArray();
            chatContentObj.roleName = GameDoc.PlayerManager.PlayerName;
            return Newtonsoft.Json.JsonConvert.SerializeObject(chatContentObj);
        }

        #region sdk
        private void OnGameExit()
        {
            IMSDK.Instance.Dispose();
        }

        public void CloseConnection()
        {
            IMSDK.Instance.CloseConnection();
        }

        public void IMSDKLogin(string uid, string token)
        {

            IMSDK.Instance.SendLoginRequest(PlatformAPISetting.ClientId, uid, token, PlatformAPISetting.Channel.ToString(), PlatformAPISetting.Platform, GameDoc.PlayerManager.PlayerId, LoginManager.CurServInfo.serverIndex, null, null, GameDoc.LaunchConfig.ChatSDKServerIp);
        }

        private void SendJoinChannelRequest(string channelId, string desc, bool isGroupCross = false)
        {
            if (!string.Empty.Equals(channelId))
            {
                List<ChannelInfo> channelIds = new List<ChannelInfo>();
                channelIds.Add(new ChannelInfo() { ChannelId = channelId, Description = desc, MsgType = isGroupCross ? MsgType.GroupCross : MsgType.GroupInner });
                IMSDK.Instance.SendJoinChannelRequest(channelIds);
            }
        }

        public void ExitChannelRequest(string channelId, bool isGroupCross = false)
        {
            if (!string.Empty.Equals(channelId))
            {
                List<ChannelInfo> channelIds = new List<ChannelInfo>();
                channelIds.Add(new ChannelInfo() { ChannelId = channelId, MsgType = isGroupCross ? MsgType.GroupCross : MsgType.GroupInner });
                IMSDK.Instance.SendExitChannelRequest(channelIds);
            }
        }


        #region sdk回调
        void RecConnectCallBack(System.Net.Sockets.SocketError socketError)
        {
            if (socketError != System.Net.Sockets.SocketError.Success)
            {
                Debug.Log($"<color=#ff0000>{socketError}</color>");
            }
        }

        void RecvLoginResponse(CodeEnum result, string msg, Dictionary<string, long> keyValuePairs)
        {
            if (result == CodeEnum.Success)
            {
                LoginSucess = true;
                SendJoinChannelRequest(WordIdx, "世界频道");
            }
            else
            {
                LoginSucess = false;
                Debug.Log($"<color=#ff0000>{msg}</color>");
            }
        }

        void RecvJoinChannelResponse(CodeEnum result, string msg, List<ChannelInfo> channels)
        {
            if (result == CodeEnum.Success)
            {
                foreach (var item in channels)
                {
                    var info = channelIdList.FirstOrDefault<ChannelInfo>(s => s.ChannelId == item.ChannelId);
                    if (info == null)
                    {
                        channelIdList.Add(item);
                    }
                }
            }
            else
            {
                IMSDK.Instance.SendJoinChannelRequest(channels);
                Debug.Log($"<color=#ff0000>{msg}</color>");
            }
        }

        void RecvExitChannelResponse(CodeEnum result, string msg, List<ChannelInfo> channels)
        {
            if (result == CodeEnum.Success)
            {
                foreach (var item in channels)
                {
                    var info = channelIdList.FirstOrDefault<ChannelInfo>(s => s.ChannelId == item.ChannelId);
                    if (info != null)
                    {
                        channelIdList.Remove(info);
                    }
                }
            }
            else
            {
                Debug.Log($"<color=#ff0000>{msg}</color>");
            }
        }

        void RecvSendMsgResponse(CodeEnum result, string msg)
        {
            if (result != CodeEnum.Success)
            {
                Debug.Log($"<color=#ff0000>{msg}</color>");
                IEnumeratorAwaitExtensions.RunOnUnityScheduler(() =>
                {
                    TipsView.ShowTipsView(msg);
                });
            }
            else
            {

                IEnumeratorAwaitExtensions.RunOnUnityScheduler(() =>
                {
                    SendSucess?.Invoke();
                });

            }
        }

        void RecvGetMsgListResponse(CodeEnum result, string msg, List<IMModel.ChatContent> chatContentList)
        {


        }

        void RecvMarkReadResponse(CodeEnum result, string msg) { }

        void RecvPushMsgNotice(IMModel.ChatContent chatContent)
        {
            IEnumeratorAwaitExtensions.RunOnUnityScheduler(() =>
            {
                if (chatContent != null)
                {
                    //var sender = Newtonsoft.Json.JsonConvert.DeserializeObject<PlayerChatBaseInfo>(chatContent.ExtInfo);
                    ChatContentObj chatContentObj = Newtonsoft.Json.JsonConvert.DeserializeObject<ChatContentObj>(chatContent.ExtInfo);
                    var sender = PlayerChatBaseInfo.Parser.ParseFrom(chatContentObj.content);
                    if (sender != null)
                    {
                        if (chatContent.ChannelId.Contains("@"))
                        {
                            var roles = chatContent.ChannelId.Split('@');
                            string recreceiveIdx = string.Empty;
                            if (roles.Length > 0)
                            {
                                foreach (var item in roles)
                                {
                                    if (!item.Equals(sender.PlayerIdx))
                                    {
                                        recreceiveIdx = item;
                                        break;
                                    }
                                }
                            }
                            PlayerChatBaseInfo sendersss = null;
                            PlayerChatBaseInfo recreceive = null;
                            if (!GameDoc.PlayerManager.PlayerId.Equals(sender.PlayerIdx))
                            {
                                sendersss = sender;
                                var mmmmm = new PlayerChatBaseInfo()
                                {
                                    Name = GameDoc.PlayerManager.PlayerName,
                                    AvatarBorder = GameDoc.PlayerManager.AvatarBorderId,
                                    AvatarId = GameDoc.PlayerManager.AvatarId,
                                    Lv = GameDoc.PlayerManager.PlayerLv,
                                    PlayerIdx = GameDoc.PlayerManager.PlayerId,
                                    VIPLv = GameDoc.PlayerManager.VipLevel,
                                    AvatarBorderRank = GameDoc.ArenaManager.PlayerRanking,
                                    TitleId = GameDoc.PlayerManager.PlayerTitle
                                };
                                recreceive = mmmmm;
                            }
                            else
                            {
                                sendersss = FriendtoChatBaseInfo(recreceiveIdx, false);
                                recreceive = sender;
                            }
                            if (sendersss != null && recreceive != null)
                            {
                                if (!messageDic.ContainsKey(sendersss.PlayerIdx))
                                {
                                    messageDic.Add(sendersss.PlayerIdx, new List<Message>());
                                    messageDic[sendersss.PlayerIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                                }
                                if (messageDic[sendersss.PlayerIdx].Count > MessageCount)
                                {
                                    messageDic[sendersss.PlayerIdx].RemoveAt(0);
                                }
                                else
                                {
                                    var sendTime = messageDic[sendersss.PlayerIdx][messageDic[sendersss.PlayerIdx].Count - 1].sendTime;
                                    if ((CommonTools.ServerTimeByTimeZone - sendTime).TotalMinutes > 5)
                                    {
                                        messageDic[sendersss.PlayerIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                                    }
                                }
                                messageDic[sendersss.PlayerIdx].Add(new Message()
                                {
                                    sendText = chatContent.Content.Replace("#extInfo#", sender.ExtInfo).Replace(HYZ_IM_UNSCREENED ,string.Empty),
                                    recreceive = recreceive,
                                    sendTime = CommonTools.ServerTimeByTimeZone,
                                    sender = sender,
                                    id = chatContent.Id,
                                    channelId = chatContent.ChannelId
                                });
                                var friend = GameDoc.FriendManager.FindFriendByIdx(sender.PlayerIdx);
                                if (friend != null)
                                {
                                    friend.isReadMessage = false;
                                }
                                OnFriendMessageUpdate?.Invoke(sender.PlayerIdx);

                            }
                        }
                        else
                        {
                            var recreceive = new PlayerChatBaseInfo() { PlayerIdx = GameDoc.PlayerManager.PlayerId };
                            if (!messageDic.ContainsKey(chatContent.ChannelId))
                            {
                                messageDic.Add(chatContent.ChannelId, new List<Message>());
                                messageDic[chatContent.ChannelId].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                            }
                            if (messageDic[chatContent.ChannelId].Count > MessageCount)
                            {
                                messageDic[chatContent.ChannelId].RemoveAt(0);
                            }
                            messageDic[chatContent.ChannelId].Add(new Message()
                            {
                                sendText = chatContent.Content.Replace("#extInfo#", sender.ExtInfo).Replace(HYZ_IM_UNSCREENED , string.Empty),
                                recreceive = recreceive,
                                sendTime = CommonTools.ServerTimeByTimeZone,
                                sender = sender,
                                id = chatContent.Id,
                                channelId = chatContent.ChannelId
                            });
                            NewWordMessage = true;
                            OnWorldMessageUpdate?.Invoke(chatContent.ChannelId);
                            OnMessageUpdate?.Invoke(chatContent.ChannelId, sender.PlayerIdx, chatContent.Content.Replace("#extInfo#", sender.ExtInfo), sender.Name);
                        }
                    }
                }
            });
        }

        void OnDisconnection() { }

        #endregion

        #endregion


        public void InsertFriendHelperRequestMessage(FriendFormRequestData obj)
        {
            if (GameDoc.PlayerManager.PlayerIdInLong != obj.Requester) //不是自己发的 
            {
                var player = GameDoc.PlayerManager;
                var recreceive = new PlayerChatBaseInfo()
                {
                    AvatarId = player.AvatarId,
                    Lv = player.PlayerLv,
                    Name = player.PlayerName,
                    PlayerIdx = player.PlayerId,
                    VIPLv = player.VipLevel,
                    TitleId = player.PlayerTitle
                };
                string SenderIdx = obj.Requester.ToString();

                var sender = FriendtoChatBaseInfo(SenderIdx, false);
                if (sender == null) return;

                if (!messageDic.ContainsKey(SenderIdx))
                {
                    messageDic.Add(SenderIdx, new List<Message>());
                    messageDic[SenderIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                }
                if (messageDic[SenderIdx].Count > MessageCount)
                {
                    messageDic[SenderIdx].RemoveAt(0);
                }
                else
                {
                    var sendTime = messageDic[SenderIdx][messageDic[SenderIdx].Count - 1].sendTime;
                    if ((CommonTools.ServerTimeByTimeZone - sendTime).TotalMinutes > 5)
                    {
                        messageDic[SenderIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                    }
                }
                messageDic[SenderIdx].Add(new Message()
                {
                    sendText = obj.MessageContent.Replace(HYZ_IM_UNSCREENED , string.Empty),
                    recreceive = recreceive,
                    sendTime = CommonTools.ServerTimeByTimeZone,
                    sender = sender,
                    friendMessage = obj,
                });

                OnFriendMessageUpdate?.Invoke(sender.PlayerIdx);
                GameDocument.Instance.FriendManager.RaiseOnFriendUpdate();
            }
            else
            {
                var player = GameDoc.PlayerManager;
                var sender = new PlayerChatBaseInfo()
                {
                    AvatarId = player.AvatarId,
                    Lv = player.PlayerLv,
                    Name = player.PlayerName,
                    PlayerIdx = player.PlayerId,
                    VIPLv = player.VipLevel,
                    TitleId = player.PlayerTitle
                };
                string targetIdx = obj.Handler.ToString();
                var recreceive = FriendtoChatBaseInfo(targetIdx, true);

                if (!messageDic.ContainsKey(targetIdx))
                {
                    messageDic.Add(targetIdx, new List<Message>());
                    messageDic[targetIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                }
                if (messageDic[targetIdx].Count > MessageCount)
                {
                    messageDic[targetIdx].RemoveAt(0);
                }
                else
                {
                    var sendTime = messageDic[targetIdx][messageDic[targetIdx].Count - 1].sendTime;
                    if ((CommonTools.ServerTimeByTimeZone - sendTime).TotalMinutes > 5)
                    {
                        messageDic[targetIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                    }
                }
                messageDic[targetIdx].Add(new Message()
                {
                    sendText = obj.MessageContent.Replace(HYZ_IM_UNSCREENED , string.Empty),
                    sender = sender,
                    sendTime = CommonTools.ServerTimeByTimeZone,
                    recreceive = recreceive,
                    friendMessage = obj
                });
                OnFriendMessageUpdate?.Invoke(sender.PlayerIdx);
            }

        }

        public void InserTheWarMessage(string ChannelId, string tips)
        {
            if (!messageDic.ContainsKey(ChannelId))
            {
                messageDic.Add(ChannelId, new List<Message>());
                messageDic[ChannelId].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
            }
            if (messageDic[ChannelId].Count > MessageCount)
            {
                messageDic[ChannelId].RemoveAt(0);
            }
            {
                var recreceive = new PlayerChatBaseInfo() { PlayerIdx = GameDoc.PlayerManager.PlayerId };
                var sender = new PlayerChatBaseInfo() { PlayerIdx = ChannelId };
                messageDic[ChannelId].Add(new Message()
                {
                    sendText = tips.Replace(HYZ_IM_UNSCREENED , string.Empty),
                    recreceive = recreceive,
                    sendTime = CommonTools.ServerTimeByTimeZone,
                    sender = sender,
                    id = -1,
                    channelId = ChannelId
                });
                OnWorldMessageUpdate?.Invoke(ChannelId);
            }
        }
        public List<EmojiConfig> GetAllEmojiConfig()
        {
            return EmojiConfig.ToList();
        }
        public override void Reset()
        {
            IMSDK.Instance.CloseConnection();
            messageDic.Clear();
            SysMessageList.Clear();
            channelIdList.Clear();
            thewarcopyString = string.Empty;
            copyString = string.Empty;
            SendMessageTime = DateTime.MinValue;
            NewWordMessage = false;
            NewSystemMessage = false;
            LoginSucess = false;
        }
        public List<Message> GetMessageIdx(string targetIdx)
        {
            if (messageDic.ContainsKey(targetIdx))
            {
                return messageDic[targetIdx];
            }
            return new List<Message>();
        }

        public void SetCopy(int Type, string name, string color, string extra)
        {
            //type 0宠物 1 符文 3 邀请竞技场
            //var color = quality;
            name = name.Equals(string.Empty) ? "" : name;
            byte[] bytes = Encoding.UTF8.GetBytes(extra);
            copyString = $"{HYZ_IM_UNSCREENED}<<{Type},[{name}],#extInfo#,{color}>>";
            extInfos = Convert.ToBase64String(bytes);
        }

        public void SetWarCellCopy(int type, string cellName, UnityEngine.Vector2Int cellPos, string color)
        {
            thewarcopyString = $"{HYZ_IM_UNSCREENED}<<{type},[{cellName}({cellPos.x}，{cellPos.y})],{cellPos.x}|{cellPos.y},{color}>>";
        }

        public void SetWarCopy(string stringContent)
        {
            thewarcopyString =$"{HYZ_IM_UNSCREENED}{stringContent}";
        }

        #region 逻辑服消息

        public async void ChatReport(string msgId, string content, string targetIdx, EnumReportType enumReportType, string reportMsg, Action action)
        {
            var response = await MessageSendHelper.CsChatreport(new CS_ChatReport() { Content = content, ReportMsg = reportMsg, ReportType = enumReportType, TargetPlayerIdx = targetIdx, MsgId = msgId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke();
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[594]);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        private PlayerChatBaseInfo FriendtoChatBaseInfo(string friendIdx, bool isRead)
        {
            var FriendManager = GameDoc.FriendManager;
            var friend = FriendManager.FindFriendByIdx(friendIdx);
            PlayerChatBaseInfo baseinfo = null;
            if (friend != null)
            {
                friend.isReadMessage = isRead;
                baseinfo = new PlayerChatBaseInfo()
                {
                    PlayerIdx = friend.BaseInfo.PlayerIdx,
                    AvatarId = friend.BaseInfo.AvatarId,
                    Lv = friend.BaseInfo.PlayerLv,
                    Name = friend.BaseInfo.PlayerName,
                    VIPLv = friend.BaseInfo.VIPLv,
                    TitleId = friend.BaseInfo.TitleId
                };
            }
            return baseinfo;
        }

        [MessageHandler(MessageId.SC_WorldChat)]
        private void scChatWorld(SC_WorldChat response)
        {
            var sender = new PlayerChatBaseInfo()
            {
                AvatarId = response.Sender.AvatarId,
                Lv = response.Sender.Lv,
                Name = response.Sender.Name,
                PlayerIdx = response.Sender.PlayerIdx,
                VIPLv = response.Sender.VIPLv

            };
            var recreceive = new PlayerChatBaseInfo() { PlayerIdx = WordIdx };
            if (!messageDic.ContainsKey(WordIdx))
            {
                messageDic.Add(WordIdx, new List<Message>());
                messageDic[WordIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
            }
            if (messageDic[WordIdx].Count > MessageCount)
            {
                messageDic[WordIdx].RemoveAt(0);
            }
            messageDic[WordIdx].Add(new Message()
            {
                sendText = response.Info.Replace(HYZ_IM_UNSCREENED , string.Empty),
                recreceive = recreceive,
                sendTime = CommonTools.ServerTimeByTimeZone,
                sender = sender,
            });
            NewWordMessage = true;
            OnWorldMessageUpdate?.Invoke(WordIdx);
        }

        [MessageHandler(MessageId.SC_FriendChat)]
        private void scFriendChat(SC_FriendChat response)
        {
            var player = GameDoc.PlayerManager;
            var recreceive = new PlayerChatBaseInfo()
            {
                AvatarId = player.AvatarId,
                Lv = player.PlayerLv,
                Name = player.PlayerName,
                PlayerIdx = player.PlayerId,
                VIPLv = player.VipLevel,
                TitleId = player.PlayerTitle
            };
            var sender = FriendtoChatBaseInfo(response.SenderIdx, false);
            if (!messageDic.ContainsKey(response.SenderIdx))
            {
                messageDic.Add(response.SenderIdx, new List<Message>());
                messageDic[response.SenderIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
            }
            if (messageDic[response.SenderIdx].Count > MessageCount)
            {
                messageDic[response.SenderIdx].RemoveAt(0);
            }
            else
            {
                var sendTime = messageDic[response.SenderIdx][messageDic[response.SenderIdx].Count - 1].sendTime;
                if ((CommonTools.ServerTimeByTimeZone - sendTime).TotalMinutes > 5)
                {
                    messageDic[response.SenderIdx].Add(new Message() { sendTime = CommonTools.ServerTimeByTimeZone });
                }
            }
            messageDic[response.SenderIdx].Add(new Message()
            {
                sendText = response.Info.Replace(HYZ_IM_UNSCREENED , string.Empty),
                recreceive = recreceive,
                sendTime = CommonTools.ServerTimeByTimeZone,
                sender = sender,
            });
            OnFriendMessageUpdate?.Invoke(sender.PlayerIdx);
            GameDocument.Instance.FriendManager.RaiseOnFriendUpdate();
        }

        [MessageHandler(MessageId.SC_SystemChat)]
        private void scSystemChat(SC_SystemChat response)
        {
            if (SysMessageList.Count <= 0)
            {
                var message = new SystemMessage() { receiveTime = CommonTools.ServerTimeByTimeZone, receiveText = string.Empty };
                SysMessageList.Add(message);
            }
            else
            {
                if ((CommonTools.ServerTimeByTimeZone - SysMessageList[SysMessageList.Count - 1].receiveTime).TotalMinutes > 5)
                {
                    var message1 = new SystemMessage() { receiveTime = CommonTools.ServerTimeByTimeZone, receiveText = string.Empty };
                    SysMessageList.Add(message1);
                }
            }
            NewSystemMessage = true;
            var message2 = new SystemMessage() { receiveText = response.Info, receiveTime = CommonTools.ServerTimeByTimeZone };
            SysMessageList.Add(message2);

            return;
            #region todo 2021年11月1日14:43:10 
            string playerName = string.Empty;
            string playerId = string.Empty;
            int PetId = 0;
            int PetRarity = 0;
            for (int i = 0; i < response.Params.count; i++)
            {
                switch (response.Params[i].Type)
                {
                    case SystemEntityType.SetPlayerId:
                        playerId = response.Params[i].Params;
                        break;
                    case SystemEntityType.SetPlayerName:
                        playerName = response.Params[i].Params;
                        break;
                    case SystemEntityType.SetPetId:
                        int.TryParse(response.Params[i].Params, out PetId);
                        break;
                    case SystemEntityType.SetPetRarity:
                        int.TryParse(response.Params[i].Params, out PetRarity);
                        break;
                }
            }

            var playerNameLink = string.Empty;
            if (!playerName.Equals(string.Empty))
            {
                playerNameLink = $"<<{10},{playerName},{playerId},#ffffff>>";
            }

            FunctionOpenLvConfig functionCofig = null;
            var functionLink = string.Empty;
            switch (response.MsgEnum)
            {
                case SystemChatEnum.SceObtainPetByDrawCommonCard:
                    functionCofig = GameDoc.PlayerManager.FindFuctionConfigById(EnumFunction.DrawCard);
                    functionLink = $"<<{11},{GameDoc.StrLib[functionCofig.functionname]},{functionCofig.id},#ffffff>>";
                    var petConfig = GameDoc.PetViewManager.FindPetCfgByBookId(PetId);
                    var petLink = $"<<{1000},{GameDoc.StrLib[petConfig.petname]},{string.Empty}, {CommonTools.GetPetQualityColorStr(PetRarity)}>>";
                    SysMessageList.Add(new SystemMessage() { receiveText = string.Format(GameDoc.StrLib[700001], playerNameLink, functionLink, petLink), receiveTime = CommonTools.ServerTimeByTimeZone });
                    break;
                case SystemChatEnum.SceObtainPetByAncient:
                    functionCofig = GameDoc.PlayerManager.FindFuctionConfigById(EnumFunction.AncientCall);
                    functionLink = $"<<{11},{GameDoc.StrLib[functionCofig.functionname]},{functionCofig.id},#ffffff>>";
                    var petConfig2 = GameDoc.PetViewManager.FindPetCfgByBookId(PetId);
                    var petLink2 = $"<<{1000},{GameDoc.StrLib[petConfig2.petname]},{string.Empty}, {CommonTools.GetPetQualityColorStr(PetRarity)}>>";
                    SysMessageList.Add(new SystemMessage() { receiveText = string.Format(GameDoc.StrLib[700002], playerNameLink, functionLink, petLink2), receiveTime = CommonTools.ServerTimeByTimeZone });
                    break;
                case SystemChatEnum.SceObtainPetByWishWell:
                    functionCofig = GameDoc.PlayerManager.FindFuctionConfigById(EnumFunction.WishingWell);
                    functionLink = $"<<{11},{GameDoc.StrLib[functionCofig.functionname]},{functionCofig.id},#ffffff>>";
                    var petConfig3 = GameDoc.PetViewManager.FindPetCfgByBookId(PetId);
                    var petLink3 = $"<<{1000},{GameDoc.StrLib[petConfig3.petname]},{string.Empty}, {CommonTools.GetPetQualityColorStr(PetRarity)}>>";
                    SysMessageList.Add(new SystemMessage() { receiveText = string.Format(GameDoc.StrLib[700003], playerNameLink, functionLink, petLink3), receiveTime = CommonTools.ServerTimeByTimeZone });
                    break;
                case SystemChatEnum.SceObtainPetByFragment:
                    functionCofig = GameDoc.PlayerManager.FindFuctionConfigById(EnumFunction.EfPetFragment);
                    functionLink = $"<<{11},{GameDoc.StrLib[functionCofig.functionname]},{functionCofig.id},#ffffff>>";
                    var petConfig4 = GameDoc.PetViewManager.FindPetCfgByBookId(PetId);
                    var petLink4 = $"<<{1000},{GameDoc.StrLib[petConfig4.petname]},{string.Empty}, {CommonTools.GetPetQualityColorStr(PetRarity)}>>";
                    SysMessageList.Add(new SystemMessage() { receiveText = string.Format(GameDoc.StrLib[700004], playerNameLink, functionLink, petLink4), receiveTime = CommonTools.ServerTimeByTimeZone });
                    break;
                case SystemChatEnum.SceEndlessSpirePassXfloorPer:
                    functionCofig = GameDoc.PlayerManager.FindFuctionConfigById(EnumFunction.Endless);
                    functionLink = $"<<{11},{GameDoc.StrLib[functionCofig.functionname]},{functionCofig.id},#ffffff>>";
                    SysMessageList.Add(new SystemMessage() { receiveText = string.Format(GameDoc.StrLib[700005], playerNameLink, functionLink), receiveTime = CommonTools.ServerTimeByTimeZone });
                    break;
                case SystemChatEnum.SceBossTowerPassXfloor:
                    functionCofig = GameDoc.PlayerManager.FindFuctionConfigById(EnumFunction.BossTower);
                    functionLink = $"<<{11},{GameDoc.StrLib[functionCofig.functionname]},{functionCofig.id},#ffffff>>";
                    SysMessageList.Add(new SystemMessage() { receiveText = string.Format(GameDoc.StrLib[700006], playerNameLink, functionLink), receiveTime = CommonTools.ServerTimeByTimeZone });
                    break;
                case SystemChatEnum.SceCommonLt10Wins:
                    //functionCofig = GameDoc.PlayerManager.FindFuctionConfigById(EnumFunction.);
                    //functionLink = $"<<{11},{GameDoc.StrLib[functionCofig.functionname]},{functionCofig.id},#ffffff>>";
                    //SysMessageList.Add(new SystemMessage() { receiveText = string.Format(GameDoc.StrLib[700007], playerNameLink, functionLink), receiveTime = CommonTools.ServerTimeByTimeZone });

                    break;
                case SystemChatEnum.SceAdvanceLt10Win:

                    break;
                case SystemChatEnum.ScePetRarityUp:

                    break;
                case SystemChatEnum.SceLocalServerPetFirstEvolve:

                    break;
                case SystemChatEnum.SceCorePetEvolve:

                    break;
                case SystemChatEnum.SceArenaEnterXst:

                    break;
                case SystemChatEnum.SceArenaRank1StWithout1St:

                    break;
                case SystemChatEnum.SceArenaRank1StWith1St:

                    break;
                case SystemChatEnum.SceMistKillElite:

                    break;
                case SystemChatEnum.SceMistKillGainDiamondBox:

                    break;
                case SystemChatEnum.SceNewForeignInvasionRank1St:

                    break;
                case SystemChatEnum.SceAuctionRareMineByFarm:

                    break;
                case SystemChatEnum.SceObtainRareItemByFarm:

                    break;
                case SystemChatEnum.SceObtainCallTicketByFarm:

                    break;
                case SystemChatEnum.SceObtainRareItemByPatrol:

                    break;
                case SystemChatEnum.SceObtainRareItemByBrave:

                    break;
                case SystemChatEnum.ScePetMissionObtainDiamond:

                    break;
                case SystemChatEnum.SceArtifactStarUpMax:

                    break;
                case SystemChatEnum.SceVipLvUp:

                    break;
            }

            #endregion

            OnSystemMessageUpdate?.Invoke();
        }

        #endregion



        /// <summary>
        /// 加入聊天室
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        public async void JoinChannelChatServices(string channelId, string desc, bool isGroupCross = false)
        {
            await Awaiters.Until(() => LoginSucess);
            SendJoinChannelRequest(channelId, desc, isGroupCross);
        }

        /// <summary>
        /// 退出聊天室
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        public async void ExitChannelChatServices(string channelId, bool isGroupCross = false)
        {
            var channelInfo = GameDoc.ChatManager.ChatChannels.FirstOrDefault(s => s.ChannelId.Equals(channelId));
            if (channelInfo != null && channelInfo.redPoint)
            {
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.CHANNELMSG_LEAF);
            }
            ExitChannelRequest(channelId, isGroupCross);
        }

        /// <summary>
        /// 发送公共消息
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="content"></param>
        /// <param name="extInfo"></param>
        /// <returns></returns>
        public async void SendMsgWorldChatServices(string channeIdx, string info, Action action, bool iscopy = false, bool isGroupCross = false, string Sextinfo = "")
        {
            Debug.Log($"{IMSDK.Instance.IsConnected()} <=======> {LoginSucess} isGroupCorss=>{isGroupCross} ");
            await Awaiters.Until(() => IMSDK.Instance.IsConnected() && LoginSucess);
            var Channeinfo = channelIdList.FirstOrDefault<ChannelInfo>(s => s.ChannelId == channeIdx);
            if (info != null)
            {
                if (info.Length <= 0)
                    return;
                var count = CommonTools.InputLength(info);
                if (count > 200 && iscopy == false)
                {
                    TipsView.ShowTipsView(GameDoc.StrLib[199]);
                    return;
                }
                if ((CommonTools.ServerTimeByTimeZone - SendMessageTime).TotalSeconds > MessageInterval)
                {
                    var tempExtInfo = iscopy ? extInfos : Sextinfo;
                    var extInfo = GetSenderInfo(tempExtInfo);
                    IMSDK.Instance.SendSendMsgRequest(channeIdx, info, extInfo, isGroupCross ? MsgType.GroupCross : MsgType.GroupInner);
                    SendMessageTime = CommonTools.ServerTimeByTimeZone;
                    SendSucess = action;
                }
                else
                {
                    TipsView.ShowTipsView(GameDoc.StrLib[198]);
                }
            }
            else
            {
                Debug.Log("频道不存在");
            }

        }

        /// <summary>
        /// 私聊
        /// </summary>
        /// <param name="friendId"></param>
        /// <param name="content"></param>
        /// <param name="extInfo"></param>
        /// <returns></returns>
        public async void SendMsgPrivateChatServices(string targetUserId, string info, Action actin, bool isCopy = false, string Sextinfo = "")
        {
            if (GameDoc.GameConfig.usechatsdk)
            {
                if (info.Length <= 0)
                    return;
                if ((CommonTools.ServerTimeByTimeZone - SendMessageTime).TotalSeconds > MessageInterval)
                {
                    var Friendinfo = GameDoc.FriendManager.FindFriendByRoleId(targetUserId);
                    if (Friendinfo != null)
                    {
                        var tempExtInfo = isCopy ? extInfos : Sextinfo;
                        var extInfo = GetSenderInfo(tempExtInfo);
                        IMSDK.Instance.SendSendMsgRequest(targetUserId, info, extInfo, MsgType.P2PInner);
                        SendSucess = actin;
                    }
                }
                else
                {
                    TipsView.ShowTipsView(GameDoc.StrLib[198]);
                }
            }
        }

        /// <summary>
        /// 获取历史消息
        /// </summary>
        /// <param name="channelId"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        public async void GetMsgListChatServices(string channelId, uint size = 10)
        {
            IMSDK.Instance.SendGetMsgListRequest(channelId, size, 0, MsgType.GroupInner);
        }
    }
}
