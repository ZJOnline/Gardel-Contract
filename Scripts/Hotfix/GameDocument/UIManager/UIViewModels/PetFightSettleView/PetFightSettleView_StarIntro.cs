using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using System.Linq;
using GPCommon;

namespace ETHotfix
{
    public class PetFightSettleView_StarIntro : UIControllerBase
    {
        [UIFieldInit("starNum")]
        public Text starNum;
        [UIFieldInit("TipText")]
        public Text TipText;
        [UIFieldInit("StarIntroItemList")]
        public List<PetFightSettleView_StarIntroItem> IntroItemList;
        [UIFieldInit("rewardItemTemplate")]
        public GameObject rewardTemplate;

        private List<CommItemWithName> m_runtimeRewards = new List<CommItemWithName>();

        protected override void OnAwake()
        {
            rewardTemplate.SetActiveEx(false);
        }

        public void SetData(Dictionary<int, bool> starDict, IList<Reward> battleRewards)
        {
            int starCount = 0;
            foreach (var item in starDict)
            {
                starCount += item.Value ? 1 : 0;
            }
            starNum.text = starCount.ToString();

            TipText.text = string.Empty;
            var starStamiaRecorveyData = GameDocument.Instance.FightManager.EnemyPlayerInfo != null ?
                GameDocument.Instance.TheWarManager.ConstConfig.playerfightstarrecoverenergy :
                GameDocument.Instance.TheWarManager.ConstConfig.mosterfightstarrecoverenergy;

            foreach (var data in starStamiaRecorveyData)
            {
                if (data[0] == starCount)
                {
                    var recoverValue = data[1];
                    TipText.text = string.Format(GameDocument.Instance.StrLib[3556], recoverValue);
                    break;
                }
            }
            var starConfKeys = starDict.Keys.ToList();
            for (int i = 0; i < starConfKeys.Count; i++)
            {
                var starConfId = starConfKeys[i];
                IntroItemList[i].SetData(starConfId, starDict[starConfId]);
            }

            IntroItemList[0].gameObject.transform.parent.gameObject.SetActive(false);
            IntroItemList[0].gameObject.transform.parent.gameObject.SetActive(true);

            _updateRewards(battleRewards);
        }

        private void _updateRewards(IList<Reward> battleRewards)
        {
            for (int i = 0; i < battleRewards.Count; i++)
            {
                if (m_runtimeRewards.Count - 1 < i)
                {
                    var go = GameObject.Instantiate(rewardTemplate, rewardTemplate.transform.parent);

                    var item = AddMissingController<CommItemWithName>(go);
                    m_runtimeRewards.Add(item);
                }

                m_runtimeRewards[i].gameObject.SetActive(true);
                m_runtimeRewards[i].SetData(new RewardView(battleRewards[i]));
            }
        }
    }
}
