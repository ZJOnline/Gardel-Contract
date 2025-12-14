using System;
using System.Collections.Generic;
using ETModel;
using ETModel.Proto;
using Excel;
using ExcelModelBase;
using Google.Protobuf;
using Google.Protobuf.Collections;
using IMessage = Google.Protobuf.IMessage;

namespace GameClass
{
    public class MistBattleVirtualServer
    {
        public static Action<int, int> EnterFightAction;
        public static Func<int, int, int> GetItemCount;
        public static Action<int, int, int> SetitemCount;
        
        public static MistBattleVirtualServer Instance { private set; get; }
        public static MistForestRoomInfo CreateOfflineEnvironmentRoomInfo(int mapId, string playerId)
        {
            var roomInfo = new MistForestRoomInfo()
            {
                BriefTeamList = new RepeatedField<MistBriefTeamInfo>(),
                MapId = mapId,
                MistForestItem = new RepeatedField<MistItemInfo>(),
                PlayerInfoList = new RepeatedField<MistPlayerInfo>(),
                RoomId = "-1",
                ShowBossTime = int.MaxValue,
                TeamInfo = new MistTeamInfo(),
            };
            long.TryParse(playerId, out long selfPlayerId);
            foreach (MistVirtualMapConfig item in
                MistBattleEnvironment.ExcelGetter.GetExcelData<MistVirtualMapConfig>())
            {
                if (item.delayborntime == 0)
                {
                    roomInfo.InitMetaData.Add(CreateUnitMeta(item, selfPlayerId));
                }
            }

            return roomInfo;
        }

        public static UnitMetadata CreateUnitMeta(MistVirtualMapConfig config, long playerId)
        {
            UnitMetadata meta = new UnitMetadata();

            meta.BuffData = new RepeatedField<UnitBuffData>();
            meta.MovePath = new RepeatedField<ProtoVector>();
            meta.UnitType = (MistUnitTypeEnum) config.unittype;
            meta.SnapShotData = new UnitSnapShot()
            {
                Pos = new ProtoVector {X = config.pos[0], Y = config.pos[1]},
                Toward = new ProtoVector {X = config.toward[0], Y = config.toward[1]},
                UnitId = config.unitid
            };
            meta.Properties = new PropertyDict();
            foreach (var propData in config.properties)
            {
                AddProperty(meta, (MistUnitPropTypeEnum) propData[0], propData[1]);
            }

            AddProperty(meta, MistUnitPropTypeEnum.MuptUnitId, config.unitid);

            //如果是玩家类型,还需要动态添加playerid
            if (meta.UnitType == MistUnitTypeEnum.MutPlayer)
                AddProperty(meta, MistUnitPropTypeEnum.MuptPlayerId, playerId);

            return meta;
        }

        static void AddProperty(UnitMetadata meta, MistUnitPropTypeEnum propType, long value)
        {
            meta.Properties.Keys.Add(propType);
            meta.Properties.Values.Add(value);
        }

        public MistBattleEnvironment Env { get; private set; }
        public string PlayerName { get; private set; }

        public List<int> BagCountList = new List<int>() {0, 0, 0};

        /// <summary>
        /// {rewardid:count}
        /// </summary>
        private Dictionary<int, int> packItemDict = new Dictionary<int, int>();

        private List<MistItemInfo> dataMistItemInfos = new List<MistItemInfo>();
        private DictionGetter<MistVirtualMapConfig> mapCfg;
        public MistVirtualServerUnitManager UnitMgr { get; }
        public MistVirualServerBuffManager BuffMgr { get; }
        public MistVirtualServerItemManager ItemMgr { get; }
        // public MistVirtualServerMapDataManager MapDataMgr { get; }

        // private bool isInit = false;
        public MistBattleVirtualServer(MistBattleEnvironment env)
        {
            Instance = this;
            Env = env;
            // MapDataMgr = new MistVirtualServerMapDataManager(this);
            UnitMgr = new MistVirtualServerUnitManager(this);
            BuffMgr = new MistVirualServerBuffManager(this);
            ItemMgr = new MistVirtualServerItemManager(this);
            //初始数据
            for (int i = 0; i < 4; i++)
            {
                dataMistItemInfos.Add(new MistItemInfo(){Index = i});
            }
            
            mapCfg = MistBattleEnvironment.ExcelGetter.GetExcelData<MistVirtualMapConfig>()["unitid"];
        }

