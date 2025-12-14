/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/9 10:54:03
* 文件名：PetFight_CampController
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
using FightLogic_Hotfix.Scripts.Data;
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
    /// 【本类功能简述】
    /// </summary>
    public class PetFight_CampController : UIControllerBase
    {
        [UIFieldInit("StateNode")]
        public UnityEngine.UI.GridLayoutGroup StateNode;
        [UIFieldInit("BuffGrid")]
        public UnityEngine.UI.GridLayoutGroup BuffGrid_GridLayoutGroup;
        [UIFieldInit("BuffGrid")]
        public ETHotfix.PetFight_BuffGrid BuffGrid_PetFight_BuffGrid;
        [UIFieldInit("PetFight_DedPet")]
        public ETHotfix.PetFight_DedPet PetFight_DedPet;



        private FightManager manager;
        public Vector3 notBloodPos = new Vector3(-7, -27, 0);
        public Vector3 pvpPos = new Vector3(-7, -74, 0);
        public Vector3 pvePos = new Vector3(-101.9f, -77.05f, 0);

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.FightManager;
        }
        public void SetCamp(CampEnum camp)
        {
            BuffGrid_PetFight_BuffGrid.SetData(camp);
            if (StateNode != null)
            {
                if (manager.NeedShowEnemyHpBar)
                {
                    switch (GameDocument.Instance.FightManager.BattleType)
                    {
                        case C_BattleTypeEnum.Null:
                            break;
                        case C_BattleTypeEnum.PVE:
                            StateNode.transform.localPosition = pvePos;
                            break;
                        case C_BattleTypeEnum.PVP:
                            StateNode.transform.localPosition = pvpPos;
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    StateNode.transform.localPosition = notBloodPos;
                }
            }
            PetFight_DedPet.SetCamp(camp);
        }
    }
}