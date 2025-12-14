using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System;

namespace ETHotfix
{
    /// <summary>
    /// 宠物放生item
    /// </summary>
    public class LeaveHurdleItem : UIControllerBase
    {
        [UIFieldInit("CommPetItem")]
        public CommPetItem commPetItem;
        [UIFieldInit("LeaveHurdleItem")]
        public Button LeaveHurdleItem_Button;
        [UIFieldInit("effect")]
        public GameObject effect;

        public Action<LeaveHurdleItem> LeaveHurdleItemAction;
        public PetInfo petinfo;
        public PetLeaveItem petLeaveItems;
        protected override void OnAwake()
        {

            LeaveHurdleItem_Button.onClick.Add(() =>
            {
                //Debug.Log("click Btn");
                LeaveHurdleItemAction?.Invoke(this);
            });
        }
        public LeaveHurdleItem RestListenr()
        {
            LeaveHurdleItemAction = null;
            return this;
        }
        public void SetInfo(PetInfo petinfo)
        {
            this.petinfo = petinfo;
            effect.gameObject.SetActive(false);
            if (petinfo == null)
            {
                commPetItem.Hide();
                LeaveHurdleItem_Button.enabled = false;
            }
            else
            {
                commPetItem.Show();
                commPetItem.SetPet(petinfo);
                LeaveHurdleItem_Button.enabled = true;
            }
        }
        public IEnumerator PlayEffect(float time)
        {
            effect.gameObject.SetActive(true);
            yield return new WaitForSeconds(time);
            effect.gameObject.SetActive(false);
        }
        protected override void OnHide()
        {
            effect.gameObject.SetActive(false);
        }
    }
}