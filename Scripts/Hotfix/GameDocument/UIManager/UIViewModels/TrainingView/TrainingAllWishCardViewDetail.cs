using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;

namespace ETHotfix
{
    public class TrainingAllWishCardViewDetail : UIControllerBase
    {
        [UIFieldInit("DetailList")]
        public UnityEngine.UI.GridLayoutGroup DetailList_GridLayoutGroup;
        [UIFieldInit("DetailList")]
        public ETHotfix.UIControlPool DetailList_UIControlPool;

        private Dictionary<int, TrainingBuffPetType> petTypes = new Dictionary<int, TrainingBuffPetType>();

        public void SetDetail(List<Vector2Int> buffs)
        {
            petTypes.Clear();
            for (int i = 0; i < buffs.Count; i++)
            {
                var buffId = buffs[i].x;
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

            DetailList_UIControlPool.UpdateList<TrainingBuffPetType,TrainingAllWishCardViewDetailItem>(buffTypes);
        }
    }
}