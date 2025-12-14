using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Excel;
using ETHotfix.Proto;
using System.Threading.Tasks;
using System.Linq;
using System;
using Google.Protobuf.Collections;
using ETModel;

namespace ETHotfix.GameManager
{
    public class CompareFightManager : GameDocManagerBase, IRevertableManager
    {
        /// <summary>
        /// 玩家房间内行为类型
        /// </summary>
        public enum CFBEHAVIORTYPE
        {
            NONE=0,//无操作
            /// <summary>
            /// 房主准备
            /// </summary>
            OWNERREADY,
            /// <summary>
            /// 房主取消准备
            /// </summary>
            OWNERREADYCANCEL,
            /// <summary>
            /// 房主重设房间信息
            /// </summary>
            OWNERRESET,
            /// <summary>
            /// 房主踢人
            /// </summary>
            OWNERKICK,
            /// <summary>
            /// 房主解散房间
            /// </summary>
            OWNERDELETE,
            /// <summary>
            /// 房主邀请
            /// </summary>
            OWNERINVITE,
            /// <summary>
            /// 成员进入
            /// </summary>
            OTHERENTER,
            /// <summary>
            /// 成员准备
            /// </summary>
            OTHERREADY,
            /// <summary>
            /// 成员取消准备
            /// </summary>
            OTHERREADYCANCEL,
            /// <summary>
            /// 成员退出
            /// </summary>
            OTHERQUIT,
        }

        #region Actions
        /// <summary>
        /// 主面板显示更新
        /// </summary>
        public Action action_UpdatePanel;
        /// <summary>
        /// 刷新房间信息
        /// </summary>
        public Action action_UpdateRoom;
        /// <summary>
        /// 成员收到房间解散
        /// </summary>
        public Action action_RoomDelete;
        /// <summary>
        /// 玩家被踢
        /// </summary>
        public Action action_BeKick;
        /// <summary>
        /// 房间准备状态改变（不管是否房主）
        /// </summary>
        public Action action_FightCancel;

        public Action<CompareFightItem> action_LookItemArray;
        public Action<CompareFightItem> action_LookItemDisable;
        #endregion

        //玩家当前行为
        private CFBEHAVIORTYPE currentBehavior = CFBEHAVIORTYPE.NONE;
        CrossArenaPvp config_pvp
        {
            get
            {
                return GameDoc.ExcelLoader.GetExcelData<CrossArenaPvp>()["id"][1];
            }
        }
        private bool isInit = false;
        /// <summary>
        /// 是否打开选择彩头界面
        /// </summary>
        public bool OpenLucky { get; private set; }
        private List<string> RoomIds;
        public CrossArenaPvpRoom SelfRoom { get; private set; }
        private Dictionary<string, CrossArenaPvpRoom> RoomsDic;
        /// <summary>
        /// 房间列表，如果自己有房间就放第一
        /// 使用时如果多次调用，最好存到临时变量里
        /// </summary>
        public List<CompareFightRoomInfo> RoomList
        {
            get
            {
                List<CompareFightRoomInfo> list = new List<CompareFightRoomInfo>();
                if (SelfRoom != null)
                {
                    list.Add(new CompareFightRoomInfo(SelfRoom));
                }
                foreach (var item in RoomsDic.Values)
                {
                    list.Add(new CompareFightRoomInfo(item));
                }
                //排序
                //满足战力限制
                //满足等级限制
                //满足彩金数额
                //非房主踢出过房间
                //宠物限制
                list = list.OrderBy(s =>
                {
                    if (s.LevelPass && s.ConusmePass && s.TickPass && s.PetPass && s.Room.Fight == 0)
                    {
                        return -1;
                    }
                    else
                    {
                        return 0;
                    }
                }).OrderBy(s => -s.Room.TotalPower).OrderBy(s => s.Room.TotalLv).ToList();
                return list;
            }
        }

        /// <summary>
        /// 自己是否房主
        /// </summary>
        public bool SelfRoomOwner
        {
            get
            {
                return SelfRoom != null && SelfRoom.Owner?.PlayerBaseInfo?.PlayerId == GameDocument.Instance.PlayerManager.PlayerId;
            }
        }
        /// <summary>
        /// 自己是否房间成员
        /// </summary>
        public bool SelfRoomAtter
        {
            get
            {
                return SelfRoom != null && SelfRoom.Atter?.PlayerBaseInfo?.PlayerId == GameDocument.Instance.PlayerManager.PlayerId;
            }
        }

