/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/8 19:28:25
* 文件名：PetFight_GoIntoBattlePetItem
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
using FightLogic_Hotfix.Scripts.LogicObject;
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
    /// 上阵宠物
    /// </summary>
    public class PetFight_GoIntoBattlePetItem : UIControllerBase, IUIPool<LogicPet>
    {
        [UIFieldInit("PetItem")]
        public CImage PetItem;
        [UIFieldInit("AvatarIcon")]
        public CImage AvatarIcon_Image;
        [UIFieldInit("AvatarIcon")]
        public CircleImageSetter AvatarIcon_CircleImageSetter;
        [UIFieldInit("AvatarIcon")]
        public ETHotfix.AvatarIcon_CircleImageControl AvatarIcon_AvatarIcon_CircleImageControl;
        [UIFieldInit("blood")]
        public UnityEngine.UI.Slider blood;
        [UIFieldInit("UnBattle")]
        public CImage UnBattle;

        LogicPet m_data;
        protected override void OnShow()
        {
            EventManager.Regist(EventId.PetHpChange, OnPetHpChange);
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.PetHpChange, OnPetHpChange);
        }

        public void PoolSetData(LogicPet data)
        {
            m_data = data;
            bool hasPet = m_data != null;
            UnBattle.gameObject.SetActive(!hasPet);
            PetItem.gameObject.SetActive(hasPet);
            if (hasPet)
            {
                var icon = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(m_data.PetCfgId).petres;
                AvatarIcon_Image.SetSprite(icon);
                blood.value = (float)m_data.CurHp / (float)m_data.MaxHp;
                AvatarIcon_AvatarIcon_CircleImageControl.Show();
                AvatarIcon_AvatarIcon_CircleImageControl.SetIcon(icon);
            }
            else
            {
                AvatarIcon_AvatarIcon_CircleImageControl.Hide();
            }
        }



        private void OnPetHpChange(object obj)
        {
            LogicPet pet = (LogicPet)obj;
            if (pet == m_data)
            {
                blood.value = (float)m_data.CurHp / (float)m_data.MaxHp;
            }
        }

    }
}