        public MistVirtualMapConfig GetMapCfg(long unitId)
        {
            return mapCfg[(int)unitId];
        }
        public void SetUnitMetadata(List<UnitMetadata> units)
        {
            UnitMgr.CreateList(units);
        }
        
        
        private void OnLogicHandler()
        {
            
        }

        public void HandleEvent(IMessage eventContent)
        {
            switch (eventContent)
            {
                case Event_AbsorbTreasureBag takeBag:
                    BattleCMD_TreasureBagTakeIn takeCmd = new BattleCMD_TreasureBagTakeIn
                    {
                        BagInfo = new RepeatedField<BattleCMD_TreasureBagTakeIn.Types.BeTakenInBagInfo>()
                    };
                    foreach (var bagUnitId in takeBag.AbsorbBagId)
                    {
                        var bagObj = Env.GetUnitById(bagUnitId) as TreasureBagUnit;
                        takeCmd.BagInfo.Add(new BattleCMD_TreasureBagTakeIn.Types.BeTakenInBagInfo
                        {
                            BagConfigId = bagObj.BagConfigId,
                            TargetId = bagObj.UnitId,
                            TakerId = takeBag.TakerId
                        });

                        BagCountList[bagObj.RewardType] += bagObj.RewardCount;
                    }

                    Env.CmdExecuter.ExecuteCommand<CMD_TakeInTreasureBag>(takeCmd.ToByteString(), Env);
                    break;
                case Event_SendSnapShot snap:
                    UnitMgr.SetSnapshot(snap);
                    break;
                case Event_TouchTarget event_touchtarget:
                    var toucher = Env.GetUnitById(event_touchtarget.ToucherId);
                    if (toucher != null)
                    {
                        var objUnit = Env.GetUnitById(event_touchtarget.TargetId);
                        UnitMgr.Collision(objUnit,toucher);
                    }
                    break;
                case Event_CastItemSkill itemSkill:
                    ItemMgr.UseItemAndSkill(itemSkill.CasterId,itemSkill.Index);
                    break;
            }
            
        }
        
        public void Update()
        {
            // if (!isInit)
            // {
            //     EventManager.Dispatch(EventId.OnMistNewbieMission,true,0,3,0);
            //     isInit = true;
            // }
        }
        
        public void AddLootPackItemCount(int rewardId, int newCount,bool isAddLog=true)
        {
            var mapConf =
                MistBattleEnvironment.ExcelGetter.GetExcelData<MistWorldMapConfig>()["mapid"][Env.MapId];

            if (!packItemDict.TryGetValue(rewardId, out int count))
            {
                packItemDict.Add(rewardId,newCount);
                count = newCount;
            }
            else
            {
                count += newCount;
                packItemDict[rewardId] = count;
            }
            var newAddMsg = new SC_UpdateMistLootPackInfo()
                {FullUpdate = false, Rule = (EnumMistRuleKind) mapConf.maprule, ItemDict = new MistLootPackItemDict()};
            newAddMsg.ItemDict.CarryRewardId.Add(rewardId);
            newAddMsg.ItemDict.Count.Add(count);
            
            EventManager.Dispatch(EventId.OnMistNewbieMission,true,1,rewardId);
            MessageDispatcher.Dispatch(MessageId.SC_UpdateMistLootPackInfo, newAddMsg);

            if (!isAddLog)
            {
                return;
            }
            BattleCMD_BroacastTips tip = new BattleCMD_BroacastTips
            {
                TipsType = EnumMistTipsType.EmttPickupBox,
                TipsParams = new RepeatedField<MistTipsParma>
                {
                    new MistTipsParma
                    {
                        PramType = 1,
                        ParamVal = MistBattleEnvironment.GetPlayerName(Env.LocalPlayerId)
                    },
                    new MistTipsParma {PramType = 0, ParamVal = rewardId.ToString()}
                }
            };
            Env.CmdExecuter.ExecuteCommand<CMD_BroadcastTips>(tip.ToByteString(), Env);            
        }

        #region 服务器发送给客户端
        
        public void SC_RemoveBuff(long targetId,int buffId)
        {
            BattleCMD_RemoveBuff cmd = new BattleCMD_RemoveBuff
            {
                BuffId = buffId,
                TargetId = targetId
            };
            
            Env.CmdExecuter.ExecuteCommand<CMD_RemoveBuff>(cmd.ToByteString(), Env);            
        }
        public void SC_AddBuff(long hostId,int buffId,int stackCount,int lifeTime)
        {
            BattleCMD_AddBuff buff = new BattleCMD_AddBuff
            {
                BuffData = new UnitBuffData
                {
                    HostId = hostId,
                    BuffId = buffId,
                    StackCount = 0,
                    MaxLifeTime = lifeTime,
                    RemainLifeTime = lifeTime
                }
            };
            Env.CmdExecuter.ExecuteCommand<CMD_AddBuff>(buff.ToByteString(), Env);            
        }

