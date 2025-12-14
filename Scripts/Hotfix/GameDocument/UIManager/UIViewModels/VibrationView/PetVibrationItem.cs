/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/12 16:24:59
* 文件名：PetVibrationItem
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
    public class PetVibrationItem : UIControllerBase, IUIPool<VibrationInfo>
    {
        [UIFieldInit("VibrationSkillIcon")]
        public CImage VibrationSkillIcon_Image;
        [UIFieldInit("VibrationSkillIcon")]
        public ETHotfix.VibrationSkillIcon VibrationSkillIcon_VibrationSkillIcon;
        [UIFieldInit("VibrationSkillIcon")]
        public ButtonEx VibrationSkillIcon_ButtonEx;
        [UIFieldInit("name")]
        public UnityEngine.UI.Text name;
        [UIFieldInit("SelfPet")]
        public ETHotfix.VibrationPetItem SelfPet_VibrationPetItem;
        [UIFieldInit("SelfPet")]
        public ButtonEx SelfPet_ButtonEx;
        [UIFieldInit("SelfPet")]
        public SimpleRaycast SelfPet_SimpleRaycast;
        [UIFieldInit("OtherPets")]
        public ETHotfix.UIControlPool OtherPets_UIControlPool;
        [UIFieldInit("OtherPets")]
        public UnityEngine.UI.HorizontalLayoutGroup OtherPets_HorizontalLayoutGroup;
        [UIFieldInit("Unlock")]
        public TextEx Unlock;
        [UIFieldInit("Image_Activated")]
        public CImage Image_Activated;
        [UIFieldInit("PetVibrationItem")]
        public CImage PetVibrationItem_Image;
        [UIFieldInit("PetVibrationItem")]
        public ButtonEx PetVibrationItem_ButtonEx;



        VibrationInfo m_data;
        List<IPetDisplay> otherPets = new List<IPetDisplay>();
        IPetDisplay selfPet;
        private int m_petid;

        protected override void OnAwake()
        {
            PetVibrationItem_ButtonEx.onClick.Add(OnClick);
        }

        private void OnClick()
        {
            GameDocument.Instance.UIManager.ShowUI<VibrationBuffView>().SetInfo(m_data, m_petid);
        }

        public void PoolSetData(VibrationInfo data)
        {
            m_data = data;
            VibrationSkillIcon_VibrationSkillIcon.SetData(m_data);
            name.text = m_data.Name;

        }
        public void SetInfo(int petId, Dictionary<int, List<VibrationNeedPet>> vibrationNeedPets = null)
        {
            m_petid = petId;
            bool isLock = false;
            VibrationSkillIcon_VibrationSkillIcon.SetTargetPetId(petId);
            if (vibrationNeedPets != null && vibrationNeedPets.Count > 0)
            {
                List<VibrationNeedPet> condtionList = vibrationNeedPets[m_data.Cfg.id];
                int count = condtionList.Where(s => s.Enable).Count();
                Unlock.text = m_data.GetUnLockTip(petId, condtionList) + string.Format(ColorStringUtil.Kuohao, m_data.Pets.Count.TargetColorByConCom(count));
                isLock = m_data.Pets.Count > count;
            }
            else
            {
                Unlock.text = m_data.GetMapUnLockTip(petId);
            }
            otherPets.Clear();
            foreach (var pet in m_data.Pets)
            {
                if (pet.Id == petId)
                {
                    selfPet = pet;
                }
                else
                {
                    otherPets.Add(pet);
                }
            }
            SelfPet_VibrationPetItem.PoolSetData(selfPet);
            OtherPets_UIControlPool.UpdateList<IPetDisplay, VibrationPetItem>(otherPets, (s) => s.OnClck = S_OnClck);
            name.text = isLock ? m_data.Name + string.Format(ColorStringUtil.Kuohao, GameDocument.Instance.StrLib[3003]) : m_data.Name;
            Image_Activated.gameObject.SetActive(!isLock);
        }
        private void S_OnClck(int petId)
        {
            GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(petId);
        }
    }
}