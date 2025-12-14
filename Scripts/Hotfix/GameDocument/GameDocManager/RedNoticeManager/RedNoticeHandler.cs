using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Skill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ILRuntime.Runtime;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public static class RedNoticeHandler
    {
        private readonly static char Separator = '_';
        private static Dictionary<string, Func<string, Result>> s_handlerDict = new Dictionary<string, Func<string, Result>>();

        public static void Init()
        {
            var type = typeof(RedNoticeHandler);
            var methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);

            foreach (var method in methods)
            {
                var atts = method.GetCustomAttributes(typeof(RedNoticeAttribute), true);
                if (atts == null) continue;
                foreach (var att in atts)
                {
                    if (att is RedNoticeAttribute rnAtt)
                    {
                        if (!s_handlerDict.ContainsKey(rnAtt.NodeName))
                        {
                            s_handlerDict.Add(rnAtt.NodeName,
                                (instanceId) =>
                                {
                                    try
                                    {
                                        var res = (Result)method.Invoke(null, new string[] { instanceId });
                                        return res;
                                    }
                                    catch (Exception ex)
                                    {
                                        Debug.LogError(ex);
                                        throw new Exception($"{rnAtt.NodeName}的处理方法{method.Name}不具备有效的instanceId参数");
                                    }
                                });

                            //Debug.LogFormat("<color=#00ff00>加载红点处理方法{0}->{1}</color>", rnAtt.NodeName, method.Name);
                        }
                        else
                        {
                            Debug.LogErrorFormat("{0}的处理逻辑发现有重复的定义:{1}", rnAtt.NodeName, method.Name);
                        }
                    }

                }
            }
        }


        public static (bool state, string instanceId) HandleRedState(string nodeName, string instanceId)
        {
            var res = s_handlerDict[nodeName].Invoke(instanceId);
            return (res.State, res.InstanceId);
        }

        [RedNotice(RedTreeNodeName.THEWAR_HASCOLLECTION_LEAF)]
        public static Result UpdateTheWarHasCollection(string insId)
        {
            var res = new Result { InstanceId = insId };
            res.State = GameDocument.Instance.TheWarManager.HasCollection;
            return res;
        }

        [RedNotice(RedTreeNodeName.GHOSTENTER_LEAF)]
        public static Result UpdateGhostEnter(string insId)
        {
            var res = new Result { InstanceId = insId };
            var state = GameDocument.Instance.RedNoticeManager.GetNodeState(RedTreeNodeName.GHOSTENTER_LEAF);
            if (GameDocument.Instance.ActivityManager.MistGhostBusterActivity != null)
            {
                var timeRange = GameDocument.Instance.ActivityManager.MistGhostBusterActivity.ActivityTime;   //限时活动
                if (CommonTools.ServerTimeByTimeZone < timeRange.start || CommonTools.ServerTimeByTimeZone > timeRange.end)
                {
                    res.State = false;
                }
                else
                {
                    if (state == false)
                    {
                        var num = GameDocument.Instance.BagManager.GetItemNumber((int)ItemIDEnum.MistGhostBusterticket);
                        state = GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.DailyFreeEntryCount > 0 || num > 0;
                    }
                    res.State = state;

                }
            }
            return res;
        }

        [RedNotice(RedTreeNodeName.THEWAR_EQUIP_CANUPGRADE_LEAF)]
        public static Result UpdateTheWarEquipCanUpGrade(string insId)
        {
            var res = new Result { InstanceId = insId };
            var env = GameDocument.Instance.TheWarManager.Environment;
            if (env == null)
            {
                res.State = false;
            }
            else
            {
                switch (insId)
                {
                    case nameof(PetClass.Shooter):
                        res.State = env.PlayerItemPool.GetTechDataByProType(PetClass.Shooter)?.GetLevelUpState() == 0; break;
                    case nameof(PetClass.Support):
                        res.State = env.PlayerItemPool.GetTechDataByProType(PetClass.Support)?.GetLevelUpState() == 0; break;
                    case nameof(PetClass.Tank):
                        res.State = env.PlayerItemPool.GetTechDataByProType(PetClass.Tank)?.GetLevelUpState() == 0; break;
                    case nameof(PetClass.Warrior):
                        res.State = env.PlayerItemPool.GetTechDataByProType(PetClass.Warrior)?.GetLevelUpState() == 0; break;
                }
            }

            return res;
        }

        [RedNotice(RedTreeNodeName.HONORWALL_STABLEREWARD_LEAF)]
        [RedNotice(RedTreeNodeName.HONORWALL_SEASONREWARD_LEAF)]
        public static Result UpdateHonorWallStableWard(string insId)
        {
            var res = new Result { InstanceId = insId };
            var kindValue = int.Parse(insId);
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfRankingEntrance))
            {
                res.State = false;
            }
            else
            {
                var rank = GameDocument.Instance.HonorWallManager.GetRankInstanceByRankDataType((EnumRankingType)kindValue);
                if (rank != null)
                {
                    res.State = rank.HasRewardCanClaim;
                }
            }

            return res;
        }

        [RedNotice(RedTreeNodeName.THEWAR_EQUIP_CANMERGE_LEAF)]
        public static Result UpdateTheWarEquipCanMerge(string insId)
        {
            var res = new Result { InstanceId = insId };
            var env = GameDocument.Instance.TheWarManager.Environment;
            if (env == null)
            {
                res.State = false;
            }
            else
            {
                ItemTechSet tech = null;
                switch (insId)
                {
                    case nameof(PetClass.Shooter):
                        tech = env.PlayerItemPool.GetTechDataByProType(PetClass.Shooter); break;
                    case nameof(PetClass.Support):
                        tech = env.PlayerItemPool.GetTechDataByProType(PetClass.Support); break;
                    case nameof(PetClass.Tank):
                        tech = env.PlayerItemPool.GetTechDataByProType(PetClass.Tank); break;
                    case nameof(PetClass.Warrior):
                        tech = env.PlayerItemPool.GetTechDataByProType(PetClass.Warrior); break;
                }

                if (tech != null)
                {
                    foreach (var key in tech.m_posItemInfo.Keys)
                    {
                        if (EquipPage_EquipSlotItem.GetEquipPosCanMerge(tech.TechRaceType, key))
                        {
                            res.State = true;
                            break;
                        }
                    }
                }
            }

            return res;
        }

        [RedNotice(RedTreeNodeName.THEWAR_PETLIBBTN_LEAF)]
        public static Result TheWarPetPoolHasEmptySlot(string insId)
        {
            var res = new Result { InstanceId = insId };

            var env = GameDocument.Instance.TheWarManager.Environment;
            if (env != null)
            {
                //先判断是否有多的宠物可以被添加到宠物库
                bool hasPetCanAdd = false;
                var pets = GameDocument.Instance.PetViewManager.FindPetsByType(0);
                foreach (var pet in pets)
                {
                    var petInSlot = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetInfoByIdx(long.Parse(pet.insId));
                    if (petInSlot == null)
                    {
                        hasPetCanAdd = true; break;
                    }
                }
                if (hasPetCanAdd)
                {
                    foreach (var pet in env.PlayerPetPool.GetPetPoolInfo())
                    {
                        if (pet.EnableAdd)
                        {
                            res.State = true; break;
                        }
                    }
                }
            }

            return res;
        }

        [RedNotice(RedTreeNodeName.THEWAR_JOBTILEBTN_LEAF)]
        public static Result TheWarJobTileCanUpLevel(string insId)
        {
            var res = new Result { InstanceId = insId };

            var env = GameDocument.Instance.TheWarManager.Environment;
            if (env != null)
            {
                res.State = env.PlayerJobTileManul.CanUpLevel;
            }

            return res;
        }

        [RedNotice(RedTreeNodeName.CUMUPAY_LEAF)]
        public static Result CumuPayUpdate(string insId)
        {
            foreach (var bonus in GameDocument.Instance.ActivityManager.FirstPayActivity.CumuPayBonusList)
            {
                var state = bonus.ClaimState;
                var remainSec = bonus.GetRemainTimeToClaim().TotalSeconds;
                if (state == 2 && remainSec <= 0)
                {
                    return new Result { InstanceId = insId, State = true };
                }
            }

            return new Result { InstanceId = insId, State = false };
        }

        [RedNotice(RedTreeNodeName.FIRSTPAY_LEAF)]
        public static Result FirstPayUpdate(string insId)
        {
            foreach (var bonus in GameDocument.Instance.ActivityManager.FirstPayActivity.FirstPayBonusList)
            {
                if (bonus.ClaimState == 2 && bonus.GetRemainTimeToClaim().TotalSeconds <= 0)
                {
                    return new Result { InstanceId = insId, State = true };
                }
            }

            return new Result { InstanceId = insId, State = false };
        }

        [RedNotice(RedTreeNodeName.FRIENDMESSAGE_LEAF)]
        public static Result FriendMessageUpdate(string insId)
        {
            string plaeryId = (string)insId;

            var baseinfo = GameDocument.Instance.FriendManager.FindFriendByIdx(plaeryId);
            if (baseinfo != null)
            {
                return new Result { InstanceId = insId, State = baseinfo.isReadMessage == false };
            }
            else
            {
                return new Result { InstanceId = insId, State = false };
            }

        }

        [RedNotice(RedTreeNodeName.DAILYTASK_LEAF)]
        public static Result MissionRedUpdate(string insId)
        {
            var flag = GameDocument.Instance.MissionManager.DailyMissionInfos.FirstOrDefault(s => s.Status == MissionStatusEnum.MseFinished) != null;
            return new Result { InstanceId = insId, State = flag };
        }
        [RedNotice(RedTreeNodeName.ACHIEVEMENT_LEAF)]
        public static Result AchievementRedUpdate(string insId)
        {
            var flag = GameDocument.Instance.MissionManager.TargetMissions.FirstOrDefault(s => s.Status == MissionStatusEnum.MseFinished) != null;
            return new Result { InstanceId = insId, State = flag };
        }

        [RedNotice(RedTreeNodeName.MAILLIST_LEAF)]
        public static Result MailList(string id)
        {
            Mail insMail = GameDocument.Instance.MailManager.mails.FirstOrDefault((it) => it.mailIdx == id);
            if (insMail != null &&
                (insMail.mailStatus == Proto.MailStatusEnum.MseAttachmentReadUnclaimed ||
                                insMail.mailStatus == Proto.MailStatusEnum.MseAttachmentUnRead ||
                                insMail.mailStatus == Proto.MailStatusEnum.MseNoAttachmentUnread))
            {
                return new Result() { State = true, InstanceId = id };
            }

            return new Result()
            {
                State = false,
                InstanceId = id
            };
        }

        [RedNotice(RedTreeNodeName.POINTINSTANCESTAGE_LEAF)]
        public static Result UpdatePointInstanceStage(string insId)
        {
            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PointCopy)==false)
            {
                var plan = GameDocument.Instance.PoinInstanceManager.GetCurrentPlan();
                if (plan.PlanState == Activity.EnumActivityState.Activiting)
                {
                    foreach (var stage in plan.StageList)
                    {
                        if (stage.CfgId.ToString() == insId)
                        {
                            return new Result
                            {
                                InstanceId = insId,
                                State = !stage.IsLocked && stage.TicketCost.IsCostEnough()
                            };
                        }
                    }
                }
            }
            return new Result()
            {
                State = false,
                InstanceId = insId
            };
        }

        [RedNotice(RedTreeNodeName.ENEMYINTRUSION_LEAF)]
        public static Result UpdateEnemyIntrusionActivity(string insId)
        {
            return new Result()
            {
                State = GameDocument.Instance.EnemyIntrusionManager.IsEnable,
                InstanceId = insId
            };
        }

        [RedNotice(RedTreeNodeName.FRIEND_LEAF)]
        public static Result FriendlistRed(string insId)
        {
            foreach (var item in GameDocument.Instance.FriendManager.Friends)
            {
                if (item.SendPoint || item.RecvPoint)
                {
                    return new Result() { State = true };
                }
            }

            return new Result()
            {
                State = false
            };
        }

        [RedNotice(RedTreeNodeName.ARTIFACTENHANCLE_LEAF)]
        public static Result ArtifactEnhancleRed(string insId)
        {
            var res = new Result { InstanceId = insId };
            foreach (var artifact in GameDocument.Instance.ArtifactManager.GetAllArtifact())
            {
                if (!artifact.IsLocked && artifact.Id.ToString() == insId)
                {
                    if (artifact.GetLastEnableLevelUpPoint(out ArtifactObject.EnhancePoint point))
                    {
                        if (point.Config.needplayerlv <= GameDocument.Instance.PlayerManager.PlayerLv)
                        {
                            var needRes = point.Config.upconsume;
                            res.State = ResUtil.EnoughRes(needRes);
                        }
                    }
                    break;
                }
            }

            return res;
        }

        [RedNotice(RedTreeNodeName.ENDLESSARCH_LEAF)]
        public static Result EndlessArchRed(string insId)
        {
            var res = new Result();

            var targetStep = GameDocument.Instance.LimitLessAchiManager.GetFirstStepCanClaim();
            res.State = targetStep != null;

            return res;
        }

        [RedNotice(RedTreeNodeName.ARTIFACTUPSTAR_LEAF)]
        public static Result ArtifactUpStarRed(string insId)
        {
            var res = new Result { InstanceId = insId };
            foreach (var artifact in GameDocument.Instance.ArtifactManager.GetAllArtifact())
            {
                if (artifact.Id.ToString() == insId)
                {
                    if (artifact.StarLimited)
                        res.State = false;
                    else
                    {
                        var cost = ArtifactObject.GetStarUpCostRawData(artifact);
                        res.State = ResUtil.EnoughRes(cost);
                    }

                    break;
                }
            }

            return res;
        }

        /// <summary>
        /// 好友申请
        /// </summary>
        /// <param name="insId"></param>
        /// <returns></returns>
        [RedNotice(RedTreeNodeName.FRIENDAPPLICATION_LEAF)]
        public static Result FriendApplicationlistRed(string insId)
        {
            return new Result()
            {
                State = GameDocument.Instance.FriendManager.Friendsapply.Count > 0
            };
        }



        [RedNotice(RedTreeNodeName.AWARDRED_LEAF)]
        public static Result Awardred(string insID)
        {
            foreach (var it in GameDocument.Instance.PetDelegateManager.AcceptedPetMissionInfo)
            {
                if (it.acceptedPetMissionProto.TimeStamp <= (CommonTools.ServerTime - CommonTools.BaseTime).TotalMilliseconds)
                {
                    return new Result() { State = true };
                }
            }
            return new Result() { State = false };
        }
        [RedNotice(RedTreeNodeName.GOLDRED_LEAF)]
        public static Result GoldRed(string insId)
        {
            return new Result() { State = GameDocument.Instance.ExchangeGoldManager.GetExConsume(false) <= 0 };
        }


        [RedNotice(RedTreeNodeName.PETTREASUREDO_LEAF)]
        public static Result PetTreasureDo(string insId)
        {
            if (GameDocument.Instance.ActivityManager.PetTreasureActivity != null)
            {   //消耗
                var consume = GameDocument.Instance.ActivityManager.PetTreasureActivity.GetConsumeByCount();
                var flag = ResUtil.EnoughRes((int)consume.Type, consume.Id, consume.Num);
                //次数大于0
                return new Result() { State = flag && GameDocument.Instance.ActivityManager.PetTreasureActivity.RemainTimes > 0 };
            }
            else
            {
                return new Result() { State = false };
            }
        }

        [RedNotice(RedTreeNodeName.PETTREASURENEW_LEAF)]
        public static Result PetTreasureNew(string insId)
        {
            return new Result() { State = true };
        }

        [RedNotice(RedTreeNodeName.PETTREASUREGET_LEAF)]
        public static Result PetTreasureGet(string insId)
        {
            if (GameDocument.Instance.ActivityManager.PetTreasureActivity != null)
            {
                var mission = GameDocument.Instance.ActivityManager.PetTreasureActivity.DailyMissionInfos;
                var count = mission.Where(s => s.missionSt != null && s.missionSt.Status == MissionStatusEnum.MseFinished).Count();
                //次数大于0
                return new Result() { State = count > 0 };
            }
            else
            {
                return new Result() { State = false };
            }
        }

        #region 宠物相关
        [RedNotice(RedTreeNodeName.FRAGMENTLIST_LEAF)]
        public static Result Fragmentlist(string insID)
        {
            string id = (string)insID;
            PetDebrisInfo petDebrisInfo = GameDocument.Instance.PetViewManager.GetPetbrisInfo(insID);
            bool s = petDebrisInfo == null ? false : (petDebrisInfo.petDebrisProto.Number >= petDebrisInfo.petDebrisConfig.amount);
            return new Result
            {
                State = petDebrisInfo == null ? false : (s),
                InstanceId = id
            };
        }
        /// <summary>
        /// 宠物能装备符文的数量
        /// </summary>
        static int runeEquipCount = 4;
        static List<PetRuneInfo> residueRune = new List<PetRuneInfo>();//除了自己穿上后剩余的符文
        static Dictionary<int, PetRuneInfo> useRune = new Dictionary<int, PetRuneInfo>();//穿上的符文
        //[RedNotice(RedTreeNodeName.RUNE_LEAF)]
        //public static Result UpdateRuneRedByPet(string insID)
        //{
        //    string str = (string)insID;
        //    string[] arrary = str.Split(Separator);

        //    if (arrary.Length == 2)
        //    {
        //        string petId = arrary[0];
        //        int runeType = int.Parse(arrary[1]);
        //        PetInfo petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petId);
        //        if (petInfo == null)
        //            return new Result { State = false, InstanceId = insID };
        //        if (petInfo.petProto.PetLvl <= 1)
        //            return new Result { State = false, InstanceId = insID };
        //        PetRuneInfo petRuneInfo = PetUtils.PetTools.GetBestRune(petId, runeType, petInfo.petProto.OneKeyEquipType);
        //        if (petRuneInfo != null && petRuneInfo.rune.RunePet != petId)
        //        {
        //            return new Result { State = true, InstanceId = insID };
        //        }
        //    }
        //    else
        //    {
        //        string petId = (string)insID;
        //        PetInfo petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petId);
        //        if (petInfo == null)
        //            return new Result { State = false, InstanceId = insID };
        //        if (petInfo.petProto.PetLvl <= 1)
        //            return new Result { State = false, InstanceId = insID };

        //        int type = petInfo.petProto.OneKeyEquipType;
        //        List<Rune> equipment = PetUtils.PetTools.GetOneKeyEquipment(type, petInfo.petProto.Id);
        //        int count = 0;
        //        for (int i = 0; i < equipment.Count; i++)
        //        {
        //            if (equipment[i].RunePet != petInfo.petProto.Id)
        //            {
        //                count++;
        //            }
        //        }
        //        return new Result { State = count > 0, InstanceId = insID };
        //    }
        //    return new Result { State = false, InstanceId = insID };
        //}
        [RedNotice(RedTreeNodeName.ILLUSTRATIONREWARD_LEAF)]
        public static Result Illustrationreward(string insID)
        {
            var mapManager = GameDocument.Instance.PetMapManager;
            var currentLvlCollect = mapManager.GetCurrentCollectConfig();
            return new Result() { State = GameDocument.Instance.PetMapManager.CollectionPetExps.Count > 0 || currentLvlCollect.upexp <= mapManager.CurExp };
        }
        #endregion

        [RedNotice(RedTreeNodeName.SHOP_LEAF)]
        public static Result ShopRed(string id)
        {
            string[] strs = id.Split('-');
            int shopId = 0;
            int shopShell = 0;
            string shopIdStr;
            if (strs.Length == 2)
            {
                shopIdStr = strs[0];
            }
            else
            {
                shopIdStr = id;
            }
            if (int.TryParse(shopIdStr, out shopId))
            {
                if (shopId == (int)ShopTypeEnum.SteNull)
                    return new Result() { State = false, InstanceId = id };
                bool isLock = shopId == (int)ShopTypeEnum.SteBlackMarket ? CommonTools.FunctionUnLcokStatus((int)ShopTypeEnum.SteBlackMarket, GameDocument.Instance.PlayerManager.FunctionUnlockAnimation) : false;
                return new Result() { State = (GameDocument.Instance.ShopManager.HasFreeShopShell(shopId, shopShell)) && (!isLock), InstanceId = id };
            }
            return new Result() { State = false, InstanceId = id };
        }
        [RedNotice(RedTreeNodeName.FOREIGNAID_LEAF)]
        public static Result PatrolNewPetRed(string id)
        {
            return new Result() { State = GameDocument.Instance.PatrolManager.NewForeignAid };
        }

        [RedNotice(RedTreeNodeName.FEATMISSIONCANCLAIMREWARD_LEAF)]
        public static Result FeatCan(string id)
        {
            int featType = -1;
            int.TryParse(id, out featType);
            FeatInfo featInfo = null;
            GameDocument.Instance.FeatManager.FeatInfoDic.TryGetValue(featType, out featInfo);

            if (featInfo != null)
            {
                for (int i = 0; i < featInfo.FeatBonusList.Count; i++)
                {
                    if (featInfo.ResetTime.TotalSeconds > 0 && featInfo.FeatBonusList[i].State == FeatBonus.EnumState.CanClaim || featInfo.FeatBonusList[i].State == FeatBonus.EnumState.ClaimedBasicButExtraBonusUnClaimed)
                    {
                        return new Result() { State = true, InstanceId = id };
                    }
                }
            }
            return new Result() { State = false, InstanceId = id.ToString() };
        }

        [RedNotice(RedTreeNodeName.PLAYERSKILLINS_LEAF)]
        public static Result PlayerSkill(string id)
        {
            //int skillId = int.Parse(id);
            //var playerManager = GameDocument.Instance.PlayerManager;
            //int skillLvl = playerManager.GetSkillLvl(skillId);
            //var cfg = playerManager.GetPlayerSkillConfig(skillId, skillLvl);
            //int maxLvl = GameDocument.Instance.PetViewManager.GetSkillMaxLvl(skillId);
            //bool isMax = skillLvl >= maxLvl;
            //bool isTrue = false;
            //if (!isMax)
            //{
            //    var nextCfg = playerManager.GetPlayerSkillConfig(skillId, skillLvl + 1);
            //    if (nextCfg.playerlv <= playerManager.PlayerLv)
            //    {
            //        isTrue = ResUtil.EnoughRes(nextCfg.upconsume);
            //    }
            //}

            return new Result() { State = false, InstanceId = id };
        }
        static List<PetAdvanceResources> hasChoes = new List<PetAdvanceResources>();



        [RedNotice(RedTreeNodeName.LUCKRICHMANROOT_LEAF)]
        public static Result LuckRichManRoot(string id)
        {
            var result = new Result();
            result.State = GameDocument.Instance.LuckRichManManager.IsMainRedPoint();
            result.InstanceId = id;
            return result;
        }
        [RedNotice(RedTreeNodeName.TRANINGHELPPET_LEAF)]
        public static Result TraningNewPetRed(string id)
        {
            return new Result() { State = GameDocument.Instance.TrainingManager.IsNewPetRedPoint() };
        }
        #region 图鉴
        [RedNotice(RedTreeNodeName.PETMAP_LEAF)]
        public static Result UpdatePetMapRed(string id)
        {
            return new Result() { State = GameDocument.Instance.PetMapManager.CollectionPetExps.Count > 0 };
        }
        [RedNotice(RedTreeNodeName.LINKMAP_LEAF)]
        public static Result UpdateLinkRed(string id)
        {
            return new Result() { State = GameDocument.Instance.PetMapManager.LinkExps.Count > 0 };
        }
        [RedNotice(RedTreeNodeName.ARTIFACTMAP_LEAF)]
        public static Result UpdateArtifactRed(string id)
        {
            return new Result() { State = GameDocument.Instance.PetMapManager.ArtifactExps.Count > 0 };
        }
        #endregion

        #region 擂台赛相关
        [RedNotice(RedTreeNodeName.CROSSARENAHONOR_LEAF)]
        public static Result CrossArenaHonor(string id)
        {
            return new Result() { State = GameDocument.Instance.CrossArenaHonorManager.CanGetAwardCount > 0 };
        }
        #endregion
        public struct Result
        {
            public bool State;
            public string InstanceId;
        }


    }

    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public class RedNoticeAttribute : Attribute
    {
        public string NodeName { get; }

        public RedNoticeAttribute(string nodeName)
        {
            NodeName = nodeName;
        }
    }

}
