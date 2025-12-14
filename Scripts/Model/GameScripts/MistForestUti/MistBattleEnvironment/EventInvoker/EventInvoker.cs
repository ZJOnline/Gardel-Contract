using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETModel.Proto;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnityEngine;

namespace GameClass
{
    public class EventInvoker
    {
        private readonly MistBattleEnvironment m_env;
        private bool virtualServer => m_env.ConnectVirtualServer;

        public EventInvoker(MistBattleEnvironment env)
        {
            m_env = env;
        }

        Event_SendSnapShot _cacheSendSnapShot;
        /// <summary>
        /// 发送状态快照
        /// </summary>
        /// <param name="snapShotData"></param>
        public void SendSnapShot(UnitSnapShot snapShotData)
        {
            if (_cacheSendSnapShot == null) _cacheSendSnapShot = new Event_SendSnapShot();
            _cacheSendSnapShot.SnapShot = snapShotData;
            sendEvent(ClientEventEnum.CetSendSnapShot, _cacheSendSnapShot);
        }


        Event_ChangeAttackMode _cacheChangeAttackMode;
        /// <summary>
        /// 发起请求改变玩家攻击模式
        /// </summary>
        /// <param name="playerUnit"></param>
        /// <param name="mode"></param>
        public void RequestChangeAttackState(PlayerUnit playerUnit, MistAttackModeEnum mode, bool forceChange = false)
        {
            if (playerUnit.AttackMode == mode) return;

            if (playerUnit.IsInSafeRegion)
            {
                MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedSwitchModeInSafeRegion);
                return;
            }

