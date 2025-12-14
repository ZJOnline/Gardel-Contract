/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/8 20:08:59
* 文件名：PetFight_GoIntoBattlePetPool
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
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Data;

namespace ETHotfix
{
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class PetFight_GoIntoBattlePetPool : UIControllerBase
    {
        [UIFieldInit("pool")]
        public ETHotfix.UIControlPool pool_UIControlPool;
        [UIFieldInit("pool")]
        public UnityEngine.UI.GridLayoutGroup pool_GridLayoutGroup;

        List<LogicPet> intoBattlPetList = new List<LogicPet>();
        List<LogicPet> petList = new List<LogicPet>();

        CampEnum campEnum;
        protected override void OnAwake()
        {
        }
        public void SetCamp(CampEnum camp)
        {
            campEnum = camp;
            intoBattlPetList.Clear();
            var list = GameDocument.Instance.FightManager.GetOnBattlePetList(campEnum);
            foreach (var item in list)
            {
                intoBattlPetList.Add(item);
            }
            UpdatePetList();
        }
        protected override void OnShow()
        {
            EventManager.Regist(EventId.PetCreate, OnPetCreate);
            EventManager.Regist(EventId.PetDead, OnPetDead);
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.PetCreate, OnPetCreate);
            EventManager.UnRegist(EventId.PetDead, OnPetDead);
        }


        private void OnPetCreate(object obj)
        {
            LogicPet pet = (LogicPet)obj;
            if (pet.Camp == campEnum)
            {
                intoBattlPetList.Add(pet);
                UpdatePetList();
            }
        }

        private void OnPetDead(object obj)
        {
            LogicPet pet = (LogicPet)obj;
            if (pet.Camp == campEnum)
            {
                intoBattlPetList.Remove(pet);
                UpdatePetList();
            }
        }

        private void UpdatePetList()
        {
            petList.Clear();
            petList.AddRange(intoBattlPetList);
            int maxNumber = GameDocument.Instance.FightManager.GetOnBattlePetMaxNum(campEnum);
            if (intoBattlPetList.Count < maxNumber)
            {
                for (int i = intoBattlPetList.Count; i < maxNumber; i++)
                {
                    petList.Add(null);
                }
            }
            pool_UIControlPool.UpdateList<LogicPet, PetFight_GoIntoBattlePetItem>(petList);
        }

    }
}