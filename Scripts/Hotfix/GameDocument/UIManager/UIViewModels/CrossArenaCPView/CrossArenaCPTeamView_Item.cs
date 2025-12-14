/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 17:44:46
* 文件名：CrossArenaCPTeamView_Item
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
    /// 【本类功能简述】
    /// </summary>
    public class CrossArenaCPTeamView_Item : UIControllerBase, IUIPool<CPTeamPlayer>
    {
        [UIFieldInit("addButton")]
        public CImage addButton_Image;
        [UIFieldInit("addButton")]
        public ButtonEx addButton_ButtonEx;
        [UIFieldInit("CPTeamPlayerItem")]
        public ETHotfix.CPTeamPlayerItem CPTeamPlayerItem;
        [UIFieldInit("KickOutBtn")]
        public ButtonEx KickOutBtn;
        [UIFieldInit("Leader")]
        public CImage Leader;



        string playerIdx;
        protected override void OnAwake()
        {
            addButton_ButtonEx.onClick.Add(OnAdd);
            KickOutBtn.onClick.Add(OnKitOut);
        }

        private void OnAdd()
        {

            if (GameDocument.Instance.CrossArenaCPManager.IsLeader)
                GameDocument.Instance.UIManager.ShowUI<CPPlayerInvitationListView>();
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        void OnKitOut()
        {
            GameDocument.Instance.CrossArenaCPManager.ReqCpKickOutTeammate(playerIdx);
        }
        public void PoolSetData(CPTeamPlayer data)
        {
            var manager = GameDocument.Instance.CrossArenaCPManager;
            playerIdx = data != null ? data.PlayerIdx : string.Empty;
            addButton_ButtonEx.gameObject.SetActive(data == null);
            CPTeamPlayerItem.gameObject.SetActive(data != null);
            if (data != null)
            {
                CPTeamPlayerItem.PoolSetData(data);
                if (data.PlayerIdx == GameDocument.Instance.PlayerManager.PlayerId)
                {
                    KickOutBtn.gameObject.SetActive(false);
                }
                else
                {
                    KickOutBtn.gameObject.SetActive(GameDocument.Instance.CrossArenaCPManager.IsLeader);
                }
            }
            else
            {
                KickOutBtn.gameObject.SetActive(false);
            }
            Leader.gameObject.SetActive(manager.MyTeam.LeaderIdx == playerIdx);

        }
    }
}