        public CompareFightManager()
        {
            RoomIds = new List<string>();
            RoomsDic = new Dictionary<string, CrossArenaPvpRoom>();
        }

        public async ETTask<bool> InitCompareFight()
        {
            if (isInit)
            {
                return true;
            }
            //if(GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo].PetMap.Count <= 0)
            //{
            //    await GameDocument.Instance.PrepareWarManager.SaveBestFightTeamInfoByMainLine(TeamNumEnum.TneQiecuo);
            //}
            var b = await Send_CS_CrossArenaPvpPanel();
            if (b)
            {
                //这里需要判断一下，如果自己有房间，设置编队为房间队伍信息
                if (SelfRoomOwner)
                {
                    TeamInfo teamInfo = SelfRoom.Owner.TeamInfo;
                    GetPetAndSkill(teamInfo, out RepeatedField<PositionPetMap> petMap, out RepeatedField<SkillMap> SkillMap);
                    await MessageSendHelper.CsUpdateteam(new CS_UpdateTeam() { TeamNum = TeamNumEnum.TneQiecuo, Maps = petMap, SkillMap = SkillMap }, 1, false);
                }
                else if (SelfRoomAtter)
                {
                    TeamInfo teamInfo = SelfRoom.Atter.TeamInfo;
                    GetPetAndSkill(teamInfo, out RepeatedField<PositionPetMap> petMap, out RepeatedField<SkillMap> SkillMap);
                    await MessageSendHelper.CsUpdateteam(new CS_UpdateTeam() { TeamNum = TeamNumEnum.TneQiecuo, Maps = petMap, SkillMap = SkillMap }, 1, false);
                }
                isInit = true;
            }
            return b;
        }

        #region 发送
        public async ETTask<bool> Send_CS_CrossArenaPvpPanel()
        {
            CS_CrossArenaPvpPanel send = new CS_CrossArenaPvpPanel();
            var request = await MessageSendHelper.CsCrossarenapvppanel(send);
            if (request != null)
            {
                InitPanelData(request);
                return true;
            }
            return false;
        }

