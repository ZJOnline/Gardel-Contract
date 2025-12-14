using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Collections.Generic;
using ETModel.Proto;

namespace ETHotfix
{
    public class FootHoldInspector_FormNode : UIControllerBase
    {
        [UIFieldInit("FormPetGrid")]
        public GridLayoutGroup gridLayout;
        [UIFieldInit("BattlePower")]
        public Text BattlePowerTxt;
        [UIFieldInit("PetItemTemplate")]
        public GameObject PetItemTemplate;
        [UIFieldInit("BuffPlusNode")]
        public TheWarBuffPlusDescribtor BuffPlusDes;

        protected override void OnAwake()
        {
            PetItemTemplate.gameObject.SetActiveEx(false);
        }

        private Queue<FootHoldInspector_FormPetItem> m_petItemUIPool = new Queue<FootHoldInspector_FormPetItem>();
        private List<FootHoldInspector_FormPetItem> m_runtimePetItems = new List<FootHoldInspector_FormPetItem>();

        public void SetData(LogicCell_FootHold footHold, WarPetData stationPet)
        {
            for (int i = 0; i < m_runtimePetItems.Count; i++)
            {
                m_runtimePetItems[i].gameObject.SetActiveEx(false);
                m_petItemUIPool.Enqueue(m_runtimePetItems[i]);
            }
            m_runtimePetItems.Clear();

            if (stationPet == null)
                BuffPlusDes.gameObject.SetActiveEx(false);
            else
            {
                BuffPlusDes.gameObject.SetActiveEx(true);
                BuffPlusDes.SetData(footHold, stationPet);
            }

            var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(footHold.FightMakeId);
            long battlePower = FightPowerUtils.GetFightMakeSumFight(footHold.FightMakeId, 1,footHold.GetFormBuffs());
            BattlePowerTxt.text = battlePower.ToKMString();

            for (int i = 0; i < enemys.Count; i++)
            {
                var enemy = enemys[i];
                if (enemy.isBoss) continue;

                FootHoldInspector_FormPetItem itemUI = null;
                if (m_petItemUIPool.Count == 0)
                {
                    var go = GameObject.Instantiate(PetItemTemplate, gridLayout.transform);
                    itemUI = AddMissingController<FootHoldInspector_FormPetItem>(go);
                }
                else
                {
                    itemUI = m_petItemUIPool.Dequeue();
                }
                itemUI.gameObject.SetActiveEx(true);
                itemUI.SetPet(enemy, footHold);
                m_runtimePetItems.Add(itemUI);
            }
        }
    }
}