        public void SC_AddObj(UnitMetadata unitMetadata)
        {
            BattleCMD_AddObj addObjCmd = new BattleCMD_AddObj()
            {
                ObjsMetaData = new RepeatedField<UnitMetadata>() { unitMetadata }
            };
            Env.CmdExecuter.ExecuteCommand<CMD_AddObj>(addObjCmd.ToByteString(),Env);            
        }
        /// <summary>
        /// UnitManager使用
        /// </summary>
        /// <param name="objId"></param>
        public void SC_RemoveObj(long objId)
        {
            BattleCMD_RemoveObj remove = new BattleCMD_RemoveObj
            {
                ObjIds = new RepeatedField<long> {objId}
            };
            Env.CmdExecuter.ExecuteCommand<CMD_RemoveObj>(remove.ToByteString(), Env);            
        }

        private void SC_UpdateItemSkill()
        {
            BattleCMD_UpdateItemSkill itemSkill = new BattleCMD_UpdateItemSkill();
            itemSkill.HostId = Env.LocalPlayer.UnitId;
            itemSkill.MistItemData = new RepeatedField<MistItemInfo>();
            itemSkill.MistItemData.AddRange(dataMistItemInfos);
            Env.CmdExecuter.ExecuteCommand<CMD_ItemSkillChanged>(itemSkill.ToByteString(), Env);
        }

        /// <summary>
        /// 属性改变
        /// </summary>
        /// <param name="targetId">大于0是unitid，否则是玩家自己id</param>
        public void SC_PropertyChange(long targetId,MistUnitPropTypeEnum propTypeEnum,long value)
        {
            BattleCMD_PropertyChange change = new BattleCMD_PropertyChange();
            change.TargetUnitID = targetId > 0 ? targetId : Env.LocalPlayer.UnitId;
            change.PropertyType = propTypeEnum;
            change.NewValue = value;
            Env.CmdExecuter.ExecuteCommand<CMD_PropertyChange>(change.ToByteString(), Env);
        }

        public void SC_ChangePos(int posx,int posy,int towardsx,int towardsy)
        {
            BattleCMD_ChangePos changePos = new BattleCMD_ChangePos();
            changePos.TargetId = Env.LocalPlayer.UnitId;
            changePos.Pos = new ProtoVector() {X = posx, Y = posy};
            changePos.Towards = new ProtoVector() {X = towardsx, Y = towardsy};
            Env.CmdExecuter.ExecuteCommand<CMD_PositionChange>(changePos.ToByteString(), Env);
        }

        public void SC_MovePath(long targetId, ProtoVector curPos, List<ProtoVector> nextPosList)
        {
            BattleCMD_MovePath movePath = new BattleCMD_MovePath();
            movePath.TargetId = targetId;
            movePath.CurrentPos = curPos;
            movePath.NextPosList.Add(nextPosList);
            Env.CmdExecuter.ExecuteCommand<CMD_MovePath>(movePath.ToByteString(), Env);
        }
        
        #endregion

        #region 数据处理接口

        /// <summary>
        /// 道具or技能栏
        /// </summary>
        /// <param name="index"></param>
        /// <returns>-1无对应道具</returns>
        public MistItemInfo GetItemAndSkill(int index)
        {
            return dataMistItemInfos[index];
        }
        public void UseItemAndSkill(int index)
        {
            foreach (var item in dataMistItemInfos)
            {
                if (item.Index == index)
                {
                    item.ItemCfgId = 0;
                    break;
                }
            }
            SC_UpdateItemSkill();
        }
        public void AddItemAndSkill(int itemCfgId)
        {
            for (int i = 0; i < dataMistItemInfos.Count; i++)
            {
                var item = dataMistItemInfos[i];
                if (item.ItemCfgId == 0)
                {
                    item.ItemCfgId = itemCfgId;
                    break;
                }
            }
            SC_UpdateItemSkill();
        }

        #endregion
        public void Dispose()
        {
            UnitMgr?.Dispose();
            BuffMgr?.Dispose();
            ItemMgr?.Dispose();
            
            packItemDict.Clear();
        }
    }
}