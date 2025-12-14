using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System;

namespace ETHotfix
{
 
    public class PetGemLeaveHurdleItem : UIControllerBase
    {
        [UIFieldInit("RecyclePetGemItem")]
        public ButtonEx RecyclePetGemItem_ButtonEx;
        [UIFieldInit("RecyclePetGemItem")]
        public SimpleRaycast RecyclePetGemItem_SimpleRaycast;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("petGemItem")]
        public ETHotfix.PetGemItem petGemItem;


        public Action<PetGemLeaveHurdleItem> LeaveHurdleItemAction;
        public PetGemInfo petgeminfo;
        public PetLeaveItem petLeaveItems;
        protected override void OnAwake()
        {

            petGemItem.clickAction = (it) => 
            {
                LeaveHurdleItemAction?.Invoke(this);
            };

            RecyclePetGemItem_ButtonEx.onClick.Add(() =>
            {
               
            });
        }
        public PetGemLeaveHurdleItem RestListenr()
        {
            LeaveHurdleItemAction = null;
            return this;
        }
        public void SetInfo(PetGemInfo geminfo)
        {
            this.petgeminfo = geminfo;
            effect.gameObject.SetActive(false);
            if (geminfo == null)
            {
                petGemItem.Hide();
                RecyclePetGemItem_ButtonEx.enabled = false;
            }
            else
            {
                petGemItem.Show();
                petGemItem.SetData(geminfo);
                RecyclePetGemItem_ButtonEx.enabled = true;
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