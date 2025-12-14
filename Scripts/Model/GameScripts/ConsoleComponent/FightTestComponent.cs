using ETModel;
using GPCommon;
using UnityEngine;

namespace ConsoleCom
{
    public class FightTestComponent : ConsoleComponent
    {
        private string _fightMakeIdStr;
        private string _fightSpeedStr = "";
        private bool _isImmediatelyCheck;


        public override void OnGUIDrawing()
        {
            GUILayout.BeginArea(GUIHelper.RatioRect(0.2f, 0.1f, 0.7f, 0.8f));
            //测试纯客户端战斗
            DrawEnterFight();
            GUILayout.Space(20);
            //结算gm命令
            DrawResult();
            //速度控制
            DrawSpeed();
            //校验开关
            DrawCheck();
            GUILayout.Space(100);
            //虚拟战斗
            DrawVirtualFight();
            GUILayout.EndArea();
        }

        private void DrawEnterFight()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("输入FightMakeId：");
            _fightMakeIdStr = GUILayout.TextField(_fightMakeIdStr, GUILayout.Width(200), GUILayout.Height(30));
            if (GUILayout.Button("进入", GUILayout.Width(200), GUILayout.Height(30)))
            {
                if (int.TryParse(_fightMakeIdStr, out int fightMakeId))
                {
                    ConsoleSetup.OnTestEnterFight?.Invoke(fightMakeId);
                }
            }
            GUILayout.EndHorizontal();
        }

        private void DrawResult()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("战斗结果：");
            if (GUILayout.Button("胜利"))
            {
                EventManager.Dispatch(EventId.TestBattleResult, BattleResultEnum.Win);
            }
            if (GUILayout.Button("失败"))
            {
                EventManager.Dispatch(EventId.TestBattleResult, BattleResultEnum.Lose);
            }
            if (GUILayout.Button("平局"))
            {
                EventManager.Dispatch(EventId.TestBattleResult, BattleResultEnum.Draw);
            }
            GUILayout.EndHorizontal();
        }

        private void DrawSpeed()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("战斗速度");
            _fightSpeedStr = GUILayout.TextField(_fightSpeedStr, GUILayout.Width(40), GUILayout.Height(30));
            if (GUILayout.Button("确定"))
            {
                EventManager.Dispatch(EventId.BattleSpeed, float.Parse(_fightSpeedStr));
            }
            if (GUILayout.Button("暂停"))
            {
                EventManager.Dispatch(EventId.PauseBattle);
            }
            if (GUILayout.Button("继续"))
            {
                EventManager.Dispatch(EventId.ResumeBattle);
            }
            if(GUILayout.Button("暂停逻辑"))
            {
                EventManager.Dispatch(EventId.PauseBattleLogic);
            }
            if(GUILayout.Button("恢复逻辑"))
            {
                EventManager.Dispatch(EventId.ResumeBattleLogic);
            }
            GUILayout.EndHorizontal();
        }

        private void DrawCheck()
        {
            GUILayout.BeginHorizontal();
            bool isImmediatelyCheckOld = _isImmediatelyCheck;
            _isImmediatelyCheck = GUILayout.Toggle(_isImmediatelyCheck, "开启运行时本地战斗校验");
            if (isImmediatelyCheckOld != _isImmediatelyCheck)
            {
                ConsoleSetup.OnOpenImmediatelyFightCheck(_isImmediatelyCheck);
            }
            GUILayout.EndHorizontal();
        }

        private void DrawVirtualFight()
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label("输入虚拟战斗随机种子：");
            if (GUILayout.Button("进入虚拟战斗编辑模式", GUILayout.Width(300), GUILayout.Height(30)))
            {
                ConsoleSetup.OnTestEnterEditVirtualFight?.Invoke();
            }
            GUILayout.EndHorizontal();


            GUILayout.BeginHorizontal();
            if (GUILayout.Button("进入虚拟战斗", GUILayout.Width(300), GUILayout.Height(30)))
            {
                ConsoleSetup.OnTestEnterVirtualFight?.Invoke();
            }
            GUILayout.EndHorizontal();
        }
    }
}