            if (!forceChange)
            {
                if (playerUnit.AttackMode == MistAttackModeEnum.EameAttack && !playerUnit.EnableCancelAttack)
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.NotAllowedCancelAttackMode);
                    return;
                }
            }

            if (_cacheChangeAttackMode == null) _cacheChangeAttackMode = new Event_ChangeAttackMode();

            _cacheChangeAttackMode.NewMode = mode;
            _cacheChangeAttackMode.TargetId = playerUnit.UnitId;
            sendEvent(ClientEventEnum.CetChangeAttackMode, _cacheChangeAttackMode);
        }

        Event_BackToSafeRegion _cachebackToSafeRegion;
        public void RequestBackToSafeRegion(PlayerUnit playerUnit)
        {
            if (_cachebackToSafeRegion == null) _cachebackToSafeRegion = new Event_BackToSafeRegion();

            sendEvent(ClientEventEnum.CetBackToSafeRegion, _cachebackToSafeRegion);
            playerUnit.AbortMove(MistMoveAbortReason.Recall);
        }

        Event_TouchTarget _cacheTouchTarget;
        /// <summary>
        /// 发送碰撞事件,toucherId和targetId指UnitId
        /// </summary>
        /// <param name="toucherId"></param>
        /// <param name="targetId"></param>
        public void SendTouchTarget(long toucherId, long targetId)
        {
            if (_cacheTouchTarget == null) _cacheTouchTarget = new Event_TouchTarget();

            _cacheTouchTarget.ToucherId = toucherId;
            _cacheTouchTarget.TargetId = targetId;
            sendEvent(ClientEventEnum.CetTouchTarget, _cacheTouchTarget);
        }

        Event_AbsorbTreasureBag _cacheAbsorbTreasureBag;
        public void SendAbsorbTreasureBag(long toucherId, List<long> targetIds)
        {
            if (_cacheAbsorbTreasureBag == null)
            {
                _cacheAbsorbTreasureBag = new Event_AbsorbTreasureBag();
            }
            _cacheAbsorbTreasureBag.AbsorbBagId.Clear();
            _cacheAbsorbTreasureBag.AbsorbBagId.AddRange(targetIds);
            _cacheAbsorbTreasureBag.TakerId = toucherId;
            sendEvent(ClientEventEnum.CetAbsorbTreasureBag, _cacheAbsorbTreasureBag);
        }

        Event_CastItemSkill _cacheCastItemSkill;
        /// <summary>
        /// 释放道具
        /// </summary>
        /// <param name="casterId"></param>
        /// <param name="itemIndex"></param>
        public void CastItemSkill(long casterId, int itemIndex)
        {
            if (_cacheCastItemSkill == null)
            {
                _cacheCastItemSkill = new Event_CastItemSkill();
            }
            _cacheCastItemSkill.CasterId = casterId;
            _cacheCastItemSkill.Index = itemIndex;
            sendEvent(ClientEventEnum.CetCastItemSkill, _cacheCastItemSkill);
        }
        Event_ResponseCalling _cacheResponseCalling;
        public void SendCallingResponse(long callingId, bool isAccept)
        {
            if (_cacheResponseCalling == null)
            {
                _cacheResponseCalling = new Event_ResponseCalling();
            }
            _cacheResponseCalling.AcceptCalling = isAccept;
            _cacheResponseCalling.CallerId = callingId;
            sendEvent(ClientEventEnum.CetResponseCalling, _cacheResponseCalling);
        }

        Event_SendEmoji _cacheSendEmoji;
        /// <summary>
        /// 发送emoji表情
        /// </summary>
        /// <param name="senderId"></param>
        /// <param name="emojiRes"></param>
        public void SendEmoji(long senderId, int emojiId)
        {
            if (_cacheSendEmoji == null)
            {
                _cacheSendEmoji = new Event_SendEmoji();
            }
            _cacheSendEmoji.SenderId = senderId;
            _cacheSendEmoji.EmojiId = emojiId;
            sendEvent(ClientEventEnum.CetSendEmoji, _cacheSendEmoji);
        }

        /// <summary>
        /// 清除正在打开的区域宝箱id
        /// </summary>
        Event_ClearOpeningAreaBoxId _cacheClearOpeningAreaBoxId;
        public void ClearOpeningAreaBoxId(long areaBoxUnitId)
        {
            if (_cacheClearOpeningAreaBoxId == null)
            {
                _cacheClearOpeningAreaBoxId = new Event_ClearOpeningAreaBoxId();
            }
            _cacheClearOpeningAreaBoxId.TargetId = areaBoxUnitId;
            sendEvent(ClientEventEnum.CetClearOpeningAreaBoxId, _cacheClearOpeningAreaBoxId);
        }

        /// <summary>
        /// 发送选择的区域宝箱奖励索引
        /// </summary>
        Event_ChooseAreaRewardIndex _cacheChooseAreaRewardIndex;
        public void ChooseAreaRewardIndex(long areaBoxUnitId, List<int> chooseIndex)
        {
            if (_cacheChooseAreaRewardIndex == null)
            {
                _cacheChooseAreaRewardIndex = new Event_ChooseAreaRewardIndex();
            }
            _cacheChooseAreaRewardIndex.TargetId = areaBoxUnitId;
            _cacheChooseAreaRewardIndex.ChooseIndex = new RepeatedField<int>();
            foreach (var index in chooseIndex)
            {
                _cacheChooseAreaRewardIndex.ChooseIndex.Add(index);
            }
            sendEvent(ClientEventEnum.CetChooseAreaRewardIndex, _cacheChooseAreaRewardIndex);
        }

        /// <summary>
        /// 召唤隐藏魔物
        /// </summary>
        Event_SummonHiddenEvil _cacheSummonHiddenEvil;
        public void SummonHiddenEvil()
        {
            if (_cacheSummonHiddenEvil == null)
            {
                _cacheSummonHiddenEvil = new Event_SummonHiddenEvil();
            }
            sendEvent(ClientEventEnum.CetSummonHiddenEvil, _cacheSummonHiddenEvil);
        }

        /// <summary>
        /// 挑战隐藏魔物
        /// </summary>
        Event_EnterHiddenEvilBattle _cacheEnterHiddenEvilBattle;
        public void EnterHiddenEvilBattle()
        {
            if (_cacheEnterHiddenEvilBattle == null)
            {
                _cacheEnterHiddenEvilBattle = new Event_EnterHiddenEvilBattle();
            }
            sendEvent(ClientEventEnum.CetEnterHiddenEvilBattle, _cacheEnterHiddenEvilBattle);
        }

        /// <summary>
        /// 点击触发绿洲效果
        /// </summary>
        Event_ClickOasis _cacheClickOasis;
        public void ClickOasis(long targetId)
        {
            if (_cacheClickOasis == null)
            {
                _cacheClickOasis = new Event_ClickOasis();
            }
            _cacheClickOasis.TargetId = targetId;
            sendEvent(ClientEventEnum.CetClickOasis, _cacheClickOasis);
        }

        Event_SubmitJewellery _cacheSubmitJewellery;
        public void SubmitJewellery(long targetId, int jewelleryRewardId)
        {
            if (_cacheSubmitJewellery == null)
            {
                _cacheSubmitJewellery = new Event_SubmitJewellery();
            }
            _cacheSubmitJewellery.TargetId = targetId;
            _cacheSubmitJewellery.JewelleryRewardId = jewelleryRewardId;
            sendEvent(ClientEventEnum.CetSubmitJewellery, _cacheSubmitJewellery);
        }

        Event_RequestToClosedArea _cacheRequestToClosedArea;
        public void RequestToClosedArea(long targetId)
        {
            if (_cacheRequestToClosedArea == null)
            {
                _cacheRequestToClosedArea = new Event_RequestToClosedArea();
            }
            _cacheRequestToClosedArea.TargetId = targetId;
            sendEvent(ClientEventEnum.CetRequestToClosedArea, _cacheRequestToClosedArea);
        }

        Event_StartBusinessManGame _cacheStartBusinessManGame;
        public void StartBusinessManGame(long targetId)
        {
            if (_cacheStartBusinessManGame == null)
            {
                _cacheStartBusinessManGame = new Event_StartBusinessManGame();
            }
            _cacheStartBusinessManGame.TargetId = targetId;
            sendEvent(ClientEventEnum.CetStartBusinessManGame, _cacheStartBusinessManGame);
        }


        Event_ChooseBusinessManResult _cacheChooseBusinessManResult;
        public void ChooseBusinessManResult(long targetId, int result)
        {
            if (_cacheChooseBusinessManResult == null)
            {
                _cacheChooseBusinessManResult = new Event_ChooseBusinessManResult();
            }
            _cacheChooseBusinessManResult.TargetId = targetId;
            _cacheChooseBusinessManResult.Result = result;
            sendEvent(ClientEventEnum.CetChooseBusinessManResult, _cacheChooseBusinessManResult);
        }

        Event_ClaimBusinessManReward _cacheClaimBusinessManReward;
        public void ClaimBusinessManReward(long targetId)
        {
            if (_cacheClaimBusinessManReward == null)
            {
                _cacheClaimBusinessManReward = new Event_ClaimBusinessManReward();
            }
            _cacheClaimBusinessManReward.TargetId = targetId;
            sendEvent(ClientEventEnum.CetClaimBusinessManReward, _cacheClaimBusinessManReward);
        }

        Event_ChangeMagicLightState _cacheChangeMagicLightState;
        public void ChangeMagicLightState(long targetId, int changeIndex)
        {
            if (_cacheChangeMagicLightState == null)
            {
                _cacheChangeMagicLightState = new Event_ChangeMagicLightState();
            }
            _cacheChangeMagicLightState.TargetId = targetId;
            _cacheChangeMagicLightState.ChangeIndex = changeIndex;
            sendEvent(ClientEventEnum.CetChangeMagicLightState, _cacheChangeMagicLightState);
        }

        Event_OpenMazeDoor _cacheOpenMazeDoor;
        public void OpenMazeDoor(long targetId, int needRewardId)
        {
            if (_cacheOpenMazeDoor == null)
            {
                _cacheOpenMazeDoor = new Event_OpenMazeDoor();
            }
            _cacheOpenMazeDoor.TargetId = targetId;
            _cacheOpenMazeDoor.NeedRewardId = needRewardId;
            sendEvent(ClientEventEnum.CetOpenMazeDoor, _cacheOpenMazeDoor);
        }

        Event_OpenFateDoor _cacheOpenFateDoor;
        public void OpenFateDoor(long targetId)
        {
            if (_cacheOpenFateDoor == null)
            {
                _cacheOpenFateDoor = new Event_OpenFateDoor();
            }
            _cacheOpenFateDoor.TargetId = targetId;
            sendEvent(ClientEventEnum.CetOpenFateDoor, _cacheOpenFateDoor);
        }

        CS_ClientEventInvoke _cacheClientEventInvoke;
        void sendEvent(ClientEventEnum eventType, IMessage eventContent)
        {
#if DEBUG_MISTBATTLE
            if (eventType != ClientEventEnum.CetSendSnapShot)
            {
                Debug.Log($"<color=#22f2a4>[MIST]发送事件消息:{eventType},Content:{ETModel.Dumper.DumpAsString(eventContent)}</color>");
            }
#endif
            if (virtualServer)
            {
                m_env.VirtualServer.HandleEvent(eventContent);
                return;
            }

            if (_cacheClientEventInvoke == null)
                _cacheClientEventInvoke = new CS_ClientEventInvoke();

            _cacheClientEventInvoke.EventType = eventType;
            _cacheClientEventInvoke.EventData = eventContent.ToByteString();

            MessageSendHelper.Send(_cacheClientEventInvoke);
        }
    }
}