        public async ETTask<bool> Send_CS_CrossArenaPvpRefresh(string roomid)
        {
            CS_CrossArenaPvpRefresh send = new CS_CrossArenaPvpRefresh();
            send.RoomId = roomid;
            var request = await MessageSendHelper.CsCrossarenapvprefresh(send);
            if (request != null)
            {
                RefreshData(request);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 创建房间
        /// </summary>
        /// <returns></returns>
        public async ETTask<bool> Send_CS_CrossArenaOpen(int costIndex, int maxLv, List<int> blackpet, string roomid,
            RepeatedField<PositionPetMap> maps, RepeatedField<SkillMap> skillMap)
        {
            CS_CrossArenaOpen send = new CS_CrossArenaOpen();
            send.CostIndex = costIndex;
            send.MaxLv = maxLv;
            send.Blackpet = new Google.Protobuf.Collections.RepeatedField<int>();
            send.Blackpet.AddRange(blackpet);
            send.Id = roomid;
            send.Maps = maps;
            send.SkillMap = skillMap;
            var request = await MessageSendHelper.CsCrossarenaopen(send);
            if (request?.Ret.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 房间进入或退出
        /// </summary>
        public async ETTask<bool> Send_CS_CrossArenaPvpJoin(string id, bool join, RepeatedField<PositionPetMap> maps, RepeatedField<SkillMap> skillMap)
        {
            currentBehavior = join ? CFBEHAVIORTYPE.OTHERENTER : CFBEHAVIORTYPE.OTHERQUIT;
            CS_CrossArenaPvpJoin send = new CS_CrossArenaPvpJoin();
            send.Id = id;
            send.Join = join ? 0 : 1;
            send.Maps = maps;
            send.SkillMap = skillMap;
            var request = await MessageSendHelper.CsCrossarenapvpjoin(send);
            currentBehavior = CFBEHAVIORTYPE.NONE;
            if (request?.Ret.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Ret.RetCode_, request.Ret.Params);
                return false;
            }
        }

        /// <summary>
        /// 准备或取消准备
        /// </summary>
        public async ETTask<bool> Send_CS_CrossArenaPvpReady(string id, bool ready)
        {
            if (SelfRoomOwner)
            {
                currentBehavior = ready ? CFBEHAVIORTYPE.OWNERREADY : CFBEHAVIORTYPE.OWNERREADYCANCEL;
            }
            else if (SelfRoomAtter)
            {
                currentBehavior = ready ? CFBEHAVIORTYPE.OTHERREADY : CFBEHAVIORTYPE.OTHERREADYCANCEL;
            }
            CS_CrossArenaPvpReady send = new CS_CrossArenaPvpReady();
            send.Id = id;
            send.Ready = ready ? 0 : 1;
            var request = await MessageSendHelper.CsCrossarenapvpready(send);
            currentBehavior = CFBEHAVIORTYPE.NONE;
            if (request?.Ret.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Ret.RetCode_, request.Ret.Params);
                return false;
            }
        }

        /// <summary>
        /// 踢人
        /// </summary>
        public async ETTask<bool> Send_CS_CrossArenaPvpKick(string id)
        {
            currentBehavior = CFBEHAVIORTYPE.OWNERKICK;
            CS_CrossArenaPvpKick send = new CS_CrossArenaPvpKick();
            send.Id = id;
            var request = await MessageSendHelper.CsCrossarenapvpkick(send);
            currentBehavior = CFBEHAVIORTYPE.NONE;
            if (request?.Ret.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Ret.RetCode_, request.Ret.Params);
                return false;
            }
        }

        /// <summary>
        /// 关闭房间
        /// </summary>
        public async ETTask<bool> Send_CS_CrossArenaPvpClose(string id)
        {
            currentBehavior = CFBEHAVIORTYPE.OWNERDELETE;
            CS_CrossArenaPvpClose send = new CS_CrossArenaPvpClose();
            send.Id = id;
            var request = await MessageSendHelper.CsCrossarenapvpclose(send);
            currentBehavior = CFBEHAVIORTYPE.NONE;
            if (request?.Ret.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Ret.RetCode_, request.Ret.Params);
                return false;
            }
        }

        /// <summary>
        /// 观战
        /// </summary>
        public async ETTask<bool> Send_CS_CrossArenaPvpViewFight(string roomid)
        {
            CS_CrossArenaPvpViewFight send = new CS_CrossArenaPvpViewFight();
            send.RoomId = roomid;
            var request = await MessageSendHelper.CsCrossarenapvpviewfight(send);
            if (request?.Ret.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(request.Ret.RetCode_, request.Ret.Params);
                return false;
            }
        }
        #endregion

        #region 接收
        [MessageHandler(MessageId.SC_CrossArenaPvpInfoOne)]
        private void OnSC_CrossArenaPvpInfoOne(SC_CrossArenaPvpInfoOne request)
        {
            UpdateOneData(request);
            MessageSendHelper.Send(new CS_CrossArenaPvpNotice());
        }

        [MessageHandler(MessageId.SC_CrossArenaPvpPrepare)]
        private void OnSC_CrossArenaPvpPrepare(SC_CrossArenaPvpPrepare request)
        {
            if(request.Time == 0)
            {
                //战斗取消
                action_FightCancel?.Invoke();
            }
            else
            {
                GameDoc.UIManager.ShowUI<CompareFightNoticView>().ShowFightReady(request.Time);
            }
        }

        [MessageHandler(MessageId.SC_CrossRenaPvpNeedBack)]
        private void OnSC_CrossRenaPvpNeedBack(SC_CrossRenaPvpNeedBack request)
        {
            //GameDoc.UIManager.ShowUI<CompareFightErrorView>();
        }
        #endregion

        #region 数据处理
        private void InitPanelData(SC_CrossArenaPvpPanel request)
        {
            OpenLucky = request.HaveCost == 0;
            SelfRoom = request.MyRoom;
            RoomIds.Clear();
            foreach (var id in request.Ids)
            {
                if (SelfRoom != null && SelfRoom.Id == id)
                {
                    //自己房间ID不放里面，需过滤掉
                    continue;
                }
                RoomIds.Add(id);
            }
            RoomsDic.Clear();
            foreach (var room in request.Room)
            {
                if(SelfRoom?.Id == room.Id)
                {
                    continue;
                }
                RoomsDic[room.Id] = room;
            }
        }

