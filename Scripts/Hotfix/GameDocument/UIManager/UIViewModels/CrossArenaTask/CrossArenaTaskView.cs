using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;

namespace ETHotfix
{
    [UIViewModel("CrossArenaTaskView", EnumUIType.Window)]
    public partial class CrossArenaTaskView : UIViewModelBase
    {

        CrossArenaTaskManager manager => GameDocument.Instance.CrossArenaTaskManager;
        //List<CATWinItem> winitemlist = new List<CATWinItem>();

        protected override void OnAwake()
        {
            //初始化连胜的组件
            //WinNum_UIControlPool.ReleaseAll();
            //for (int i = 0; i < 9; i++)
            //{
            //    var item = WinNum_UIControlPool.GetItem<CATWinItem>();
            //    winitemlist.Add(item);
            //}
            Btn_Close.onClick.Add(Hide);
            ButtonGetAll_ButtonEx.onClick.Add(OnGetAll);
        }

        protected override void OnShow()
        {
            manager.action_UpdateUI += ShowUI;
            ShowUI();
        }

        private void ShowUI()
        {
            //顶部处理
            //foreach (var item in winitemlist)
            //{
            //    item.SetState_Default();
            //}
            //if (manager.WinTask == null)
            //{
            //    TextLiansheng.text = "0" + GameDocument.Instance.StrLib[7710];
            //    TextScore.text = GameDocument.Instance.StrLib[2018] + " 0";
            //    ContestArenaUtil.SetWinning(ImageIcon, null, 0);
            //}
            //else
            //{
            //    var sceneconfig = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>()["id"][GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId];
            //    var unLockList = manager.winTaskProgress;       //这里必须使用临时变量保存，取过一次之后数据会被清空
            //    for (int i = 1; i < manager.WinTask.Progress; i++)
            //    {
            //        if (i - 1 < winitemlist.Count)
            //        {
            //            if (unLockList.Contains(i))
            //            {
            //                winitemlist[i - 1].SetState_UnLock();
            //            }
            //            else
            //            {
            //                winitemlist[i - 1].SetState_Win();
            //            }
            //        }
            //    }
            //    TextLiansheng.text = manager.WinTask.Progress + GameDocument.Instance.StrLib[7710];
            //    if(manager.WinTask.Progress == 0)
            //    {
            //        TextScore.text = GameDocument.Instance.StrLib[2018] + " 0";
            //    }
            //    else
            //    {
            //        //TextScore.text = GameDocument.Instance.StrLib[2018] + " " + sceneconfig?.wingradecot[manager.WinTask.Progress - 1];
            //        var cfg = manager.GetAwardConfig(manager.WinTask.CfgId, GameDocument.Instance.ContestArenaManager.CrossArenaInfo.SceneId, manager.WinTask.Progress);
            //        TextScore.text = GameDocument.Instance.StrLib[2018] + " " + cfg?.show;
            //    }
            //    ContestArenaUtil.SetWinning(ImageIcon, null, manager.WinTask.Progress);
            //}
            //其他任务处理
            ScrollView_LoopListView.UpdateList<TargetMission, CrossArenaTaskItem>(this, manager.TaskList);
        }

        protected override void OnHide()
        {
            manager.action_UpdateUI -= ShowUI; ;
        }

        private async void OnGetAll()
        {
            var _list = manager.TaskList.FindAll(s => s.Status == MissionStatusEnum.MseFinished);
            for (int i = 0; i < _list.Count; i++)
            {
                _ = await manager.Send_CS_CrossArenaMissionReward(_list[i].CfgId);
            }
        }
    }
}
