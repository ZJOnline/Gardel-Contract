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
    public struct CouponTeamData
    {
        public string PetIdx;
        public int CurPos;
        public int UnLockNumber;
    }
    public partial class CouponTeamItem : UIControllerBase, IUIPool<CouponTeamData>
    {
        [UIFieldInit("Lock")]
        public CImage Lock;
        [UIFieldInit("LockText")]
        public GameClass.UI.LocalizationText LockText;
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;



        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        public void PoolSetData(CouponTeamData data)
        {
            bool isLock = data.UnLockNumber < data.CurPos;
            Lock.gameObject.SetActive(isLock);
            if (isLock)
            {
                var config = GameDocument.Instance.PrepareWarManager.FindTeamPositionConfigById(data.CurPos);
                if (config != null)
                {
                    LockText.text = string.Format(GameDocument.Instance.StrLib[127], config.unlocklv);
                }
                CommPetItem.Hide();
            }
            else
            {
                if (!string.IsNullOrEmpty(data.PetIdx))
                {
                    CommPetItem.Show();
                    CommPetItem.SetPet(GameDocument.Instance.PetViewManager.FindPetInfoByIdx(data.PetIdx));
                }
                else {
                    CommPetItem.Hide();
                }
            }
        }
    }
}