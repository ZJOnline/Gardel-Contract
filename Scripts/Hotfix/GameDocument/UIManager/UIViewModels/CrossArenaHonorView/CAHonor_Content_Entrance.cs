/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 16:19:08
* 文件名：CAHonor_Content_Entrance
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
    public class CAHonor_Content_Entrance : UIControllerBase, IUIPool<CrossArenaHonorBigTypeCfg>
    {
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationImage Name;
        [UIFieldInit("treasureBox")]
        public CImage treasureBox_Image;
        [UIFieldInit("treasureBox")]
        public ButtonEx treasureBox_ButtonEx;
        [UIFieldInit("ReceiveBtn")]
        public CImage ReceiveBtn_Image;
        [UIFieldInit("ReceiveBtn")]
        public ButtonEx ReceiveBtn_ButtonEx;
        [UIFieldInit("GoBtn")]
        public CImage GoBtn_Image;
        [UIFieldInit("GoBtn")]
        public ButtonEx GoBtn_ButtonEx;
        [UIFieldInit("Progress")]
        public UnityEngine.UI.Text Progress;
        [UIFieldInit("TipPos")]
        public UnityEngine.GameObject TipPos;
        [UIFieldInit("progressSlider")]
        public UnityEngine.UI.Slider progressSlider;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.Text LockText;
        [UIFieldInit("CAHonor_Content_Entrance")]
        public CImage CAHonor_Content_Entrance_Image;
        [UIFieldInit("CAHonor_Content_Entrance")]
        public ButtonEx CAHonor_Content_Entrance_ButtonEx;
        [UIFieldInit("target")]
        public UnityEngine.GameObject target;
        [UIFieldInit("treasureBg")]
        public CImage treasureBg;
        [UIFieldInit("Desc")]
        public GameClass.UI.LinkImageText Desc;
        [UIFieldInit("DescBg")]
        public CImage DescBg;






        CrossArenaHonorManager manager;
        Proto.CrossArenaHonor m_data;
        Excel.CrossArenaHonor m_cfg;
        CrossArenaHonorBigTypeCfg m_bigTypeCfg;
        List<TreasureChestShowItemData> TreasureChestShowItemDatas = new List<TreasureChestShowItemData>();

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaHonorManager;
            treasureBox_ButtonEx.onClick.Add(OnTreasureBox);
            GoBtn_ButtonEx.onClick.Add(OnGo);
            ReceiveBtn_ButtonEx.onClick.Add(OnReceive);
            CAHonor_Content_Entrance_ButtonEx.onClick.Add(OnClickThis);
        }

        private void OnClickThis()
        {
            GameDocument.Instance.UIManager.ShowUI<CA_DetailContentView>().SetData(m_bigTypeCfg);
        }

        private void OnReceive()
        {
            manager.ReqCS_CrossArenaHonorJL(new List<int>() { m_data.Id });
        }

        private void OnGo()
        {
            GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)m_cfg.missiontype, null);
        }

        private void OnTreasureBox()
        {
            Vector3 screenPos = GameDocument.Instance.UIManager.WorldPosToScreen(TipPos.transform.position);
            TreasureChestFloatTipView.PopTreasureChest(screenPos, TextAnchor.UpperCenter, Vector2.zero, TreasureChestShowItemDatas, 0, null);
        }

        private void Manager_HonorUpdateAction(List<Proto.CrossArenaHonor> list)
        {
            UpdateView();
        }

        private void Manager_UpdateListAction(List<int> obj)
        {
            UpdateView();
        }
        protected override void OnShow()
        {
            manager.UpdateListAction += Manager_UpdateListAction;
            manager.HonorUpdateAction += Manager_HonorUpdateAction;
            manager.GetHonorList += Manager_GetHonorList;
        }

        protected override void OnHide()
        {
            manager.UpdateListAction -= Manager_UpdateListAction;
            manager.HonorUpdateAction -= Manager_HonorUpdateAction;
            manager.GetHonorList -= Manager_GetHonorList;
        }

        private void Manager_GetHonorList()
        {
            UpdateView();
        }

        public void PoolSetData(CrossArenaHonorBigTypeCfg bigTypeCfg)
        {
            m_bigTypeCfg = bigTypeCfg;
            UpdateView();
        }
        void UpdateView()
        {
            Icon.SetSprite(m_bigTypeCfg.bg);

            Name.SetSprite(m_bigTypeCfg.nameimage);
            m_data = manager.FinFristDataByType(m_bigTypeCfg.bigtype);
            if ((CAHonorMissionState)m_data.State == CAHonorMissionState.AlreadyReceived)
            {
                target.gameObject.SetActive(false);
            }
            else
            {
                target.gameObject.SetActive(true);
                m_cfg = manager.GetCrossArenaHonorCfg(m_data.Id);

                TreasureChestShowItemDatas.Clear();

                foreach (var it in m_cfg.award)
                {
                    TreasureChestShowItemDatas.Add(new TreasureChestShowItemData(it[0], it[1], it[2], TreasureChestTag.None, it[2], it[2]));
                }
                int targetNumber = m_cfg.parm;
                Progress.text = targetNumber.TargetColorByConCom(m_data.Curr);
                progressSlider.value = m_data.Curr / (float)targetNumber;
                switch ((CAHonorMissionState)m_data.State)
                {
                    case CAHonorMissionState.Unfinished:
                        //GoBtn_ButtonEx.gameObject.SetActive(true);
                        //ReceiveBtn_ButtonEx.gameObject.SetActive(false);

                        GoBtn_ButtonEx.gameObject.SetActive(false);
                        ReceiveBtn_ButtonEx.gameObject.SetActive(true);
                        ReceiveBtn_ButtonEx.interactable = false;

                        // GoBtn_ButtonEx.interactable = GameDocument.Instance.MissionManager.CanMissionGo((TargetTypeEnum)m_cfg.missiontype);
                        var tips = GameDocument.Instance.MissionManager.MissionTips((TargetTypeEnum)m_cfg.missiontype);
                        LockText.text = tips;
                        LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                        treasureBox_Image.SetSprite(UISpriteLoader.CrossArenaHonor._cjiu_bg_baoxiang1);
                        treasureBox_Image.SetNativeSize();
                        DescBg.gameObject.SetActive(false);
                        break;
                    case CAHonorMissionState.FinishedNotReceived:
                        GoBtn_ButtonEx.gameObject.SetActive(false);
                        ReceiveBtn_ButtonEx.gameObject.SetActive(true);
                        treasureBox_Image.SetSprite(UISpriteLoader.CrossArenaHonor._cjiu_bg_baoxiang2);
                        treasureBox_Image.SetNativeSize();
                        ReceiveBtn_ButtonEx.interactable = true;
                        DescBg.gameObject.SetActive(true);
                        Desc.text = string.Format(GameDocument.Instance.StrLib[m_cfg.desc], m_cfg.parm);
                        break;
                }
            }
        }
    }
}