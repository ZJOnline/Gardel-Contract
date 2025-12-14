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
    public partial class RoleNewTitleItem : UIControllerBase
    {
        [UIFieldInit("NewTitleMark")]
        public ETHotfix.NewTitleMark NewTitleMark;
        [UIFieldInit("NoTitle")]
        public UnityEngine.GameObject NoTitle;
        [UISerializable]
        public bool IsSelf = false;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
            if (IsSelf)
            {
                GameDocument.Instance.TitleManager.EquipAction += TitleManager_EquipAction;
                GameDocument.Instance.TitleManager.UnEquipAction += TitleManager_UnEquipAction;
                SetTitleId(GameDocument.Instance.TitleManager.CurEquipId);
            }
        }
        protected override void OnHide()
        {
            if (IsSelf)
            {
                GameDocument.Instance.TitleManager.EquipAction -= TitleManager_EquipAction;
                GameDocument.Instance.TitleManager.UnEquipAction -= TitleManager_UnEquipAction;
            }
        }

        private void TitleManager_EquipAction(int lastTitle, int curTitle)
        {
            if (IsSelf)
                SetTitleId(curTitle);
        }
        private void TitleManager_UnEquipAction(int obj)
        {
            if (IsSelf)
                SetTitleId(0);
        }

        public void SetTitleId(int titleId)
        {
            if (titleId > 0)
            {
                NewTitleMark.Show();
                NoTitle.SetActive(false);
                NewTitleMark.SetInfo(titleId);
            }
            else
            {
                NewTitleMark.Hide();
                NoTitle.SetActive(true);
            }
        }


    }
}