        //获取更多列表刷新
        private void RefreshData(SC_CrossArenaPvpRefresh request)
        {
            foreach (var room in request.Room)
            {
                if(SelfRoom?.Id == room.Id)
                {
                    continue;
                }
                RoomsDic[room.Id] = room;
            }
        }

        private void UpdateOneData(SC_CrossArenaPvpInfoOne request)
        {
            //0新增 1删除 2房间内数据变化
            if (request.Type == 0)
            {
                //新增房间不会有客人
                if (request.Room.Owner.PlayerBaseInfo.PlayerId == GameDocument.Instance.PlayerManager.PlayerId)
                {
                    SelfRoom = request.Room;
                    action_UpdatePanel?.Invoke();
                }
                else
                {
                    RoomIds.Add(request.Room.Id);
                    if(RoomIds.Count == RoomsDic.Count + 1)
                    {
                        //房间信息已经刷新到最后，直接添加，不然等用户滑动刷新
                        RoomsDic[request.Room.Id] = request.Room;
                        action_UpdatePanel?.Invoke();
                    }
                }
            }
            else if (request.Type == 1)
            {
                if(SelfRoom != null && SelfRoom.Id == request.Room.Id)
                {
                    //自己房间被删除
                    bool prvAtter = SelfRoomAtter; //SelfRoom=null 之后会改变，先存起来
                    SelfRoom = null;
                    if (RoomIds.Contains(request.Room.Id))
                    {
                        RoomIds.Remove(request.Room.Id);
                    }
                    action_UpdatePanel?.Invoke();
                    if (prvAtter)
                    {
                        //对于成员来说是房间解散
                        action_RoomDelete?.Invoke();
                    }
                }
                else
                {
                    if (RoomIds.Contains(request.Room.Id))
                    {
                        RoomIds.Remove(request.Room.Id);
                    }
                    if (RoomsDic.ContainsKey(request.Room.Id))
                    {
                        RoomsDic.Remove(request.Room.Id);
                        action_UpdatePanel?.Invoke();
                    }
                }
            }
            else if (request.Type == 2)
            {
                if(SelfRoom == null)
                {
                    if(request.Room.Atter?.PlayerBaseInfo?.PlayerId == GameDocument.Instance.PlayerManager.PlayerId)
                    {
                        //加入
                        SelfRoom = request.Room;
                        if (RoomsDic.ContainsKey(request.Room.Id))
                        {
                            RoomsDic.Remove(request.Room.Id);
                        }
                        action_UpdatePanel?.Invoke();
                    }
                    else
                    {
                        //其他房间更新信息
                        if (RoomsDic.ContainsKey(request.Room.Id))
                        {
                            RoomsDic[request.Room.Id] = request.Room;
                        }
                    }
                }
                else
                {
                    if (request.Room.Owner.PlayerBaseInfo.PlayerId == GameDocument.Instance.PlayerManager.PlayerId)
                    {
                        //房主(不管啥状态更新，直接刷界面就行)
                        bool enter = AttNull(SelfRoom.Atter) && !AttNull(request.Room.Atter);//是否是有玩家新加入
                        SelfRoom = request.Room;
                        action_UpdateRoom?.Invoke();
                        action_UpdatePanel?.Invoke();
                        if (enter)
                        {
                            CompareFightRoomView view = GameDoc.UIManager.GetUIViewModel<CompareFightRoomView>();
                            if(view == null || view.UIState != UIObject.EnumViewState.Shown)
                            {
                                GameDoc.UIManager.ShowUI<CompareFightNoticView>().SomeOneEnterRoom(request.Room.Atter.PlayerBaseInfo.PlayerName);
                            }
                        }
                    }
                    else
                    {
                        //成员        准备，被踢，退出
                        if (!AttNull(request.Room.Atter))
                        {
                            SelfRoom = request.Room;
                            action_UpdateRoom?.Invoke();
                            action_UpdatePanel?.Invoke();
                        }
                        else
                        {
                            //被踢或者退出，房间加入列表里
                            SelfRoom = null;
                            RoomsDic[request.Room.Id] = request.Room;
                            if(currentBehavior == CFBEHAVIORTYPE.NONE)
                            {
                                //主动退出再操作的地方已处理， 没有操作表示被踢
                                action_BeKick?.Invoke();
                            }
                            action_UpdatePanel?.Invoke();
                        }
                    }
                }
            }
        }
        #endregion

