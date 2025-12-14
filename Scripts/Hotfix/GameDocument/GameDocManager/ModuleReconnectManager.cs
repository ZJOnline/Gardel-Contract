/* ========================================================================
* 模块重连管理器
* 
* 作者：zxl 时间：2021/12/7 9:34:28
* 文件名：ModuleReconnectManager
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
    /// 
    /// </summary>
    public class ModuleReconnectManager : GameDocManagerBase
    {
        public RecoverSceneEnum currentRecover;
        bool isFinsh = false;
        protected override void OnInit()
        {
            EventManager.Regist(HotfixEventId.OnModuleReconnect, OnLoginExtraExcuted);
        }


        private async void OnLoginExtraExcuted()
        {
            isFinsh = false;
            switch (currentRecover)
            {
                case RecoverSceneEnum.RseNull:
                    break;
                case RecoverSceneEnum.RseCpBattle:
                    break;
                case RecoverSceneEnum.RseCpTeam:
                case RecoverSceneEnum.RseCpCopy:
                    DoCpReconnectFunction();
                    break;
                default:
                    break;
            }
            await Awaiters.Until(() => { return isFinsh; });
            currentRecover = RecoverSceneEnum.RseNull;
        }
        #region 执行组队玩法的重连逻辑
        private void DoCpReconnectFunction()
        {
            switch (currentRecover)
            {
                case RecoverSceneEnum.RseCpTeam:
                    if (!GameDoc.UIManager.IsUIViewShowing<CrossArenaCPTeamView>())
                    {
                        GameDoc.UIManager.AddFunctionToShowUISequence(async () =>
                        {
                            MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[1860002], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (s) =>
                            {
                                if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    EnterCpView();
                                }
                                else
                                {
                                    LeaveCpView(false);
                                }
                            });
                            await Awaiters.Until(() => { return isFinsh; });
                        });
                    }
                    else
                    {
                        EnterCpView();
                    }
                    break;
                case RecoverSceneEnum.RseCpCopy:
                    if (!GameDoc.UIManager.IsUIViewShowing<CrossArenaCopyView>())
                    {
                        GameDoc.UIManager.AddFunctionToShowUISequence(async () =>
                        {
                            MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[1860002], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (s) =>
                            {
                                if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    EnterCpView();
                                }
                                else
                                {
                                    LeaveCpView(true);
                                }
                            });
                            await Awaiters.Until(() => { return isFinsh; });
                        });
                    }
                    else
                    {
                        EnterCpView();
                    }
                    break;
                default:
                    break;
            }
        }

        private async void ShowCpTeamView()
        {
            GameDoc.CrossArenaCPManager.InitAction -= ShowCpTeamView;
            await GameDoc.CrossArenaCPManager.ReqClaimMyCpTeam();
            if (GameDoc.CrossArenaCPManager.HasTeam)
            {
                if (currentRecover == RecoverSceneEnum.RseCpTeam)
                {
                    GameDoc.UIManager.ShowUI<CrossArenaCPTeamView>();
                    isFinsh = true;
                }
                else
                {
                    if (GameDoc.CrossArenaCPManager.IsInCpTeamCopy)
                    {
                        //await GameDoc.CrossArenaCPManager.ReqCS_ClaimCpCopyInfo();
                        if (GameDoc.UIManager.IsUIViewShowing<CrossArenaCopyView>())
                        {
                            GameDoc.UIManager.GetUIViewModel<CrossArenaCopyView>().InitReq();
                        }
                        else
                        {
                            GameDoc.UIManager.ShowUI<CrossArenaCopyView>();
                        }
                        isFinsh = true;
                    }
                    else
                    {
                        //副本已退出
                        TipsView.ShowTipsView(GameDoc.StrLib[1860005]);
                        isFinsh = true;
                    }
                }

            }
            else//队伍已解散
            {
                TipsView.ShowTipsView(GameDoc.StrLib[1860004]);
                isFinsh = true;
            }
        }


        public void EnterCpView()
        {
            GameDoc.CrossArenaCPManager.InitAction += ShowCpTeamView;
            GameDoc.CrossArenaCPManager.ReqCS_CpTeamFunctionInit();
            GameDoc.CrossArenaCPManager.ReqCS_CpEnterScene();
        }


        public void LeaveCpView(bool isLeaveCopy)
        {
            isFinsh = true;
            if (isLeaveCopy)
            {
                GameDoc.CrossArenaCPManager.ReqCpLeaveOut();
            }
            else
            {
                GameDoc.CrossArenaCPManager.ReqCS_LeaveCPTeam();
            }
            GameDoc.CrossArenaCPManager.ReqCS_CpLeaveScene();
        }
        #endregion
        public override void Reset()
        {

        }
        [MessageHandler(MessageId.SC_PlayerRecoverScene)]
        void OnPlayerRecoverScene(SC_PlayerRecoverScene msg)
        {
            currentRecover = msg.Scene;
        }

    }
}