using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using Excel;

namespace ETHotfix
{
    public class CrazyDuelOtherChallengeViewTeamItem : UIControllerBase, ILoopListItem<CrazyDuelChallengInfo>
    {
        [UIFieldInit("BuffGrid")]
        public ETHotfix.UIControlPool BuffGrid_UIControlPool;
        [UIFieldInit("BuffGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup BuffGrid_HorizontalLayoutGroup;
        [UIFieldInit("PassNode")]
        public UnityEngine.GameObject PassNode;
        [UIFieldInit("LockNode")]
        public UnityEngine.GameObject LockNode;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        [UIFieldInit("BattleBtn")]
        public CImage BattleBtn_Image;
        [UIFieldInit("BattleBtn")]
        public ButtonEx BattleBtn_ButtonEx;
        [UIFieldInit("NoBuffItem")]
        public CImage NoBuffItem_Image;
        [UIFieldInit("NoBuffItem")]
        public UnityEngine.UI.HorizontalLayoutGroup NoBuffItem_HorizontalLayoutGroup;
        [UIFieldInit("ImageAward")]
        public CImage ImageAward;
        [UIFieldInit("TextNum")]
        public GameClass.UI.LocalizationTextEx TextNum;


        public Action<CrazyDuelOtherChallengeViewTeamItem> clickAction;

        public CrazyDuelChallengInfo crazyDuel;
        public void SetData(CrazyDuelChallengInfo data)
        {
            crazyDuel = data;
            PassNode.gameObject.SetActive(data.BattleFloor + 1 > data.Floor);
            LockNode.gameObject.SetActive(data.BattleFloor + 1 < data.Floor);
            BattleBtn_ButtonEx.gameObject.SetActive(data.BattleFloor + 1 == data.Floor);
            BattlePower_Text.text = data.Ability.ToKMString();
            BuffGrid_UIControlPool.UpdateList<int, BossTowerBuffItem>(data.bufflist);
            NoBuffItem_Image.gameObject.SetActive(data.bufflist.Count == 0);
            var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrazyDuelFloor>()["floor"][data.Floor];
            if(cfg.fightreward.Count > 0)
            {
                RewardView rv = new RewardView(cfg.fightreward[0]);
                ImageAward.SetSprite(rv.Icon);
                TextNum.text = "+" + rv.Num;
            }
        }

        protected override void OnAwake()
        {
            BattleBtn_ButtonEx.onClick.Add(() =>
            {
                clickAction?.Invoke(this);
            });
        }
    }
}
