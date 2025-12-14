/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 16:32:09
* 文件名：CA_DetailContent_MissionItem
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
    /// 
    /// </summary>
    public class CA_DetailContent_MissionItem : UIControllerBase, ILoopListItem<Proto.CrossArenaHonor>
    {
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num;
        [UIFieldInit("Description")]
        public GameClass.UI.LinkImageText Description;
        [UIFieldInit("progressSlider")]
        public UnityEngine.UI.Slider progressSlider;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardGrid_HorizontalLayoutGroup;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("ReceiveBtn")]
        public CImage ReceiveBtn_Image;
        [UIFieldInit("ReceiveBtn")]
        public ButtonEx ReceiveBtn_ButtonEx;
        [UIFieldInit("GoBtn")]
        public CImage GoBtn_Image;
        [UIFieldInit("GoBtn")]
        public ButtonEx GoBtn_ButtonEx;
        [UIFieldInit("AlreadyReceived")]
        public CImage AlreadyReceived;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.Text LockText;



        Excel.CrossArenaHonor m_cfg;
        Proto.CrossArenaHonor m_data;


        CrossArenaHonorManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaHonorManager;
            GoBtn_ButtonEx.onClick.Add(OnGo);
            ReceiveBtn_ButtonEx.onClick.Add(OnReceive);
        }

        private void OnReceive()
        {
            manager.ReqCS_CrossArenaHonorJL(new List<int>() { m_data.Id });
        }

        private void OnGo()
        {
            GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)m_cfg.missiontype, null);
        }


        private void Manager_HonorUpdateAction(List<Proto.CrossArenaHonor> list)
        {
            foreach (var obj in list)
            {
                if (obj.Id == m_data.Id)
                {
                    m_data = obj;
                    UpdateView();
                    break;
                }
            }
        }

        private void Manager_UpdateListAction(List<int> obj)
        {
            if (obj.Contains(m_data.Id))
            {
                m_data = manager.AllList.FirstOrDefault(s => s.Id == m_cfg.id);
                UpdateView();
            }
        }
        protected override void OnShow()
        {
            manager.UpdateListAction += Manager_UpdateListAction;
            manager.HonorUpdateAction += Manager_HonorUpdateAction;
        }

        protected override void OnHide()
        {
            manager.UpdateListAction -= Manager_UpdateListAction;
            manager.HonorUpdateAction -= Manager_HonorUpdateAction;
        }

        private void UpdateView()
        {
            var list = m_cfg.award.GetRange(0, Mathf.Min(m_cfg.award.Count, 2));//最多显示两个奖励
            RewardGrid_UIControlPool.UpdateList<List<int>, CommItem>(m_cfg.award);
            int targetNumber = m_cfg.parm;
            Num.text = targetNumber.TargetColorByConCom(m_data.Curr);
            progressSlider.value = m_data.Curr / (float)targetNumber;
            Description.text = string.Format(GameDocument.Instance.StrLib[m_cfg.desc], m_cfg.parm);
            switch ((CAHonorMissionState)m_data.State)
            {
                case CAHonorMissionState.Unfinished:
                    //GoBtn_ButtonEx.gameObject.SetActive(true);
                    // ReceiveBtn_ButtonEx.gameObject.SetActive(false);

                    GoBtn_ButtonEx.gameObject.SetActive(false);
                    ReceiveBtn_ButtonEx.gameObject.SetActive(true);
                    ReceiveBtn_ButtonEx.interactable = false;

                    AlreadyReceived.gameObject.SetActive(false);
                    var tips = GameDocument.Instance.MissionManager.MissionTips((TargetTypeEnum)m_cfg.missiontype);
                    LockText.text = tips;
                    LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                    GoBtn_ButtonEx.interactable = GameDocument.Instance.MissionManager.CanMissionGo((TargetTypeEnum)m_cfg.missiontype) && string.IsNullOrEmpty(tips);
                    break;
                case CAHonorMissionState.FinishedNotReceived:
                    GoBtn_ButtonEx.gameObject.SetActive(false);
                    ReceiveBtn_ButtonEx.gameObject.SetActive(true);
                    ReceiveBtn_ButtonEx.interactable = true;
                    AlreadyReceived.gameObject.SetActive(false);
                    break;
                case CAHonorMissionState.AlreadyReceived:
                    GoBtn_ButtonEx.gameObject.SetActive(false);
                    ReceiveBtn_ButtonEx.gameObject.SetActive(false);
                    AlreadyReceived.gameObject.SetActive(true);
                    break;
            }

        }

        public void SetData(Proto.CrossArenaHonor data)
        {
            m_cfg = manager.GetCrossArenaHonorCfg(data.Id);
            m_data = data;
            UpdateView();

        }
    }
}