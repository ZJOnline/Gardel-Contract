using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using GPCommon;

namespace ETHotfix
{
    public class PetFightSettleView_TheWarSugestion : UIControllerBase
    {
        [UIFieldInit("SuggestionItem_Junbei")]
        public Button TheWarEquipButton;
        [UIFieldInit("ItemTemplate")]
        public GameObject RewardTemplate;

        private List<CommItemWithName> m_runtimeRewards = new List<CommItemWithName>();

        protected override void OnAwake()
        {
            RewardTemplate.gameObject.SetActiveEx(false);
            TheWarEquipButton.onClick.Add(OnClickEquipButton);
        }

        private void OnClickEquipButton()
        {
            var uiHost = GameDocument.Instance.UIManager.GetUIViewModel<PetFightSettleView>();
            uiHost.BackState = PetFightSettleView.BackStateEnum.TheWarEquip;
            uiHost.ExitBattleScene();
        }

        public void SetRewards(IList<Reward> battleRewards)
        {
            _updateRewards(battleRewards);
        }

        private void _updateRewards(IList<Reward> battleRewards)
        {
            for (int i = 0; i < battleRewards.Count; i++)
            {
                if (m_runtimeRewards.Count - 1 < i)
                {
                    var go = GameObject.Instantiate(RewardTemplate, RewardTemplate.transform.parent);

                    var item = AddMissingController<CommItemWithName>(go);
                    m_runtimeRewards.Add(item);
                }

                m_runtimeRewards[i].gameObject.SetActive(true);
                m_runtimeRewards[i].SetData(new RewardView(battleRewards[i]));
            }
        }
    }
}
