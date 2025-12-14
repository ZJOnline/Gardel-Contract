/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 14:16:18
* 文件名：CrossArenaCPView
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    ///  新擂台赛组队大厅界面
    /// </summary>
    [UIViewModel("CrossArenaCPView", EnumUIType.Window)]
    public partial class CrossArenaCPView : UIViewModelBase, IRevertableUI, IUILateUpdator
    {
        const int IDMINNUMBER = 100000;
        CrossArenaCPManager manager;
        public long SelfTeamAbility;
        float lastRefrshTime;
        float refreshCycle = 20f;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            applybtn_ButtonEx.onClick.Add(OnApply);
            createBtn_ButtonEx.onClick.Add(OnCreate);
            refreshBtn_ButtonEx.onClick.Add(OnRefresh);
            BackBtn.onClick.Add(OnBack);
            invitationBtn_ButtonEx.onClick.Add(OnInvitation);
            setTeam_ButtonEx.onClick.Add(OnSetTeam);
            matchingBtn_ButtonEx.onClick.Add(OnAutoMatch);
            addPackageIcon_ButtonEx.onClick.Add(OnAddCount);
        }
        protected override void OnClickMask()
        {

        }
        private void OnAddCount()
        {
            if (manager.InitData.BuyGamePlayTimes >= manager.GetCanBuyGamePlayCount())
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1820007], MessageBox.MessageBoxStyleFlag.BTN_OK);
            }
            else
            {

                string str = ResUtil.GetTextResIconWithNumber(manager.CpTeamCfg.buygameplayconsume);
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[1820009], str), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (s) =>
                {
                    if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        manager.ReqCS_BuyCanPlayTimes();
                    }
                });
            }
        }

        private void OnBack()
        {
            Hide();
        }

        private void OnAutoMatch()
        {
            manager.ReqCpAutoMatch(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<CpMatchView>();
            });
        }

        private void OnSetTeam()
        {
            manager.ShowPrepare();
        }

        private void OnInvitation()
        {
            if (manager.HasTeam)
            {
                GameDocument.Instance.UIManager.ShowUI<CPPlayerInvitationListView>();
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<CPPlayerHandleListView>().SetData(CPPlayerHandleListView.ViewType.Invitation);
            }
        }

        private void OnRefresh()
        {
            manager.ReqClaimCPTeams();
        }

        private void OnCreate()
        {
            if (!manager.HasTeam)
            {
                GameDocument.Instance.UIManager.ShowUI<CrossArenaCPCreateView>();
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<CrossArenaCPTeamView>();
            }
        }

        private void OnApply()
        {
            string obj = souInputField_InputField.text;
            int teamId = 0;
            if (int.TryParse(obj, out teamId))
            {
                if (teamId < IDMINNUMBER)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[80020]);
                    souInputField_InputField.text = string.Empty;
                }
                else
                {
                    manager.ReqApplyJoinCPTeam(teamId);
                }
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[80021]);
                souInputField_InputField.text = string.Empty;
            }

        }

        private void InitReq()
        {
            manager.ReqClaimMyCpTeam();
            manager.ReqClaimCPTeams();
            if (manager.InitData != null)
            {
                InitView();
            }
        }

        protected override void OnShow()
        {
            manager.ReqCS_CpEnterScene();
            SelfTeamAbility = manager.SelfTeamAbility;
            manager.ApplyJoinTeamActoin += Manager_ApplyJoinTeamActoin;
            manager.InitAction += Manager_InitAction;
            manager.InitTeamAction += Manager_InitTeamAction;
            manager.UpdateTeamAction += Manager_UpdateTeamAction;
            manager.CPTeamsUpdateAction += Manager_CPTeamsUpdateAction;
            manager.DisbandCPTeamAction += Manager_DisbandCPTeamAction;
            manager.LeaveCPTeamActoin += Manager_LeaveCPTeamActoin;
            manager.CreateTeamAction += Manager_CreateTeamAction;
            manager.BuyTimesUpdateAction += Manager_BuyTimesUpdateAction;
            manager.GetCpCopyInfoAction += Manager_GetCpCopyInfoAction;
            InitReq();

        }

        private void Manager_CreateTeamAction()
        {
            SetMyTeamInfo();
        }

        private void Manager_LeaveCPTeamActoin()
        {
            ScrollView_LoopListView.RefreshAllShownItem();
            SetMyTeamInfo();
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[1820023]);
        }

        private void Manager_DisbandCPTeamAction()
        {
            ScrollView_LoopListView.RefreshAllShownItem();
            SetMyTeamInfo();
        }

        private void Manager_CPTeamsUpdateAction(List<CPTeam> obj)
        {
            ScrollView_LoopListView.UpdateList<CPTeam, CpTeamItem>(this, obj, (s) => s.SetHost(this));
        }

        private void Manager_UpdateTeamAction()
        {
            SelfTeamAbility = manager.SelfTeamAbility;
            SetMyTeamInfo();
            ScrollView_LoopListView.RefreshAllShownItem();
        }

        private void Manager_InitTeamAction()
        {
            SetMyTeamInfo();
        }
        void SetMyTeamInfo()
        {
            InitView();
        }

        private void UpdateRemainTimes()
        {
            int remainTime = manager.CpTeamCfg.freetimes + manager.InitData.BuyGamePlayTimes - manager.InitData.PlayTimes;
            if (remainTime <= 0)
            {
                residueCount_Text.text = string.Format(GameDocument.Instance.StrLib[1820010], string.Format(ColorStringUtil.numberFormat1,
                remainTime.ColoredByUse(ByUseColor.Insufficient), manager.CpTeamCfg.freetimes));
            }
            else
            {
                residueCount_Text.text = string.Format(GameDocument.Instance.StrLib[1820010], string.Format(ColorStringUtil.numberFormat1,
               remainTime.ToString(), manager.CpTeamCfg.freetimes));
            }
        }

        private void InitView()
        {
            setTeam_ButtonEx.gameObject.SetActive(!manager.HasTeam);
            createText.text = manager.HasTeam ? GameDocument.Instance.StrLib[2074] : GameDocument.Instance.StrLib[80005];
            copyTarget.gameObject.SetActive(manager.IsInCpTeamCopy);
            UpdateRemainTimes();

            //invitatRedPoint.gameObject.SetActive(!manager.HasTeam);
            //applyRedPoint.gameObject.SetActive(manager.HasTeam);
            invitationBtn_ButtonEx.gameObject.SetActive(!manager.HasTeam);
            var lvlCfg = manager.GetSelfTeamLvlCfg();
            LvlRange.text = string.Format(ColorStringUtil.LvlRangeForamt, lvlCfg.levell, lvlCfg.levelh);

        }

        private void Manager_InitAction()
        {
            InitView();
        }

        protected override void OnHide()
        {
            manager.ReqCS_CpLeaveScene();
            manager.ApplyJoinTeamActoin -= Manager_ApplyJoinTeamActoin;
            manager.InitAction -= Manager_InitAction;
            manager.InitTeamAction -= Manager_InitTeamAction;
            manager.UpdateTeamAction -= Manager_UpdateTeamAction;
            manager.CPTeamsUpdateAction -= Manager_CPTeamsUpdateAction;
            manager.DisbandCPTeamAction -= Manager_DisbandCPTeamAction;
            manager.LeaveCPTeamActoin -= Manager_LeaveCPTeamActoin;
            manager.CreateTeamAction -= Manager_CreateTeamAction;
            manager.BuyTimesUpdateAction -= Manager_BuyTimesUpdateAction;
            manager.GetCpCopyInfoAction -= Manager_GetCpCopyInfoAction;
        }

        private void Manager_GetCpCopyInfoAction()
        {
            if (manager.IsInCpTeamCopy)
            {
                Hide();
            }
        }

        private void Manager_ApplyJoinTeamActoin(int teamId, bool obj)
        {
            souInputField_InputField.text = string.Empty;
        }

        public void RevertUI()
        {
            manager.ReqCS_CpTeamFunctionInit();
            InitReq();
        }


        private void Manager_BuyTimesUpdateAction()
        {
            UpdateRemainTimes();
        }
        public void OnLateUpdate()
        {
            //if (manager.IsInCpTeamCopy)
            //{
            //    //residueTime_Text.text = TimeSpan.FromMilliseconds(manager.InitData.CopyRemainTime - CommonTools.CurrentTimestamp).ToAutoDayOrHMS();
            //}
            if (Time.time - lastRefrshTime >= refreshCycle)
            {
                lastRefrshTime = Time.time;
                manager.ReqClaimCPTeams();
            }
        }
    }
}