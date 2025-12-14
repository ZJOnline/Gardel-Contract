using ETModel;
using ETModel.Proto;
using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public sealed class BattleCommandExecuter
    {
        private readonly MistBattleEnvironment m_env;

        public BattleCommandExecuter(MistBattleEnvironment env)
        {
            m_env = env;
        }

        public void OnReceivedBattleCommand(SC_BattleCmd msg)
        {
            foreach (var cmd in msg.CMDList)
            {
                switch (cmd.CMDType)
                {
                    case MistBattleCmdEnum.MbcPropertyChange:
                        ExecuteCommand<CMD_PropertyChange>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcSnapShotList:
                        ExecuteCommand<CMD_SnapShotList>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcAddObj:
                        ExecuteCommand<CMD_AddObj>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcRemoveObj:
                        ExecuteCommand<CMD_RemoveObj>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcChangePos:
                        ExecuteCommand<CMD_PositionChange>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcBlink:
                        ExecuteCommand<CMD_Blink>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcUpdateItemSkill:
                        ExecuteCommand<CMD_ItemSkillChanged>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcAddBuff:
                        ExecuteCommand<CMD_AddBuff>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcRemoveBuff:
                        ExecuteCommand<CMD_RemoveBuff>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcUpdateBuff:
                        ExecuteCommand<CMD_UpdateBuff>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcBroadcastTips:
                        ExecuteCommand<CMD_BroadcastTips>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcEmoji:
                        ExecuteCommand<CMD_Emoji>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcMovePath:
                        ExecuteCommand<CMD_MovePath>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcShowBossTime:
                        ExecuteCommand<CMD_BOSSTime>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcFlickAway:
                        ExecuteCommand<CMD_Spring>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcTreasureBagTakeIn:
                        ExecuteCommand<CMD_TakeInTreasureBag>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcUseItem:
                        ExecuteCommand<CMD_UseItem>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcOpenDoor:
                        ExecuteCommand<CMD_OpenPortralDialog>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcClock:
                        ExecuteCommand<CMD_Clock>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcTriggerEffect:
                        ExecuteCommand<CMD_TriggerEffect>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcUpdateComplexProperty:
                        ExecuteCommand<CMD_UpdateComplexProperty>(cmd.CMDContent, m_env); break;
                    case MistBattleCmdEnum.MbcExplodeReward:
                        ExecuteCommand<CMD_BeatMonsterDropReward>(cmd.CMDContent, m_env); break;
                }
            }
        }

        public void ExecuteCommand<CMD>(ByteString cmdBytes, MistBattleEnvironment env)
            where CMD : IBattleCommandBase, new()
        {
            var cmdObj = new CMD().Parse(cmdBytes, env);
            cmdObj.Execute();

#if DEBUG_MISTBATTLE
            try
            {
                var logStr = cmdObj.ToLog();
                if (!string.IsNullOrWhiteSpace(logStr))
                    Debug.Log("<color=#22f2a4>[MIST]" + cmdObj.ToLog() + "</color>");
            }
            catch
            {

            }
#endif
        }
    }

    public interface IBattleCommandBase
    {
        void Execute();

        IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env);

        string ToLog();
    }
}
