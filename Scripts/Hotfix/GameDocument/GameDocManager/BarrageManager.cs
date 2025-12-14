/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/3 11:07:39
* 文件名：BarrageManager
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    /// <summary>
    /// 弹幕manager
    /// </summary>
    public class BarrageManager : GameDocManagerBase
    {
        protected override void OnInit()
        {

        }
        public override void Reset()
        {

        }
        public async ETTask<List<BarrageMsgData>> ClaimBarrageInfo(EnumFunction function, int moduleId)
        {
            List<BarrageMsgData> barrageMsgDatas = new List<BarrageMsgData>();
            var response = await MessageSendHelper.CsClaimbarrageinfo(new CS_ClaimBarrageInfo() { Function = function, ModuleId = moduleId });
            for (int i = 0; i < response.PlayerIdx.count; i++)
            {
                barrageMsgDatas.Add(new BarrageMsgData(response.Barrage[i],response.PlayerIdx[i]==GameDoc.PlayerManager.PlayerId));
            }
            return barrageMsgDatas;
        }

        public async void Sendbarrage(EnumFunction function, int moduleId, string message, Action action)
        {
            var response = await MessageSendHelper.CsAddbarrage(new CS_AddBarrage() { Function = function, ModuleId = moduleId, Msg = message });
            if (response.Code.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Code.RetCode_, response.Code.Params);
            }
        }

        public void JoinWatchBarrage(EnumFunction function, int moduleId)
        {
            MessageSendHelper.CsAddjoinwatchbarrage(new CS_AddJoinWatchBarrage() { Function = function, ModuleId = moduleId }, SessionType.GameServer, true);
        }

        public void LeaveWatchBarrage(EnumFunction function, int moduleId)
        {
            MessageSendHelper.CsLeavewatchbarrage(new CS_LeaveWatchBarrage() { Function = function, ModuleId = moduleId }, SessionType.GameServer, true);
        }

        void OnReciveBarrageMsg(int talkType, int id, string msg, bool isSelf)
        {
            switch (talkType)
            {
                case 1://文字
                       //根据配置传送配置id
                    if (string.IsNullOrEmpty(msg))
                    {
                        EventManager.Dispatch(HotfixEventId.BarrageMsgReceived, new BarrageMsgData(GameDoc.StrLib[id], isSelf));
                    }
                    else
                    {//直接发送文字
                        EventManager.Dispatch(HotfixEventId.BarrageMsgReceived, new BarrageMsgData(msg, isSelf));
                    }
                    break;
                case 2://表情
                    EventManager.Dispatch(HotfixEventId.BarrageExpressionMsgReceived, new BarrageExpressionData(msg, isSelf));
                    break;
                default:
                    break;
            }

        }
        [MessageHandler(MessageId.SC_BattleBulletChaPush)]
        void OnSC_BattleBulletChaPush(SC_BattleBulletChaPush notify)
        {
            OnReciveBarrageMsg(notify.TalkType, notify.TalkFixedId, notify.TalkFree, notify.PlayerIdx == GameDoc.PlayerManager.PlayerId);
        }

        [MessageHandler(MessageId.SC_UpdateBarrage)]
        void OnSC_UpdateBarrage(SC_UpdateBarrage notify)
        {
            for (int i = 0; i < notify.PlayerIdx.count; i++)
            {
                OnReciveBarrageMsg(1, 0, notify.Barrage[i], notify.PlayerIdx[i]== GameDoc.PlayerManager.PlayerId);
            }
        }
    }
}