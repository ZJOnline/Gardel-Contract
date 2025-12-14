using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public partial class NoviceDayToggleItem : UIControllerBase
    {
        [UIFieldInit("Disable")]
        private GameObject Disable;
        [UIFieldInit("dayText")]
        private Text dayText;
        [UIFieldInit("commToggle")]
        private CommToggle commToggle;
        [UIFieldInit("comRedPoint")]
        private GameObject redPoint;

        /// <summary>
        /// "第一"的语言包id
        /// </summary>
        private int firstStrLibCode = 1007;
        private NoviceCreditManager manager;
        int itemDay;

        public int ItemDay { get => itemDay; }
        List<IActivityMission> list = new List<IActivityMission>();

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.NoviceCreditManager;
        }
        protected override void OnShow()
        {
            manager.HasCanGet += OnHasCanGetAward;
            RefreshRedPoint();
        }
        protected override void OnHide()
        {
            manager.HasCanGet -= OnHasCanGetAward;
        }
        private void OnHasCanGetAward(int obj)
        {
            RefreshRedPoint();

        }
        /// <summary>
        /// 刷新红点
        /// </summary>
        private void RefreshRedPoint()
        {
            if (itemDay == 0)
                return;
            if (manager.CurrentDay >= ItemDay)
            {
                manager.ActivityMissions.TryGetValue(ItemDay, out list);
                redPoint.SetActive(list.FirstOrDefault((it) => it.State == MissionStatusEnum.MseFinished) != null);
            }
            else
            {
                redPoint.SetActive(false);
            }
        }

        public void SetDay(int day, ToggleGroup toggleGroup, System.Action<object, bool> ChoesDayAction)
        {
            itemDay = day;
            Disable.gameObject.SetActive(manager.CurrentDay < ItemDay);
            choesDayAction = ChoesDayAction;
            string str = GameDocument.Instance.StrLib[firstStrLibCode - 1 + day];
            dayText.text = str;
            commToggle.SetInfoByText(str, day, OnChoesDay, toggleGroup);
            RefreshRedPoint();
        }
        System.Action<object, bool> choesDayAction;
        void OnChoesDay(object p, bool choes)
        {
            if (choes)
            {
                if ((int)p == itemDay)
                {
                    Disable.SetActive(false);
                }
            }
            else
            {
                if ((int)p == itemDay)
                    Disable.gameObject.SetActive(manager.CurrentDay < ItemDay);
            }
            choesDayAction?.Invoke(p, choes);

        }

        internal void ChoesIt()
        {
            commToggle.ChoesIt();
        }

        internal void UpdateView()
        {
            commToggle.UpdateView();
        }
    }
}