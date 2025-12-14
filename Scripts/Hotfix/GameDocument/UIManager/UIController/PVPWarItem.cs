using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class PVPWarItem : UIControllerBase
    {
        [UIFieldInit("PrepareWarItem")]
        public CImage PrepareWarItem_Image;
        [UIFieldInit("PrepareWarItem")]
        public ButtonEx PrepareWarItem_ButtonEx;
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;
        [UIFieldInit("ResonanceFlag")]
        public UnityEngine.GameObject ResonanceFlag;

        public Action<PVPWarItem, int> OnClickAction;

        private int CurPos;
        public PetInfo petInfo { get; private set; }

        protected override void OnAwake()
        {
            PrepareWarItem_ButtonEx.onClick.Add(() => { OnClickAction?.Invoke(this, CurPos); });
        }

        protected override void OnShow()
        {

        }

        public void InitPos(int Pos)
        {
            CurPos = Pos;
            CommPetItem.gameObject.SetActive(false);
            SetResonanceFlag(false);
        }

        public void SetData(PetInfo petinfo)
        {
            petInfo = petinfo;
            if (CommPetItem.gameObject == null) return;//±‹√‚±®¥Ì
            if (petInfo == null)
            {
                CommPetItem.gameObject.SetActive(false);
                SetResonanceFlag(false);
            }
            else
            {
                CommPetItem.SetPet(petInfo);
                CommPetItem.gameObject.SetActive(true);
            }
        }

        public void SetResonanceFlag(bool show)
        {
            ResonanceFlag.gameObject.SetActive(show);
        }

        protected override void OnHide()
        {
            petInfo = null;
        }
    }
}
