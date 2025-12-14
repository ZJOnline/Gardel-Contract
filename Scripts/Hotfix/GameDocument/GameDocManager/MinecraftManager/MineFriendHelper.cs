using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class MineFriendHelper
    {
        /// <summary> 好友助阵队伍枚举 </summary>
        public static readonly TeamNumEnum FRIENDTEAM_ENUM = TeamNumEnum.TneFriendHelp;
        /// <summary> 好友助阵队列槽位数量 </summary>
        public static readonly int FORMSLOT_COUNT = 5;
        /// <summary> 好友助阵列表更新CD </summary>
        public static readonly int FRIENDFORM_UPDATE_CD = 10;

        /// <summary> 可选宠物列表 </summary>
        public List<PetCommonData> SelectablePetList => GameDocument.Instance.PetViewManager.PetLvlSortList;
        /// <summary> 指示助阵队列是否可编辑 </summary>
        public bool EnableEdit => !GameDocument.Instance.PrepareWarManager.HelpTeamInfo.IsLock;

        /// <summary> 指示是否正在使用好友的助阵阵容 </summary>
        public bool IsUsingForm => UsingFormData != null;
        /// <summary> 当IsUsingForm为true时,表示该状态的结束时间 </summary>
        public float RemainUsingFormTime { get; private set; }
        /// <summary> 当前玩家正在使用的助阵队伍配置数据 </summary>
        public MineFriendHelpFormData UsingFormData { get; private set; }
        /// <summary> 已发送的助阵申请请求(PlayerId) </summary>
        List<long> m_applyingFormList = new List<long>();
        /// <summary> 待处理的助阵申请请求(PlayerId) </summary>
        List<long> m_pendingApplyingRequestList = new List<long>();



        List<MineFriendHelpFormData> m_friendHelpFormList_Cache = new List<MineFriendHelpFormData>();

        private List<FriendFormRequestData> m_requestData = new List<FriendFormRequestData>();

        public MineFriendHelper()
        {
            MessageDispatcher.AddListener(MessageId.SC_CurrentFriendHelpInfo, OnCurrentUsingFormUpdate);
            MessageDispatcher.AddListener(MessageId.SC_ApplyingFriendHelpList, OnApplyingFormListUpdate);
            MessageDispatcher.AddListener(MessageId.SC_AppliedFriendHelpList, OnPendingApplyingRequestListUpdate);
            MessageDispatcher.AddListener(MessageId.SC_ApplyFriendHelpRet, OnRequestHandled);
        }

        /// <summary> 获取个人助阵列表宠物数据(为空则为NULL),数量为FORMSLOT_COUNT变量的值 </summary>
        /// <returns></returns>
        public PetInfo[] GetSelfFriendForm()
        {
            var formSlots = new PetInfo[FORMSLOT_COUNT];
            foreach (var petMap in GameDocument.Instance.PrepareWarManager.HelpTeamInfo.PetMap)
            {
                //服务器的Position是一个枚举值(有效枚举从1开始,0占位)
                //为了将Position组织成数组的数据结构,我不得不-1,如果枚举的值改了,我这里就Bug了!
                int slotIndex = petMap.Position - 1;
                if (slotIndex < FORMSLOT_COUNT)//只处理在定义的槽位数量范围内的宠物数据
                {
                    formSlots[slotIndex] = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petMap.PetIdx);
                }
            }
            return formSlots;
        }

        public void Update()
        {
            if (RemainUsingFormTime > 0)
            {
                RemainUsingFormTime -= Time.deltaTime;
                if (RemainUsingFormTime < 0) RemainUsingFormTime = 0;
            }
        }

        public void Reset()
        {
            RemainUsingFormTime = 0;
            UsingFormData = null;
            m_applyingFormList.Clear();
            m_pendingApplyingRequestList.Clear();
            m_friendHelpFormList_Cache.Clear();
            m_requestData.Clear();
        }

        /// <summary> 设置指定宠物上阵 </summary>
        /// <param name="slotIndex"></param>
        /// <returns></returns>
        public async ETTask SetPet(PetInfo[] petUpdateInfo)
        {
            RepeatedField<PositionPetMap> petMap = new RepeatedField<PositionPetMap>();
            for (int i = 0; i < petUpdateInfo.Length; i++)
            {
                if (petUpdateInfo[i] != null)
                {
                    petMap.Add(new PositionPetMap { PetIdx = petUpdateInfo[i].petProto.Id, Position = (TeamPetPositionEnum)(i + 1) });
                }
            }
            await GameDocument.Instance.PrepareWarManager.SetTeamInfoPet(FRIENDTEAM_ENUM, petMap, new RepeatedField<SkillMap>());
        }

        /// <summary>
        /// 判断指定的好友助阵阵容是否已在申请中
        /// </summary>
        /// <param name="friendHelpForm"></param>
        /// <returns></returns>
        public bool IsApplying(MineFriendHelpFormData friendHelpForm)
        {
            return m_applyingFormList.Contains(friendHelpForm.FriendPlayerId);
        }


        /// <summary> 获取自身助阵队伍战斗力 </summary>
        /// <returns></returns>
        public int GetSelfBattlePower()
        {
            float res = 0;
            foreach (var pet in GetSelfFriendForm())
            {
                if (pet != null)
                    res += (pet.Ability.ToRealAbilityNumber());
            }

            return (int)res;
        }

        private float m_lastUpdateTime = -FRIENDFORM_UPDATE_CD;
        /// <summary> 获取所有好友的助阵阵容列表 </summary>
        /// <returns></returns>
        public async ETTask<List<MineFriendHelpFormData>> GetFriendHelperForm()
        {
            if (Time.time - m_lastUpdateTime >= FRIENDFORM_UPDATE_CD)
            {
                m_lastUpdateTime = Time.time;
                var response = await MessageSendHelper.CsAllfriendhelplist(new CS_AllFriendHelpList());
                m_friendHelpFormList_Cache.Clear();
                foreach (var info in response.FriendHelpList)
                {
                    m_friendHelpFormList_Cache.Add(new MineFriendHelpFormData(info));
                }
            }

            return m_friendHelpFormList_Cache;
        }


        private void OnRequestHandled(object obj)
        {
            if (obj is SC_ApplyFriendHelpRet msg)
            {
                long handlerId = long.Parse(msg.FriendIdx);
                foreach (var request in m_requestData)
                {
                    if (request.Handler == handlerId)
                    {
                        switch (msg.RetCode.RetCode_)
                        {
                            case RetCodeEnum.RceSuccess:
                                request.State = FriendFormRequestData.RequestState.Accept;
                                break;
                            case RetCodeEnum.RceMineFightFriendRefused:
                                request.State = FriendFormRequestData.RequestState.Refuse;
                                break;
                            case RetCodeEnum.RceMineFightFriendPetFormLocked:
                                request.State = FriendFormRequestData.RequestState.Occupied;
                                TipsView.ShowTipsView(msg.RetCode.RetCode_);
                                break;
                        }
                    }
                }
            }
        }

        private void OnPendingApplyingRequestListUpdate(object obj)
        {
            if (obj is SC_AppliedFriendHelpList msg)
            {
                switch (msg.OperateType)
                {
                    case 0://全量
                        m_pendingApplyingRequestList.Clear();
                        foreach (var info in msg.AppliedFriendInfo)
                        {
                            long requesterId = long.Parse(info.FriendIdx);
                            m_pendingApplyingRequestList.Add(requesterId);
                            var request = new FriendFormRequestData
                            {
                                Handler = GameDocument.Instance.PlayerManager.PlayerIdInLong,
                                Requester = requesterId,
                                State = FriendFormRequestData.RequestState.Idle
                            };
                            m_requestData.Add(request);
                            SendRequestChatMessage(request);
                        }
                        break;
                    case 1://增量
                        foreach (var info in msg.AppliedFriendInfo)
                        {
                            long requesterId = long.Parse(info.FriendIdx);
                            m_pendingApplyingRequestList.Add(requesterId);
                            var request = new FriendFormRequestData
                            {
                                Handler = GameDocument.Instance.PlayerManager.PlayerIdInLong,
                                Requester = requesterId,
                                State = FriendFormRequestData.RequestState.Idle
                            };
                            m_requestData.Add(request);
                            SendRequestChatMessage(request);
                        }
                        break;
                    case 2://减量
                        foreach (var info in msg.AppliedFriendInfo)
                        {
                            m_pendingApplyingRequestList.Remove(long.Parse(info.FriendIdx));
                        }
                        break;
                }
            }
        }

        private void OnApplyingFormListUpdate(object obj)
        {
            if (obj is SC_ApplyingFriendHelpList msg)
            {
                switch (msg.OperateType)
                {
                    case 0://全量
                        m_applyingFormList.Clear();
                        foreach (var info in msg.ApplyingFriendInfo)
                        {
                            var targetId = long.Parse(info.FriendIdx);
                            m_applyingFormList.Add(targetId);
                            var newRequest = new FriendFormRequestData
                            {
                                Handler = targetId,
                                Requester = GameDocument.Instance.PlayerManager.PlayerIdInLong,
                                State = FriendFormRequestData.RequestState.Idle
                            };
                            m_requestData.Add(newRequest);
                            SendRequestChatMessage(newRequest);
                        }
                        break;
                    case 1://增量
                        foreach (var info in msg.ApplyingFriendInfo)
                        {
                            var targetId = long.Parse(info.FriendIdx);
                            m_applyingFormList.Add(targetId);
                            var newRequest = new FriendFormRequestData
                            {
                                Handler = targetId,
                                Requester = GameDocument.Instance.PlayerManager.PlayerIdInLong,
                                State = FriendFormRequestData.RequestState.Idle
                            };
                            m_requestData.Add(newRequest);
                            SendRequestChatMessage(newRequest);
                        }
                        break;
                    case 2://减量
                        foreach (var info in msg.ApplyingFriendInfo)
                        {
                            var targetId = long.Parse(info.FriendIdx);
                            m_applyingFormList.Remove(targetId);
                        }
                        break;
                }
            }
        }

        private void OnCurrentUsingFormUpdate(object obj)
        {
            if (obj is SC_CurrentFriendHelpInfo msg)
            {
                if (msg.FriendHelpData == null)
                    UsingFormData = null;
                else
                {
                    var temp = CommonTools.BaseTime.AddMilliseconds(msg.ExpireTime);
                    var time = temp - CommonTools.ServerTime;
                    RemainUsingFormTime = (int)time.TotalSeconds;
                    UsingFormData = new MineFriendHelpFormData(msg.FriendHelpData);
                }
            }
        }

        private void SendRequestChatMessage(FriendFormRequestData requestData)
        {
            GameDocument.Instance.ChatManager.InsertFriendHelperRequestMessage(requestData);
        }
    }
}
