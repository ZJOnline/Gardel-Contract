/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/17 14:41:45
* 文件名：CpTeamItem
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
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    ///组队大厅列表
    /// </summary>
    public class CpTeamItem : UIControllerBase, ILoopListItem<CPTeam>
    {
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        [UIFieldInit("Name")]
        public TextEx Name;
        [UIFieldInit("applybtn")]
        public CImage applybtn_Image;
        [UIFieldInit("applybtn")]
        public ButtonEx applybtn_ButtonEx;
        [UIFieldInit("hasdApplybtn")]
        public CImage hasdApplybtn_Image;
        [UIFieldInit("hasdApplybtn")]
        public ButtonEx hasdApplybtn_ButtonEx;
        [UIFieldInit("teamNumber")]
        public UnityEngine.UI.Text teamNumber;
        [UIFieldInit("CpTeamItem_PlayerItem")]
        public ETHotfix.CpTeamItem_PlayerItem CpTeamItem_PlayerItem;


        CPTeam m_data;
        private CrossArenaCPView host;
        const int maxTeamNumber = 3;
        protected override void OnAwake()
        {
            applybtn_ButtonEx.onClick.Add(OnApply);
        }

        private void OnApply()
        {
            GameDocument.Instance.CrossArenaCPManager.ReqApplyJoinCPTeam(m_data.TeamId);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.CrossArenaCPManager.ApplyJoinTeamActoin += Manager_ApplyJoinTeamActoin;
            GameDocument.Instance.CrossArenaCPManager.CreateTeamAction += CrossArenaCPManager_CreateTeamAction;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate += PrepareWarManager_OnPrepareWarTeamNumUpdate;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.ApplyJoinTeamActoin -= Manager_ApplyJoinTeamActoin;
            GameDocument.Instance.CrossArenaCPManager.CreateTeamAction -= CrossArenaCPManager_CreateTeamAction;
            GameDocument.Instance.PrepareWarManager.OnPrepareWarTeamNumUpdate -= PrepareWarManager_OnPrepareWarTeamNumUpdate;
        }


        private void PrepareWarManager_OnPrepareWarTeamNumUpdate(TeamNumEnum typeEnum)
        {
            if (typeEnum == TeamNumEnum.TneLtCp1)
            {
                UpdateAbility();
            }
        }
        private void CrossArenaCPManager_CreateTeamAction()
        {
            hasdApplybtn_ButtonEx.gameObject.SetActive(false);
            applybtn_ButtonEx.gameObject.SetActive(false);
        }

        private void Manager_ApplyJoinTeamActoin(int teamId, bool obj)
        {
            if (teamId == m_data.TeamId && obj)
            {
                hasdApplybtn_ButtonEx.gameObject.SetActive(true);
                applybtn_ButtonEx.gameObject.SetActive(false);
            }

        }
        public void SetData(CPTeam data)
        {
            hasdApplybtn_ButtonEx.gameObject.SetActive(false);
            applybtn_ButtonEx.gameObject.SetActive(true);
            m_data = data;
            if (data.Players.Count > 0)
            {
                CpTeamItem_PlayerItem.Show();
                CpTeamItem_PlayerItem.PoolSetData(data.Players[0]);
            }
            else
            {
                CpTeamItem_PlayerItem.Hide();
            }
            Name.text = data.TeamName;

            applybtn_ButtonEx.gameObject.SetActive(!GameDocument.Instance.CrossArenaCPManager.HasTeam);

            teamNumber.text = string.Format(ColorStringUtil.numberFormat1, data.Players.count, maxTeamNumber);
            UpdateAbility();
        }

        private void UpdateAbility()
        {
            if (host != null)
            {
                BattlePower_Text.text = m_data.NeedAbility.ColorByCon(m_data.NeedAbility <= GameDocument.Instance.CrossArenaCPManager.SelfTeamAbility); ;
                return;
            }
            if (m_data != null)
            {
                BattlePower_Text.text = m_data.NeedAbility.ToKMString();
            }
        }

        public void SetHost(CrossArenaCPView cPView)
        {
            host = cPView;
            UpdateAbility();
        }
    }
}