        #region 客户端内部数据处理或接口
        public int DisableNum
        {
            get
            {
                return config_pvp.blackpetnum;
            }
        }
        private List<CompareFightLuckyInfo> luckyList;
        public List<CompareFightLuckyInfo> LuckyList
        {
            get
            {
                if (luckyList == null)
                {
                    luckyList = new List<CompareFightLuckyInfo>();
                    //有一个空，先加入
                    luckyList.Add(new CompareFightLuckyInfo(-1, config_pvp.consume[0]));
                    for (int i = 0; i < config_pvp.consume.Count; i++)
                    {
                        CompareFightLuckyInfo info = new CompareFightLuckyInfo(i, config_pvp.consume[i]);
                        luckyList.Add(info);
                    }
                }
                return luckyList;
            }
        }

        public CompareFightLuckyInfo GetLuckyInfo(int index)
        {
            for (int i = 0; i < LuckyList.Count; i++)
            {
                if (LuckyList[i].index == index)
                {
                    return LuckyList[i];
                }
            }
            Debug.LogError("获取彩金数据失败");
            return null;
        }

        //public long GetPowerMax(long selfpower)
        //{
        //    return selfpower * config_pvp.powerlimit[1] / 100;
        //}

        //public long GetPowerMin(long selfpower)
        //{
        //    return selfpower * config_pvp.powerlimit[0] / 100;
        //}

        //public int GetLevelMax(int selflv)
        //{
        //    return selflv * config_pvp.levellimit[1] / 100;
        //    return 999;
        //}

        //public int GetLevelMin(int selflv)
        //{
        //    return Mathf.Max(1, selflv * config_pvp.levellimit[0] / 100);
        //}

