using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Skill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public static class TheWarUtils
    {
        public static string GetCellNameWithLevel(this TheWarLogicCell cell)
        {
            if (cell.CellLevel > 0)
                return $"{GameDocument.Instance.StrLib[cell.TileNameLocal]} ({CommonTools.GetLvlString(cell.CellLevel)})";
            else
                return $"{GameDocument.Instance.StrLib[cell.TileNameLocal]}";
        }

        /// <summary> 发起修改指定位置驻扎宠物的请求 </summary>
        public static async ETTask BeginPutPet(this TheWarStationTroopsData troopObj, TheWarPetInfo newPet)
        {
            CS_StationTroops request = new CS_StationTroops();
            request.TroopsInfo = new Google.Protobuf.Collections.RepeatedField<StationTroopsInfo>();
            var stInfo = new StationTroopsInfo();
            stInfo.CellPos = new Position { X = troopObj.CellPos.x, Y = troopObj.CellPos.y };
            stInfo.PetIdx = newPet.InsId;
            request.TroopsInfo.Add(stInfo);
            var response = await ETHotfix.Proto.MessageSendHelper.CsStationtroops(request);
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }

        /// <summary> 发起移除指定位置驻扎宠物的请求 </summary>
        public static async ETTask ClearStationPet(this TheWarStationTroopsData troopObj)
        {
            if (troopObj.IsAnyPetStation)
            {
                CS_ClearStationTroops request = new CS_ClearStationTroops();
                request.GridPos = new Position { X = troopObj.CellPos.x, Y = troopObj.CellPos.y };
                var response = await ETHotfix.Proto.MessageSendHelper.CsClearstationtroops(request);
                if (response.RetCode != TheWarRetCode.TwrcSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode);
                }
            }
        }

        public static async ETTask<WarPetData> QueryGridBattleData(this LogicCell_FootHold cell)
        {
            CS_QueryGridBattleData request = new CS_QueryGridBattleData { GridPos = new Position { X = cell.Position.x, Y = cell.Position.y } };
            var response = await ETHotfix.Proto.MessageSendHelper.CsQuerygridbattledata(request);
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            List<Vector2Int> buffs = new List<Vector2Int>();
            foreach (var buffId in response.ExtBuffList)
                buffs.Add(new Vector2Int(buffId, 1));
            cell.SetExtraBuff(buffs);

            if (response.PetHpData != null)
            {
                for (int i = 0; i < response.PetHpData.PetIdx.Count; i++)
                {
                    cell.RecordFormPetHP(response.PetHpData.PetIdx[i], response.PetHpData.HpRate[i]);
                }
            }
            var warPetData = response.WarPetData;
            Vector2Int pos = new Vector2Int() { x = response.GridPos.X, y = response.GridPos.Y };
            var stationTroopInfo = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetStationTroopInfo(pos);
            if (warPetData == null || (warPetData != null && warPetData.PetCfgId == 0))
            {
                stationTroopInfo.ChangeStationPet(null);
                return null;
            }
            else
            {
                //当请求驻扎信息时，同时更新数据
                var theWarPetInfo = stationTroopInfo.GetStationPet();
                if (theWarPetInfo == null)
                {
                    stationTroopInfo.ChangeStationPet(new TheWarPetInfo(GameDocument.Instance.TheWarManager.Environment));
                }
                stationTroopInfo.GetStationPet().FillPetData(warPetData);
                return warPetData;
            }
        }

        public static TheWarPlayerInfo FillInfo(this TheWarPlayerInfo playerData, TheWarPlayerBaseInfo baseInfo)
        {
            playerData.PlayerId = long.Parse(baseInfo.PlayerInfo.PlayerId);
            playerData.PlayerGroupId = baseInfo.Camp;
            playerData.Avatar = baseInfo.PlayerInfo.Avatar;
            playerData.AvatarBorder = baseInfo.PlayerInfo.AvatarBorder;
            playerData.AvatarBorderRank = baseInfo.PlayerInfo.AvatarBorderRank;
            playerData.PlayerLevel = baseInfo.PlayerInfo.Level;
            playerData.PlayerName = baseInfo.PlayerInfo.PlayerName;
            playerData.NewTitle = baseInfo.PlayerInfo.NewTitleId;
            playerData.VIPLevel = baseInfo.PlayerInfo.VipLevel;
            playerData.SpawnPos = new Vector2Int(baseInfo.SpawnCellPos.X, baseInfo.SpawnCellPos.Y);
            return playerData;
        }

        public static Excel.TheWarJobTileConfig FindJobTileConfigByLevel(int Lvl)
        {
            return GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarJobTileConfig>()["id"][Lvl];
        }

        public static string GetIcon(this SupportIncomingTypeEnum type)
        {
            switch (type)
            {
                case SupportIncomingTypeEnum.DoorPoint:
                    return UISpriteLoader.TheWarView._yz_icon_shuijing;
                case SupportIncomingTypeEnum.HolyWater:
                    return UISpriteLoader.TheWarView._common_icon_shengshui;
                case SupportIncomingTypeEnum.WarGold:
                    return UISpriteLoader.TheWarView._yz_icon_huobi;
                default:
                    return default;
            }
        }

        public static async ETTask PullPetPoolInfo(this TheWarPetPool pPool)
        {
            if (pPool.m_petInfoList != null) return;

            CS_QueryWarPetData request = new CS_QueryWarPetData();
            request.QueryAllPet = true;
            request.PlayerIdx = pPool.m_env.SelfInfo.PlayerId.ToString();
            var response = await ETModel.Proto.MessageSendHelper.CsQuerywarpetdata(request, 1, true);
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            else
            {
                var petmaxCount = pPool.m_env.PlayerJobTileManul.FinalPetCountLimit;
                if (pPool.m_petInfoList == null)
                {
                    pPool.m_petInfoList = new List<TheWarPetInfo>(petmaxCount);
                    for (int i = 0; i < petmaxCount; i++)
                    {
                        pPool.m_petInfoList.Add(new TheWarPetInfo(pPool.m_env));
                    }
                }

                pPool.UpdatePetData(response.PetList);

                pPool.m_banishedPetIdx.Clear();
                for (int i = 0; i < response.BanedIdx.Count; i++)
                {
                    pPool.m_banishedPetIdx[long.Parse(response.BanedIdx[i])] = CommonTools.TimestampToDateTime(response.BanExpireTime[i]);
                }
            }
        }



        public static TheWarPetInfo GetPetInfoByIdx(this TheWarPetPool pPool, long residentPetIdx)
        {
            var petList = pPool.GetPetPoolInfo();
            foreach (var pet in petList)
            {
                if (!pet.HasPetData) continue;

                if (pet.InsIdLong == residentPetIdx)
                    return pet;
            }

            return default;
        }

        /// <summary>
        /// 添加宠物到宠物池中
        /// </summary>
        /// <param name="addpetIdxs"></param>
        /// <returns></returns>
        public static async ETTask<bool> AddPetToPool(this TheWarPetPool pPool, params TheWarPetPool.PoolEditInfo[] editInfos)
        {
            var pool = pPool.GetPetPoolInfo();
            if (pool != null)
            {
                CS_AddNewPetToWar request = new CS_AddNewPetToWar();
                foreach (var editInfo in editInfos)
                {
                    request.PetPosData.Add(new WarPetPosData { PetIdx = editInfo.addpetIdx, IndexToAdd = editInfo.index });
                }
                var response = await ETHotfix.Proto.MessageSendHelper.CsAddnewpettowar(request);
                if (response.RetCode != TheWarRetCode.TwrcSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode);
                    return false;
                }
                else
                {
                    foreach (var changedPets in response.NewPets)
                    {
                        var targetPool = pool[changedPets.IndexOfList];
                        if (targetPool.HasPetData) //下阵的宠物进入CD,并且从队伍中移除
                        {
                            pPool.SetPetAddCoolDown(targetPool.InsIdLong);
                            pPool.m_env.TeamManager.RemovePetFromAllTeam(targetPool.InsIdLong);
                        }
                        targetPool.FillPetData(changedPets);
                    }
                    EventManager.Dispatch(ETModel.EventId.TheWarPetPoolUpdate);
                    pPool.UpdatePetHasSlotRedPoint();
                    return true;
                }
            }

            return false;
        }

        /// <summary> 获取当前位置上的宠物，如果没有则返回null </summary>
        /// <returns></returns>
        public static TheWarPetInfo GetPetInfo(this TheWarTeamData.TeamSlot slot)
        {
            if (slot.IsLocked) return null;
            else if (slot.PetIdx <= 0) return null;
            else
            {
                return slot.m_env.PlayerPetPool.GetPetInfoByIdx(slot.PetIdx);
            }
        }

        public static async ETTask<bool> BeginClaimAFKReward(this TheWarPlayerInfo.PlayerExtraInfo extra)
        {
            CS_ClaimAfkReward request = new CS_ClaimAfkReward();
            var response = await ETHotfix.Proto.MessageSendHelper.CsClaimafkreward(request);
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                extra.m_env.SelfExtraInfo.LastClaimAFKRewardTime = CommonTools.ServerTime;
                return true;
            }
        }

        /// <summary> 放弃占领地块 </summary>
        public static async ETTask<bool> GiveOcc(this LogicCell_FootHold fh)
        {
            if (fh.PlayerSpawn)
            {
                return false;
            }
            if (fh.OccupierPlayerId != fh.m_env.PlayerInfoManager.SelfInfo.PlayerId)
            {
                return false;
            }

            var response = await ETHotfix.Proto.MessageSendHelper.CsClearownedgrid(new Proto.CS_ClearOwnedGrid { Pos = new Position { X = fh.Position.x, Y = fh.Position.y } });
            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                return true;
            }
        }
        /// <summary> 取消放弃地块的操作 </summary>
        public static async ETTask<bool> CancelGiveOcc(this LogicCell_FootHold fh)
        {
            if (!fh.IsRemoving) return false;

            var response = await ETHotfix.Proto.MessageSendHelper.CsCancelclearownedgrid(new ETHotfix.Proto.CS_CancelClearOwnedGrid { Pos = new Position { X = fh.Position.x, Y = fh.Position.y } });
            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                return true;
            }
        }


        /// <summary> 占领地块 </summary>
        public static async void Occ(this LogicCell_FootHold fh, bool skipBattle = false)
        {
            if (fh.PlayerSpawn) return;
            if (fh.OccupierPlayerId == fh.m_env.PlayerInfoManager.SelfInfo.PlayerId) return;

            //var response = await ETHotfix.Proto.MessageSendHelper.CsOccupythewargrid(new Proto.CS_OccupyTheWarGrid { Pos = new ETModel.Proto.Position { X = fh.Position.x, Y = fh.Position.y } });
            //if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            //{
            //    TipsView.ShowTipsView(response.RetCode);
            //}
            var response = await GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteTheWar, skipBattle, new string[] { fh.Position.x.ToString(), fh.Position.y.ToString() });

            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }

        /// <summary> 提升职位 </summary>
        public static async ETTask<bool> PromoteJobTile(this TheWarJobTileManul jobTile)
        {
            var response = await ETHotfix.Proto.MessageSendHelper.CsPromotejobtile(new CS_PromoteJobTile());
            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                jobTile.JobTileLevel++;
                foreach (var group in response.JobTileTask.TargetGroup)
                {
                    jobTile.SetMissionStep(group.CfgId, group.Progress, group.Finished);
                }
                return true;
            }
        }

        public static async void MarkPos(this ETModel.TheWarPlayerInfo.PlayerExtraInfo playerExtra, UnityEngine.Vector2Int pos)
        {
            var response = await ETModel.Proto.MessageSendHelper.CsOperatecollectionpos(new CS_OperateCollectionPos { BAdd = true, Pos = new Position { X = pos.x, Y = pos.y } });
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            else
            {
                playerExtra.MarkedCellPos.Add(pos);
            }
        }

        public static async ETTask<bool> RemoveMarkPos(this ETModel.TheWarPlayerInfo.PlayerExtraInfo playerExtra, UnityEngine.Vector2Int pos)
        {
            if (GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.IsDefaultMarkPos(pos))
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3982]);
                return false;
            }
            else
            {
                var response = await ETModel.Proto.MessageSendHelper.CsOperatecollectionpos(new CS_OperateCollectionPos { BAdd = false, Pos = new Position { X = pos.x, Y = pos.y } });
                if (response.RetCode != TheWarRetCode.TwrcSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode);
                    return false;
                }
                else
                {
                    playerExtra.MarkedCellPos.Remove(pos);
                    return true;
                }

            }

        }

        /// <summary> 请求升级 </summary>
        /// <returns></returns>
        public static async ETTask<bool> BeginLevelUp(this ItemTechSet ts)
        {
            if (!ts.EnableLevelUp) return false;

            var response = await ETHotfix.Proto.MessageSendHelper.CsPromotetechnology(new CS_PromoteTechnology { ProfessionType = (int)ts.TechRaceType });
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                foreach (var key in ts.m_posItemInfo.Keys.ToArray())
                {
                    var removingItem = ts.m_posItemInfo[key];
                    ts.m_posItemInfo[key] = null;
                    ts.m_host.RemoveItem(removingItem);
                }

                ts.Level++;
                ts.UpdateFixVirtualItem();

                ts.m_host.UpdateRedNoticeState_CanMerge();
                ts.m_host.UpdateRedNoticeState_CanLevelUp();

                return true;
            }
        }


        public static void FillData(this TheWarTeamData teamData, WarTeamInfo teamInfo)
        {
            for (int i = 0; i < teamInfo.PetInfo.Pos.Count; i++)
            {
                var index = teamInfo.PetInfo.Pos[i];
                var petIdx = long.Parse(teamInfo.PetInfo.PetIdx[i]);

                teamData.m_petSlotList[index].SetPet(petIdx);
            }
            for (int i = 0; i < teamInfo.SkillInfo.Pos.Count; i++)
            {
                var index = teamInfo.SkillInfo.Pos[i];
                var skillData = teamInfo.SkillInfo.Skill[i];
                teamData.m_skillInsideList[index] = new TheWarTeamData.TeamSkill(skillData.SkillId, skillData.SkillLv);
            }
        }

        /// <summary> 添加开门资源 </summary>
        /// <param name="addValue"></param>
        public static async ETTask<bool> LoadDoorPoint(this LogicCell_CrystalTower ct, int addValue)
        {
            if (addValue > ct.m_env.SelfExtraInfo.WarDP_Amount)
            {
                return false;
            }

            Proto.CS_SubmitDpResource request = new Proto.CS_SubmitDpResource();
            request.SubmitPos = new Position { X = ct.Position.x, Y = ct.Position.y };
            request.SubmitCount = addValue;
            var response = await ETHotfix.Proto.MessageSendHelper.CsSubmitdpresource(request);
            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                return true;
            }
        }

        public static int GetPrice(this TheWarItem.MergeStuffData stuffData)
        {
            return GameDocument.Instance.ExcelLoader.GetExcelData<TheWarItemConfig>()["itemid"][stuffData.CfgId].price;
        }

        public static bool IsEnough(this TheWarItem.MergeStuffForUI uiStuff)
        {
            return uiStuff.GetLackCount() <= 0;
        }

        public static int GetLackCount(this TheWarItem.MergeStuffForUI uiStuff)
        {
            if (!uiStuff.UseGold)
                return uiStuff.NeedCount - GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetItemCountByCfgId(uiStuff.CfgId);
            else
                return uiStuff.NeedCount - GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.WarGold_Amount;
        }

        /// <summary> 获得合成材料列表 </summary>
        /// <returns></returns>
        public static List<TheWarItem.MergeStuffData> GetMergeStuffItems(int cfgId)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarItemConfig>()["itemid"][cfgId];
            List<TheWarItem.MergeStuffData> res = new List<TheWarItem.MergeStuffData>();
            foreach (var rawData in conf.composite)
            {
                res.Add(new TheWarItem.MergeStuffData { CfgId = rawData[0], NeedCount = rawData[1] });
            }

            return res;
        }
        /// <summary> 发起装备请求 </summary>
        public static async ETTask BeginEquip(this TheWarItem warItem, PetClass specialClass)
        {
            if (warItem.ProDefine != specialClass) return; //无法装备到指定职业

            var equipSlot = warItem.m_itemPool.GetTechDataByProType(specialClass);
            if (equipSlot.Config.needquality < warItem.Quality) return;  //装备槽等级不够

            if (equipSlot.GetEquipItemByPos(warItem.PosDefine) != null) return; //该位置已有装备

            var response =
                await ETModel.Proto.MessageSendHelper.CsEquiponitem(
                    new CS_EquipOnItem { EquipItemIdx = warItem.Idx, ItemPos = warItem.PosDefine, ProfessionType = (int)specialClass }
                    );

            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            else
            {
                equipSlot.Equip(warItem);
                FightNumberChangeView.Invoke(warItem.FightPower, -1, FightNumberChangeView.ConvertType(specialClass));
            }
        }

        public static string GetPropertyName(this TheWarItem.BuffDescribtor bfbt)
        {
            var propConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Property>()["id"][bfbt.Att];
            if (propConf == null) return ((PetProperty)bfbt.Att).ToString();
            else return GameDocument.Instance.StrLib[propConf.name];
        }
        /// <summary> 向服务器发起请求，保存队伍数据 </summary>
        /// <param name="newTeamInfo">key为位置索引(没有包含的位置表示该位置改为空)，value为新的宠物数据（为null表示该位置改为空）</param>
        /// <returns></returns>
        public static async ETTask<bool> UpdatePetTeam(this TheWarTeamData td, IDictionary<int, string> newTeamInfo)
        {
            var request = new CS_UpdateWarTeamPet();
            request.PetInfo = new WarTeamPetDict();
            request.TeamType = td.TeamType;
            foreach (var item in newTeamInfo)
            {
                if (item.Value == null) continue;

                request.PetInfo.Pos.Add(item.Key);
                request.PetInfo.PetIdx.Add(item.Value);
            }
            var response = await ETHotfix.Proto.MessageSendHelper.CsUpdatewarteampet(request);
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                foreach (var slot in td.m_petSlotList)
                {
                    var newPetData = newTeamInfo.ContainsKey(slot.SlotIndex) ? newTeamInfo[slot.SlotIndex] : default;
                    slot.SetPet(newPetData == null ? 0 : long.Parse(newPetData));
                }
                EventManager.Dispatch(ETModel.EventId.TheWarTeamUpdate);
                return true;
            }
        }

        /// <summary>
        /// 向服务器发起请求，保存队伍技能配置
        /// </summary>
        /// <param name="newSkillInfo">key为位置索引(没有包含的位置表示该位置改为空)，value为新的宠物数据（为null表示该位置改为空</param>
        /// <returns></returns>
        public static async ETTask<bool> UpdatePetTeam(this TheWarTeamData td, IDictionary<int, TheWarTeamData.TeamSkill> newSkillInfo)
        {
            var request = new CS_UpdateWarTeamSkill();
            request.TeamType = td.TeamType;
            request.SkillInfo = new WarTeamSkillDict();
            request.SkillInfo.Pos = new Google.Protobuf.Collections.RepeatedField<int>();
            request.SkillInfo.Skill = new Google.Protobuf.Collections.RepeatedField<SkillBattleDict>();
            foreach (var item in newSkillInfo)
            {
                if (item.Value == null || item.Value.SkillId == 0) continue;
                request.SkillInfo.Pos.Add(item.Key);
                request.SkillInfo.Skill.Add(new SkillBattleDict { SkillId = item.Value.SkillId, SkillLv = item.Value.SkillLevel });
            }
            var response = await ETHotfix.Proto.MessageSendHelper.CsUpdatewarteamskill(request);
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }
            else
            {
                for (int i = 0; i < td.m_skillInsideList.Count; i++)
                {
                    var newSkillData = newSkillInfo.ContainsKey(i) ? newSkillInfo[i] : default;
                    td.m_skillInsideList[i] = newSkillData;
                }
                td.SkillEquipUpdate?.Invoke();
                EventManager.Dispatch(ETModel.EventId.TheWarSkillUpdate);
                return true;
            }
        }

        public static void GetMergeTask(TheWarItem.MergeStuffData item, ref List<TheWarItem.MergeTask> tasks)
        {
            //判断背包中是否足够
            var hasCount = GameDocument.Instance.TheWarManager.Environment.PlayerItemPool.GetItemCountByCfgId(item.CfgId);
            if (hasCount < item.NeedCount) //数量不足
            {
                int lackCount = item.NeedCount - hasCount;
                //计算金币合成的消耗量
                int needGold = item.GetPrice() * lackCount;
                //计算道具合成的消耗量
                List<TheWarItem.MergeStuffData> needItem = new List<TheWarItem.MergeStuffData>();
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<TheWarItemConfig>()["itemid"][item.CfgId];
                foreach (var data in conf.composite)
                    needItem.Add(new TheWarItem.MergeStuffData { CfgId = data[0], NeedCount = data[1] * lackCount });

                //生成合成任务
                TheWarItem.MergeTask task = new TheWarItem.MergeTask(item.CfgId, needGold, needItem, lackCount);
                foreach (var costItem in task.CostItemList)
                {
                    GetMergeTask(costItem, ref tasks);
                }
                tasks.Add(task);
            }
        }

        public static void GetMergeStuffDeep(int cfgId, ref List<TheWarItem.MergeStuffForUI> res)
        {
            if (res == null) res = new List<TheWarItem.MergeStuffForUI>();

            var mergeStuffs = GetMergeStuffItems(cfgId);
            if (mergeStuffs.Count == 0)
            {
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarItemConfig>()["itemid"][cfgId];
                var mergestuff = new TheWarItem.MergeStuffForUI() { NeedCount = conf.price, UseGold = true };
                if (res.Count > 0)
                {
                    mergestuff.NeedCount *= res[res.Count - 1].GetLackCount();
                }
                res.Add(mergestuff);
            }
            else
            {
                var stuff = mergeStuffs[0];
                var mergestuff = new TheWarItem.MergeStuffForUI() { CfgId = stuff.CfgId, NeedCount = stuff.NeedCount };
                if (res.Count > 0)
                {
                    mergestuff.NeedCount *= res[res.Count - 1].GetLackCount();
                }
                res.Add(mergestuff);
                if (!mergestuff.IsEnough())
                {
                    GetMergeStuffDeep(stuff.CfgId, ref res);
                }
            }
        }

        public static void MarkCell(this TheWarLogicCell cell)
        {
            cell.m_env.PlayerInfoManager.SelfInfo.ExtraInfo.MarkPos(cell.Position);
        }

        public static bool IsFlaged(this TheWarLogicCell.OperationEnum value, TheWarLogicCell.OperationEnum flag)
        {
            return (value & flag) == flag;
        }

        /// <summary> 向服务器查询队伍信息 </summary>
        public static async ETTask QueryTeamInfo(this TheWarTeamManager teamData)
        {
            Debug.Log("[YZ]拉取队伍信息");
            var response = await ETHotfix.Proto.MessageSendHelper.CsQuerywarteam(new CS_QueryWarTeam(), 1, true);
            Debug.Log("[YZ]获得队伍信息,开始处理...");
            if (response.RetCode == TheWarRetCode.TwrcSuccess)
            {
                foreach (var teamInfo in response.TotalTeamInfo)
                {
                    teamData.m_teamDict[teamInfo.TeamType].FillData(teamInfo);
                }
            }
            teamData.m_isInitialized = true;
            Debug.Log("[YZ]处理队伍信息成功");

        }

        /// <summary> 获取玩家拥有的所有宠物 </summary>
        /// <returns></returns>
        public static List<IPetDisplay> GetPlayerPetList(this TheWarTeamManager teamManager)
        {
            var petPoolItem = teamManager.m_env.PlayerPetPool.GetPetPoolInfo();
            List<IPetDisplay> res = new List<IPetDisplay>();
            foreach (var petInfo in petPoolItem)
            {
                if (petInfo.HasPetData)
                    res.Add(petInfo.ToDisplayData());
            }
            return res;
        }

        public static IPetDisplay ToDisplayData(this TheWarPetInfo petInfo)
        {
            if (petInfo == null) return null;
            return new TheWarPetDisplay(petInfo);
        }

        public struct TheWarPetDisplay : IPetDisplay
        {
            bool IPetDisplay.IsPrepare(int TeamNum)
            {
                var teamList = GameDocument.Instance.TheWarManager.Environment.TeamManager.GetTeamDataList();
                if (teamList == null) return false;

                if (!teamList.TryGetValue((WarTeamType)TeamNum, out TheWarTeamData value)) return false;

                return value.CheckIsInTeam(this.m_rawData);
            }

            private TheWarPetInfo m_rawData;

            public string InsId => m_rawData.InsId;

            public int Id => m_rawData.Id;

            public int Level => m_rawData.Level;

            public int UpLvl => m_rawData.UpLvl;

            public long Ability => m_rawData.Ability;

            public int PetType => m_rawData.PetType;

            public int Rarity => m_rawData.Rarity;

            public int GemCfgId => m_rawData.GemCfgId;

            public string GemId => m_rawData.GemId;

            public string Name => GameDocument.Instance.StrLib[m_rawData.PetConfig.petname];

            public PetBaseProperties PetConfig => m_rawData.PetConfig;

            public Dictionary<int, int> UpPropertys => null;

            public TheWarPetInfo RawData { get => m_rawData; }

            public string NameWithEvolveLvl => Name.AddEvolveLvString(EvolveLv).SetPetNameByQuality(Rarity);

            public int EvolveLv => m_rawData.EvolveLv;

            public TheWarPetDisplay(TheWarPetInfo petInfo)
            {
                m_rawData = petInfo;
            }
        }
    }
}
