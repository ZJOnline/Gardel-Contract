using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ETHotfix
{
    public enum EnumNbGuideTriggerEvent
    {
        [EnumLabel("宠物战斗:卡牌放置命令触发")]
        DropPetDown,
        [EnumLabel("宠物战斗:施放玩家技能成功")]
        CastPlayerSkillSuccess,
        [EnumLabel("宠物战斗:战斗开始(3秒倒计时后)")]
        PetFightStart,
        [EnumLabel("宠物战斗:创建出任意新单位")]
        PetCreateNewObject,
        [EnumLabel("合成一次宠物")]
        PetComposite,
        [EnumLabel("保存一次备战")]
        TeamConfigSaved,
        [EnumLabel("主线剧情:通关关卡 (新关卡UI特效播放完毕后)")]
        MainlineStageClear,
        [EnumLabel("宠物战斗：敌方宠物释放终结技")]
        PetFightEnemyCastUltimateSkill,
        [EnumLabel("宠物战斗: 本地战斗逻辑胜利")]
        PetFightBattleWin,
        [EnumLabel("主线剧情:通关关卡 (逻辑上)")]
        MainlineStageClearAtLogic,
        [EnumLabel("主线剧情:关卡失败(逻辑上)")]
        MainlineStageFailedAtLogic,
        [EnumLabel("第一次进入远征地图触发")]
        FirstEnterTheWarMap,
        [EnumLabel("一次远征战斗胜利")]
        WinBattleAtTheWar,
        [EnumLabel("登录后到主界面时触发")]
        LoginToMainView,
        [EnumLabel("进入虚拟战斗")]
        EnterVirtualFight,
        [EnumLabel("进入迷雾森林对话框玩家拒绝")]
        UserRefusedMistAskEnter,
        [EnumLabel("己方宠物上阵事件")]
        SelfPetCardOnBattle,
        [EnumLabel("完成任意迷雾森林新手任务")]
        FinishAnyMistNBTask,
        [EnumLabel("等待接收迷雾森林新手任务")]
        WaitAcceptMistNBTask,
        [EnumLabel("显示迷雾森林新手任务npc动态按钮")]
        ShowMistNewbieNpcDynamicBtn,
        [EnumLabel("主线获得神器碎片")]
        GetArtifactFragments,
        [EnumLabel("主线挂机奖励界面更新")]
        OnHookRewardViewUpdate,
        [EnumLabel("四个漫画播放完成")]
        OnComicsPlayComplet,
    }

    public static class NewbeeEventDispatcher
    {
        static Dictionary<EnumNbGuideTriggerEvent, List<Action>> _registEventCallbackActionDict = new Dictionary<EnumNbGuideTriggerEvent, List<Action>>();

        static bool s_enable;
        public static bool Enable
        {
            get
            {
                return s_enable;
            }
            set
            {
                if (s_enable == value) return;

                s_enable = value;
                EventListenerControl(s_enable);
            }
        }

        static void EventListenerControl(bool enable)
        {
            Debug.Log(enable ? "启用新手引导事件监听" : "关闭新手引导事件监听");
            foreach (EnumNbGuideTriggerEvent eventValue in Enum.GetValues(typeof(EnumNbGuideTriggerEvent)))
            {
                switch (eventValue)
                {
                    case EnumNbGuideTriggerEvent.CastPlayerSkillSuccess:
                        RegistOrUnegistEvent(enable, eventValue, EventId.SendUsePlayerSkillCMD);
                        break;
                    case EnumNbGuideTriggerEvent.DropPetDown:
                        RegistOrUnegistEvent(enable, eventValue, EventId.SendDropPetCMD);
                        break;
                    case EnumNbGuideTriggerEvent.PetFightStart:
                        RegistOrUnegistEvent(enable, eventValue, EventId.FightRun);
                        break;
                    case EnumNbGuideTriggerEvent.PetCreateNewObject:
                        RegistOrUnegistEvent(enable, eventValue, EventId.CreateFightObject);
                        break;
                    case EnumNbGuideTriggerEvent.PetComposite:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.PetComposite);
                        break;
                    case EnumNbGuideTriggerEvent.TeamConfigSaved:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.TeamConfigSaved);
                        break;
                    case EnumNbGuideTriggerEvent.MainlineStageClear:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.MainlineStageClearByUI);
                        break;
                    case EnumNbGuideTriggerEvent.PetFightEnemyCastUltimateSkill:
                        RegistOrUnegistEvent(enable, eventValue, EventId.EnemyCastUltimateSkill);
                        break;
                    case EnumNbGuideTriggerEvent.PetFightBattleWin:
                        RegistOrUnegistEvent(enable, eventValue, EventId.BattleWin);
                        break;
                    case EnumNbGuideTriggerEvent.MainlineStageClearAtLogic:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.MainlineStageClearLogic);
                        break;
                    case EnumNbGuideTriggerEvent.MainlineStageFailedAtLogic:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.MainlineStageFailedLogic);
                        break;
                    case EnumNbGuideTriggerEvent.FirstEnterTheWarMap:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.FirstEnterTheWarRoom);
                        break;
                    case EnumNbGuideTriggerEvent.WinBattleAtTheWar:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.BattleWinAtTheWar);
                        break;
                    case EnumNbGuideTriggerEvent.LoginToMainView:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.OnLoginExtraExcuted);
                        break;
                    case EnumNbGuideTriggerEvent.EnterVirtualFight:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.EnterVirtualFight);
                        break;
                    case EnumNbGuideTriggerEvent.UserRefusedMistAskEnter:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.UserRefusedMistAskEnter);
                        break;
                    case EnumNbGuideTriggerEvent.SelfPetCardOnBattle:
                        RegistOrUnegistEvent(enable, eventValue, EventId.PetCardOnBattle);
                        break;
                    case EnumNbGuideTriggerEvent.FinishAnyMistNBTask:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.FinishAnyMistNBTask);
                        break;
                    case EnumNbGuideTriggerEvent.WaitAcceptMistNBTask:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.AcceptMistNBTask);
                        break;
                    case EnumNbGuideTriggerEvent.ShowMistNewbieNpcDynamicBtn:
                        RegistOrUnegistEvent(enable, eventValue, EventId.ShowMistNewbieNpcDynamicBtn);
                        break;
                    case EnumNbGuideTriggerEvent.GetArtifactFragments:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.GetArtifactFragments);
                        break;
                    case EnumNbGuideTriggerEvent.OnHookRewardViewUpdate:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.OnHookRewardViewUpdate);
                        break;
                    case EnumNbGuideTriggerEvent.OnComicsPlayComplet:
                        RegistOrUnegistEvent(enable, eventValue, HotfixEventId.OnComicsPlayComplet);
                        break;
                }
            }
        }

        static Dictionary<EnumNbGuideTriggerEvent, Action> listenActionDict = new Dictionary<EnumNbGuideTriggerEvent, Action>();
        static void RegistOrUnegistEvent(bool isRegist, EnumNbGuideTriggerEvent newbeeEvent, int EventId)
        {
            if (isRegist)
            {
                listenActionDict[newbeeEvent] = () => { Invoke(newbeeEvent); Debug.Log($"新手引导事件:{newbeeEvent}"); };
                EventManager.Regist(EventId, listenActionDict[newbeeEvent]);
            }
            else
            {
                EventManager.UnRegist(EventId, listenActionDict[newbeeEvent]);
            }
        }

        static void Invoke(EnumNbGuideTriggerEvent eventType)
        {
            if (!Enable) return;

            if (_registEventCallbackActionDict.TryGetValue(eventType, out List<Action> callbacks))
            {
                foreach (var callback in callbacks.ToList())
                {
                    callback.Invoke();
                }
            }
        }

        static Action Regist(EnumNbGuideTriggerEvent eventType, Action action)
        {
            if (!_registEventCallbackActionDict.ContainsKey(eventType))
            {
                _registEventCallbackActionDict.Add(eventType, new List<Action>());
            }

            _registEventCallbackActionDict[eventType].Add(action);

            return action;
        }

        static void Unregist(EnumNbGuideTriggerEvent eventType, Action newbeeAction)
        {
            if (_registEventCallbackActionDict.TryGetValue(eventType, out List<Action> callbacks))
            {
                callbacks.Remove(newbeeAction);
            }
        }

        public static async ETTask WaitEvent(EnumNbGuideTriggerEvent eventType)
        {
            bool isCalled = false;
            Action action = null;
            action = () =>
            {
                Unregist(eventType, action);
                isCalled = true;
            };
            Regist(eventType, action);
            while (!isCalled) await Awaiters.NextFrame;
        }
    }
    public struct NewbeeColor
    {
        public float r;
        public float g;
        public float b;
        public float a;

        public Color ToColor()
        {
            return new Color(r, g, b, a);
        }

        public void Set(Color value)
        {
            r = value.r;
            g = value.g;
            b = value.b;
            a = value.a;
        }
    }

    public struct NewbeeVector2
    {
        public float x;
        public float y;

        public Vector2 ToVector2()
        {
            return new Vector2 { x = x, y = y };
        }

        public void Set(Vector2 value)
        {
            x = value.x; y = value.y;
        }
    }

    public struct NewbeeVector2Int
    {
        public int x;
        public int y;

        public Vector2Int ToVector2Int()
        {
            return new UnityEngine.Vector2Int { x = x, y = y };
        }

        public void Set(Vector2Int value)
        {
            x = value.x; y = value.y;
        }
    }
}

