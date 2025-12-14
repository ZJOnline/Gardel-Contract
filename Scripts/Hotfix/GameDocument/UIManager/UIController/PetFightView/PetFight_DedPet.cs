/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/20 19:17:02
* 文件名：PetFight_DedPet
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
    /// 战斗界面死亡宠物展示
    /// </summary>
    public class PetFight_DedPet : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("pool")]
        public UnityEngine.UI.VerticalLayoutGroup pool_VerticalLayoutGroup;
        [UIFieldInit("pool")]
        public UnityEngine.UI.ContentSizeFitter pool_ContentSizeFitter;

        CampEnum m_camp;
        /// <summary>
        /// 宠物数据
        /// </summary>
        List<LogicPet> logicPets = new List<LogicPet>();
        /// <summary>
        /// 自动消失时间
        /// </summary>
        float autoDisappearTime = 0.5f;
        Dictionary<LogicPet, float> createTimeDic = new Dictionary<LogicPet, float>();
        /// <summary>
        /// 需要消失的宠物
        /// </summary>
        List<LogicPet> needDisapear = new List<LogicPet>();
        /// <summary>
        /// 刷新频率
        /// </summary>
        float refreshFrequency = 0.1f;
        private float lastTime;
        List<PetFight_BattleDedPetItem> freePetFightList = new List<PetFight_BattleDedPetItem>();
        Dictionary<LogicPet, PetFight_BattleDedPetItem> Logic_ItemDic = new Dictionary<LogicPet, PetFight_BattleDedPetItem>();
        protected override void OnAwake()
        {
        }
        private void RefreshIndex()
        {
            for (int i = 0, num = logicPets.Count; i < num; i++)
            {
                var pet = logicPets[i];
                if (Logic_ItemDic.ContainsKey(pet))
                {
                    Logic_ItemDic[pet].gameObject.transform.SetSiblingIndex(i);
                }
            }
        }

        private void OnDead(object pet)
        {
            if (pet is LogicPet logicPet)
            {
                if (logicPet.Camp == m_camp)
                {
                    logicPets.Add(logicPet);

                    if (logicPets.Count > 2)
                    {
                        var key = logicPets[0];
                        RemovePet(key);
                    }
                    AddPet(logicPet);
                    RefreshIndex();

                }
            }
        }
        void RemovePet(LogicPet logicPet)
        {
            if (Logic_ItemDic.ContainsKey(logicPet))
            {
                var petItem = Logic_ItemDic[logicPet];
                Logic_ItemDic.Remove(logicPet);
                freePetFightList.Add(petItem);
                petItem.Hide();
            }
            logicPets.Remove(logicPet);
            if (createTimeDic.ContainsKey(logicPet))
                createTimeDic.Remove(logicPet);
        }
        public void AddPet(LogicPet logicPet)
        {
            PetFight_BattleDedPetItem petItem = null;
            if (freePetFightList.Count > 0)
            {
                petItem = freePetFightList[0];
                freePetFightList.RemoveAt(0);
            }
            else
            {
                petItem = CreateChildController<PetFight_BattleDedPetItem>(AssetList.PetFight_BattleDedPetItem, pool_VerticalLayoutGroup.gameObject.transform);
            }
            petItem.Show();
            petItem.PoolSetData(logicPet);
            Logic_ItemDic.Add(logicPet, petItem);
            if (!createTimeDic.ContainsKey(logicPet))
            {
                createTimeDic.Add(logicPet, Time.time);
            }
            else
            {
                createTimeDic[logicPet] = Time.time;
            }
        }
        public void FreeAllPet()
        {
            foreach (var item in Logic_ItemDic)
            {
                freePetFightList.Add(item.Value);
                item.Value.Hide();
            }
            Logic_ItemDic.Clear();
            logicPets.Clear();
            createTimeDic.Clear();
        }
        protected override void OnShow()
        {
            FreeAllPet();
            EventManager.Regist(EventId.PetDead, OnDead);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.PetDead, OnDead);
        }

        public void SetCamp(CampEnum camp)
        {
            m_camp = camp;
        }

        public void OnUpdate()
        {
            if (Time.time - lastTime > refreshFrequency)
            {
                lastTime = Time.time;
                needDisapear.Clear();
                foreach (var item in createTimeDic)
                {
                    if (Time.time - item.Value > autoDisappearTime)
                    {
                        needDisapear.Add(item.Key);
                    }
                }                
                foreach (var item in needDisapear)
                {
                    RemovePet(item);
                }
                if (needDisapear.Count > 0)
                    RefreshIndex();
            }
        }
    }
}