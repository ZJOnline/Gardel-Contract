using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.GameManager.MistRule;
using System.Linq;

namespace ETHotfix
{
    public class MistRuleUI_MazeRoute : UIControllerBase
    {
        [UIFieldInit("Level")]
        public UnityEngine.UI.Text Level;
        [UIFieldInit("progress")]
        public UnityEngine.UI.Text progress;
        [UIFieldInit("NextLevel")]
        public UnityEngine.UI.Text NextLevel;
        [UIFieldInit("Toward")]
        public UnityEngine.UI.Text Toward;
        [UIFieldInit("shareBtn")]
        public CImage shareBtn_Image;
        [UIFieldInit("shareBtn")]
        public ButtonEx shareBtn_ButtonEx;
        [UIFieldInit("shareBtn")]
        public UnityEngine.UI.LayoutElement shareBtn_LayoutElement;



        private MistBattleManager m_battleManager => GameDocument.Instance.MistBattleManager;

        private PlayerUnit m_localPlayer;
        private PlayerUnit LocalPlayer
        {
            get { return m_localPlayer; }
            set
            {
                m_localPlayer = value;
            }
        }
        protected override void OnAwake()
        {
            shareBtn_ButtonEx.onClick.Add(()=> 
            {
                if (mazeRule.Record.Count>0)
                {
                    GameDocument.Instance.ChatManager.SetCopy(-1, Toward.text, "#ff0000", string.Empty);
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[8865]);
                }
            });
        }

        private void MistMazeLevelChanged()
        {
            if (LocalPlayer != null && mazeRule != null)
            {
                Level.text = LocalPlayer.MazeLevel.ToString();

                if (mazeRule.Record.ContainsKey(LocalPlayer.MazeLevel + 1))
                {
                    NextLevel.text = mazeRule.Record[LocalPlayer.MazeLevel + 1].toText();
                }
                else
                {
                    NextLevel.text = GameDocument.Instance.StrLib[2293];
                }
                var item = mazeRule.GetLootItemByLevel(LocalPlayer.MazeLevel);
                if (item != null)
                {
                    progress.text = $"{item.CarriedAmount}/{item.CarryLimit}";
                }
            }
        }
        private void MistMazeTowardChanged()
        {
            var towardStr = string.Empty;
            if (mazeRule != null)
            {
               var keyOrder= mazeRule.Record.Keys.OrderBy(s=>s);
                var count = mazeRule.Record.Count;
                var i = 0;
                foreach (var item in keyOrder)
                {
                    towardStr += mazeRule.Record[item].toText();
                    if (i < count-1)
                    {
                        towardStr += GameDocument.Instance.StrLib[8868];
                    }
                    i++;
                }
            }
            shareBtn_ButtonEx.gameObject.SetActive(mazeRule.Record.Count > 0);
            Toward.text = towardStr;
        }

        private MazeRule mazeRule;
        protected override void OnShow()
        {
            var rule = GameDocument.Instance.MistBattleManager.GetCurrentMistRule();
            if (rule is MazeRule mazeRule)
            {
                this.mazeRule = mazeRule;
            }
            LocalPlayer = m_battleManager.MistEnv.LocalPlayer;
            Level.text = string.Empty;
            progress.text = string.Empty;
            NextLevel.text = string.Empty;
            Toward.text = string.Empty;
            EventManager.Regist(HotfixEventId.MistMazeTowardChanged, MistMazeTowardChanged);
            EventManager.Regist(EventId.OnMistMazeLeveChanged, MistMazeLevelChanged);
            EventManager.Regist(HotfixEventId.MistLootPackChanged, MistMazeLevelChanged);
            MistMazeTowardChanged();
            MistMazeLevelChanged();
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistMazeTowardChanged, MistMazeTowardChanged);
            EventManager.UnRegist(EventId.OnMistMazeLeveChanged, MistMazeLevelChanged);
            EventManager.UnRegist(HotfixEventId.MistLootPackChanged, MistMazeLevelChanged);
        }
    }
}