        /// <summary>
        /// 获取当前自己的编队数据
        /// </summary>
        /// <returns></returns>
        public RepeatedField<PositionPetMap> GetSelfPetMap()
        {
            TeamInfo teamInfo = GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo];
            RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
            foreach (var item in teamInfo.PetMap)
            {
                petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)(item.Position), PetIdx = item.PetIdx });
            }
            return petMap;
        }

        /// <summary>
        /// 获取当前自己的编队数据
        /// </summary>
        /// <returns></returns>
        public RepeatedField<SkillMap> GetSelfSkillMap()
        {
            TeamInfo teamInfo = GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo];
            RepeatedField<SkillMap> skillMap = new RepeatedField<SkillMap>();
            if (teamInfo.LinkSkillId1 != 0)
            {
                skillMap.Add(new Proto.SkillMap() { SkillCfgId = teamInfo.LinkSkillId1, SkillPosition = TeamSkillPositionEnum.TspePosition1 });
            }
            if (teamInfo.LinkSkillId2 != 0)
            {
                skillMap.Add(new Proto.SkillMap() { SkillCfgId = teamInfo.LinkSkillId2, SkillPosition = TeamSkillPositionEnum.TspePosition2 });
            }
            return skillMap;
        }

        /// <summary>
        /// 获取房间的宠物字典数据
        /// </summary>
        public Dictionary<string, Pet> GetPetDic(RepeatedField<Pet> Pets)
        {
            Dictionary<string, Pet> petdic = new Dictionary<string, Pet>();
            foreach (var pet in Pets)
            {
                petdic[pet.Id] = pet;
            }
            return petdic;
        }

        /// <summary>
        /// 通过teaminfo获取相关的petmap和skillmap
        /// </summary>
        public void GetPetAndSkill(TeamInfo teamInfo, out RepeatedField<PositionPetMap> petMap, out RepeatedField<SkillMap> SkillMap)
        {
            petMap = new RepeatedField<PositionPetMap>();
            for (int i = 0; i < teamInfo.PetMap.Count; i++)
            {
                petMap.Add(new PositionPetMap() { Position = (TeamPetPositionEnum)teamInfo.PetMap[i].Position, PetIdx = teamInfo.PetMap[i].PetIdx });
            }
            SkillMap = new RepeatedField<SkillMap>();
            if (teamInfo.LinkSkillId1 > 0)
            {
                SkillMap.Add(new SkillMap() { SkillCfgId = teamInfo.LinkSkillId1, SkillPosition = TeamSkillPositionEnum.TspePosition1 });
            }
            if (teamInfo.LinkSkillId2 > 0)
            {
                SkillMap.Add(new SkillMap() { SkillCfgId = teamInfo.LinkSkillId2, SkillPosition = TeamSkillPositionEnum.TspePosition2 });
            }
        }

        private bool AttNull(CrossArenaPvpPlayer atter)
        {
            return string.IsNullOrEmpty(atter?.PlayerBaseInfo?.PlayerId);
        }
        #endregion

        /// <summary>
        /// 邀请成功加入之后跳转到房间
        /// </summary>
        public async void JumpToRoom()
        {
            ContestArenaView view = GameDocument.Instance.UIManager.GetUIViewModel<ContestArenaView>();
            if( view == null || view.UIState != UIObject.EnumViewState.Shown)
            {
                TargetManager.GoToView(TargetView.CrossArena);
            }
            await Awaiters.Until(()=> { return GameDoc.UIManager.IsUIViewShowing<ContestArenaView>(); } );
            TargetManager.GoToView(TargetView.CompareFight, ()=>
            {
                if (SelfRoom != null)
                {

                    GameDocument.Instance.UIManager.ShowUI<CompareFightRoomView>().InitUI();
                }
            });
        }

        public override void Reset()
        {
            SelfRoom = null;
            RoomIds.Clear();
            RoomsDic.Clear();
            isInit = false;
            luckyList = null;
        }

        public async void RevertManager()
        {
            //重连
            var b = await Send_CS_CrossArenaPvpPanel();
            if (b)
            {
                action_UpdatePanel?.Invoke();
                action_UpdateRoom?.Invoke();
            }
        }
    }

    public class CompareFightLuckyInfo
    {
        public int index;
        public RewardView rewardView;

        public CompareFightLuckyInfo(int _in, List<int> _intlist)
        {
            index = _in;
            if(index == -1)
            {
                List<int> _list = new List<int>();
                _list.Add(_intlist[0]);
                _list.Add(_intlist[1]);
                _list.Add(0);
                rewardView = new RewardView(_list);
            }
            else
            {
                rewardView = new RewardView(_intlist);
            }
        }
    }

    public class CompareFightRoomInfo
    {
        public CrossArenaPvpRoom Room;
        public long CurrentPower
        {
            get
            {
                return GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteCrossArenaPvp, TeamTypeEnum.TteQiecuo);
            }
        }

        public bool LevelPass
        {
            get
            {
                return Room.MinLv <= GameDocument.Instance.PlayerManager.PlayerLv && GameDocument.Instance.PlayerManager.PlayerLv <= Room.MaxLv;
            }
        }

        public bool ConusmePass
        {
            get
            {
                var info = GameDocument.Instance.CompareFightManager.GetLuckyInfo(Room.CostIndex);
                return ResUtil.GetCurResNumber(info.rewardView) >= info.rewardView.Num;
            }
        }

        public bool TickPass
        {
            get
            {
                return !Room.Blacklist.Contains(GameDocument.Instance.PlayerManager.PlayerId);
            }
        }

        public bool PetPass
        {
            get
            {
                List<int> petidInMap = new List<int>();
                var teaminfo = GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneQiecuo];
                foreach (var pmap in teaminfo.PetMap)
                {
                    var petinfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(pmap.PetIdx);
                    if(petinfo != null)
                    {
                        petidInMap.Add(petinfo.Id);
                    }
                }
                bool backPet = false;
                for (int i = 0; i < petidInMap.Count; i++)
                {
                    if (Room.Blackpet.Contains(petidInMap[i]))
                    {
                        backPet = true;
                        break;
                    }
                }
                return !backPet;
            }
        }

        public CompareFightRoomInfo(CrossArenaPvpRoom room)
        {
            Room = room;
        }
    }
}