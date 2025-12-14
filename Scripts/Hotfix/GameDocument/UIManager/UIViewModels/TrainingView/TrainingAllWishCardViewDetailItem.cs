using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Skill;
using GPCommon;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TrainingAllWishCardViewDetailItem : UIControllerBase, IUIPool<TrainingBuffPetType>
    {
        [UIFieldInit("petType")]
        public CImage petType;
        [UIFieldInit("TypeText")]
        public UnityEngine.UI.Text TypeText;
        [UIFieldInit("PropText")]
        public UnityEngine.UI.Text PropText;


        private List<Text> caches = new List<Text>();

        private Text GetTextObj(int idx)
        {
            Text pText = null;
            if (idx < caches.Count)
            {
                pText = caches[idx];
            }
            else
            {
                pText = GameObject.Instantiate(PropText, PropText.transform.parent);    
                caches.Add(pText);
            }

            return pText;
        }
        
        public void PoolSetData(TrainingBuffPetType data)
        {
            for (int i = 0; i < caches.Count; i++)
            {
                caches[i].gameObject.SetActiveEx(false);
            }
            var buffId = data.BuffDataProps[0].BuffId;
            var buffCfg = LogicConfigManager.Instance.BuffDisplayCfg_id[buffId]; 
            if (buffCfg==null)
            {
                Debug.LogError("BuffDisplayCfg not found id=" + buffId);
                return;
            }
            petType.SetSprite(buffCfg.iconbottom);

            // var buffCfg2 = LogicConfigManager.Instance.BuffCondition_id[buffId];
            // PetType petT = (PetType) buffCfg2.pettype;
            // PetClass petC = (PetClass) buffCfg2.petclass;

            TypeText.text = data.BuffPetType.GetPetTypeName();

            PropText.gameObject.SetActiveEx(false);
            for (int i = 0; i < data.BuffDataProps.Count; i++)
            {
                var buffDataProp = data.BuffDataProps[i];
                Text pText = GetTextObj(i);
                pText.gameObject.SetActiveEx(true);
                pText.text = buffDataProp.GetPropertyText();
            }
        }
    }
}