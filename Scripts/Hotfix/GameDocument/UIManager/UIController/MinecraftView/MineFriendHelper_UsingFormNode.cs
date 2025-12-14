using ETHotfix.GameManager;
using ETHotfix.Proto;
using SuperScrollView;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MineFriendHelper_UsingFormNode : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("PlayerName")]
        public Text PlayerName;
        [UIFieldInit("Txt")]
        public Text BattleValue;
        [UIFieldInit("FormListView")]
        public LoopListView FormList;
        [UIFieldInit("TimeTitle")]
        public Text RemainTime;

        protected override void OnShow()
        {
            var usingFormData = GameDocument.Instance.MinecraftManager.FriendHelper.UsingFormData;
            if (usingFormData != null)
            {
                PlayerName.text = usingFormData.FriendName;
                BattleValue.text = usingFormData.BattlePower.ToKMString();
                FormList.UpdateList<PetDisplayInfo, MineFriendHelper_PetItem>(this, usingFormData.PetForm.ToList());
                UpdateRemainTimeUI();
            }
        }

        private void UpdateRemainTimeUI()
        {
            remainTimeCache = (int)GameDocument.Instance.MinecraftManager.FriendHelper.RemainUsingFormTime;
            TimeSpan ts = new TimeSpan(0, 0, remainTimeCache);
            RemainTime.text = string.Format(GameDocument.Instance.StrLib[2127], ts.TotalMinutes, ts.Seconds);
        }

        int remainTimeCache;
        public void OnUpdate()
        {
            if (remainTimeCache != (int)GameDocument.Instance.MinecraftManager.FriendHelper.RemainUsingFormTime)
            {
                UpdateRemainTimeUI();
            }
        }
    }
}
