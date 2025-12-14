using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;

namespace ETHotfix
{
    /// <summary>
    /// buff列表界面-废弃
    /// </summary>
    [UIViewModel("TrainingBuffInfoView", EnumUIType.Window)]
    public partial class TrainingBuffInfoView : UIViewModelBase
    {
        /// <summary>
        /// {pettype:TrainingBuffPetType}
        /// </summary>
        private Dictionary<int, TrainingBuffPetType> petTypes = new Dictionary<int, TrainingBuffPetType>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        public void SetBuff(List<int> buffIds)
        {
            petTypes.Clear();
            for (int i = 0; i < buffIds.Count; i++)
            {
                var buffId = buffIds[i];
                var buffCond = LogicConfigManager.Instance.BuffCondition_id[buffId];
                if (buffCond == null)
                {
                    continue;
                }

                TrainingBuffPetType buffPetType = null;
                if (!petTypes.TryGetValue(buffCond.pettype, out buffPetType))
                {
                    buffPetType = new TrainingBuffPetType((PetType)buffCond.pettype);
                    petTypes.Add(buffCond.pettype,buffPetType);
                }
                buffPetType.AddBuff(buffId);
            }

            var buffTypes = petTypes.Values.ToList();
            tip.gameObject.SetActive(buffTypes.Count == 0);
            
            parent_UIControlPool.UpdateList<TrainingBuffPetType, TrainingBuffInfoViewItem>(buffTypes);
        }
    }
}