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
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("TrainingAllWishCardView", EnumUIType.Window)]
    public partial class TrainingAllWishCardView : UIViewModelBase
    {
        /// <summary>
        /// {pettype:TrainingBuffPetType}
        /// </summary>
        private Dictionary<int, TrainingBuffPetType> petTypes = new Dictionary<int, TrainingBuffPetType>();

        private List<int> wishQualityCount = new List<int>(){0,0,0};
        private List<Vector2Int> buffs = new List<Vector2Int>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(Hide);
            DetailBtn_ButtonEx.onClick.AddListener(OnClickDetail);
            Detail_ButtonEx.onClick.AddListener(OnClickDetailMask);
        }

        protected override void OnShow()
        {
            Detail_ButtonEx.gameObject.SetActiveEx(false);
            SetCard(GameDocument.Instance.TrainingManager.TrainWishCards);
        }

        private void OnClickDetailMask()
        {
            Detail_ButtonEx.gameObject.SetActiveEx(false);
        }

        private void OnClickDetail()
        {
            Detail_ButtonEx.gameObject.SetActiveEx(true);
            Detail_TrainingAllWishCardViewDetail.SetDetail(buffs);
        }

        private void SetCard(IList<int> ids)
        {
            for (int i = 0; i < wishQualityCount.Count; i++)
            {
                wishQualityCount[i] = 0;
            }
            buffs.Clear();
            
            List<int> cardIds = new List<int>();
            for (int i = 0; i < ids.Count; i++)
            {
                int cardId = ids[i];
                cardIds.Add(cardId);
                var cfg = LogicConfigManager.Instance.TrainingLuck_id[cardId];
                AddQualityCount(cfg.GetQuality());
                buffs.Add(new Vector2Int(cfg.buff,1));
            }
            
            cardIds.Sort(OnSortCard);
            parent_UIControlPool.UpdateList<int,TrainingWishCardItem>(cardIds);

            for (int i = 0; i < QualityTexts_Text.Count && i < wishQualityCount.Count; i++)
            {
                var text = QualityTexts_Text[i];
                text.text = "x" + wishQualityCount[wishQualityCount.Count - 1 - i];
            }

            var oPower = GameDocument.Instance.PrepareWarManager.GetOriginSelfAbility(BattleSubTypeEnum.BsteTraining);
            var power = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteTraining);
            var addPercent = oPower == 0 ? 0 : (power - oPower) / (float)oPower;
            BattlePower_Text.text = power.ToKMString();
            AddPercentText.text = Mathf.CeilToInt(addPercent).ToString("P");
        }

        private void AddQualityCount(int quality)
        {
            if (quality > wishQualityCount.Count) return;
            
            wishQualityCount[quality - 1] += 1;
        }

        private int OnSortCard(int x, int y)
        {
            var cfgX = LogicConfigManager.Instance.TrainingLuck_id[x];
            var cfgY = LogicConfigManager.Instance.TrainingLuck_id[y];
            return cfgY.grade.CompareTo(cfgX.grade);
        }
    }
}