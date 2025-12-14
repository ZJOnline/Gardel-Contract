using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    public class ShuraDamageRewardItem : UIControllerBase, ILoopListItem<Excel.ShuraArenaBossDamageReward>, ILoopListItem<HotfixExcel.Hotfix_ShuraArenaBossDamageReward>
    {
        [UIFieldInit("TextTiaojian")]
        public UnityEngine.UI.Text TextTiaojian;
        [UIFieldInit("ImageGet")]
        public CImage ImageGet;
        [UIFieldInit("RewardPool")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardPool_HorizontalLayoutGroup;
        [UIFieldInit("RewardPool")]
        public ETHotfix.UIControlPool RewardPool_UIControlPool;
        [UIFieldInit("ImageSelect")]
        public CImage ImageSelect;
        [UIFieldInit("RankRewardItem")]
        public CImage RankRewardItem_Image;
        [UIFieldInit("RankRewardItem")]
        public ButtonEx RankRewardItem_ButtonEx;
        
        protected override void OnAwake()
        {
            //奖励走邮件
            //RankRewardItem_ButtonEx.onClick.Add(OnGetAward);
        }

        protected override void OnShow()
        {
        }

        public void SetData(HotfixExcel.Hotfix_ShuraArenaBossDamageReward data)
        {
            //TextTiaojian.text = string.Format(GameDocument.Instance.StrLib[1871047]/*"对Boss伤害达到<color=#52cb57>{0}</color>"*/, data.damage.ToKMString());
            ShowRewards(data.damagel, data.damageh, data.reward);
        }

        public void SetData(ShuraArenaBossDamageReward data)
        {
            ShowRewards(data.damagel, data.damageh, data.reward);
        }

        private void ShowRewards(int min, int max, List<List<int>> rewards)
        {
            TextTiaojian.text = $"{min} - {max - 1}";
            ImageGet.gameObject.SetActive(false);
            ImageSelect.gameObject.SetActive(false);
            List<RewardView> list = new List<RewardView>();
            for (int i = 0; i < rewards.Count; i++)
            {
                list.Add(new RewardView(rewards[i]));
            }
            RewardPool_UIControlPool.UpdateList<RewardView, TRRI_Item>(list, (item) =>
            {
                item.SetIsGet(false);
            });
        }

        //private void OnGetAward()
        //{

        //}
    }
}
