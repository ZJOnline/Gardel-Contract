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
    public partial class TitleChangeItem : UIControllerBase, ILoopListItem<int>
    {
        [UIFieldInit("NewTitleMark")]
        public ETHotfix.NewTitleMark NewTitleMark;
        [UIFieldInit("Lock")]
        public CImage Lock;
        [UIFieldInit("property")]
        public UnityEngine.UI.GridLayoutGroup property_GridLayoutGroup;
        [UIFieldInit("property")]
        public ETHotfix.UIControlPool property_UIControlPool;
        [UIFieldInit("sourceTip")]
        public TextEx sourceTip;
        [UIFieldInit("equipBtn")]
        public CImage equipBtn_Image;
        [UIFieldInit("equipBtn")]
        public ButtonEx equipBtn_ButtonEx;
        [UIFieldInit("dischargeBtn")]
        public CImage dischargeBtn_Image;
        [UIFieldInit("dischargeBtn")]
        public ButtonEx dischargeBtn_ButtonEx;

        TitleManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.TitleManager;
            equipBtn_ButtonEx.onClick.Add(OnEquip);
            dischargeBtn_ButtonEx.onClick.Add(OnDischarge);
        }
        private void OnDischarge()
        {
            manager.ReqDischargeNewTitle(titleId);
        }

        private void OnEquip()
        {
            manager.ReqEquipNewTitle(titleId);
        }

        protected override void OnShow()
        {
            manager.EquipAction += Manager_EquipAction;
            manager.UnEquipAction += Manager_UnEquipAction;
        }

        protected override void OnHide()
        {
            manager.EquipAction -= Manager_EquipAction;
            manager.UnEquipAction -= Manager_UnEquipAction;
        }
        private void Manager_UnEquipAction(int unequipId)
        {
            if (unequipId == titleId)
                UpdateView();
        }
        private void Manager_EquipAction(int lastEquipId, int curEquipId)
        {
            if (lastEquipId == titleId || curEquipId == titleId)
            {
                UpdateView();
            }
        }

        int titleId;

        private void UpdateView()
        {
            NewTitleInfo info = manager.GetNewTitleInfo(titleId);
            var config = manager.GetTitleCfg(titleId);
            bool isLock = manager.IsTitleLock(titleId);
            int curEquip = manager.CurEquipId;
            long endTime = -1;
            if (isLock)//未激活
            {
                dischargeBtn_ButtonEx.gameObject.SetActive(false);
                equipBtn_ButtonEx.gameObject.SetActive(false);
                Lock.gameObject.SetActive(true);
            }
            else//已激活   
            {
                endTime = info.ExpireStamp;
                dischargeBtn_ButtonEx.gameObject.SetActive(titleId == curEquip);
                equipBtn_ButtonEx.gameObject.SetActive(titleId != curEquip);
                Lock.gameObject.SetActive(false);
            }
            property_UIControlPool.UpdateList<List<int>, PropertyItem>(config.addproperty);
            sourceTip.text = GameDocument.Instance.StrLib[config.sourcetip];
            NewTitleMark.SetInfo(config.id, endTime);
        }

        public void SetData(int cfgId)
        {
            titleId = cfgId;
            UpdateView();
        }
    }
}