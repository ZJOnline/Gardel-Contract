using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class CrazyBattleRecordViewItem : UIControllerBase,ILoopListItem<CrazyBattleRecord>
    {
        [UIFieldInit("teamName")]
        public UnityEngine.UI.Text teamName;
        [UIFieldInit("btn")]
        public CImage btn_Image;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        [UIFieldInit("pointNumber")]
        public UnityEngine.UI.Text pointNumber;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower;
        [UIFieldInit("CurPointValue")]
        public UnityEngine.UI.Text CurPointValue;
        [UIFieldInit("Time")]
        public TextEx Time;
        [UIFieldInit("ResultIcon")]
        public GameClass.UI.LocalizationImage ResultIcon;
        [UIFieldInit("PlayerHeadItem")]
        public ETHotfix.PlayerHeadItem PlayerHeadItem;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.Text PlayerName_Text;
        [UIFieldInit("PlayerName")]
        public UnityEngine.UI.ContentSizeFitter PlayerName_ContentSizeFitter;


        private CrazyBattleRecord crazyBattle;
        public void SetData(CrazyBattleRecord data)
        {
            crazyBattle = data;
            bool isWin = data.BattleResult == 1;
            PlayerHeadItem.SetInfo( data.OpponentAvatarBorder, data.OpponentAvatar,0);
            teamName.text = GameDocument.Instance.StrLib[102+data.Floor];
            BattlePower.text = data.PlayerAbility.ToKMString();
            PlayerName_Text.text = data.OpponentName;
            ResultIcon.SetSprite(data.BattleResult == 1 ?UISpriteLoader.UIBase2._kqzd_icon_sheng:UISpriteLoader.UIBase2._kqzd_icon_bai);
            pointNumber.text = data.ScoreChange >= 0 ? ("+" + data.ScoreChange).SetColor(Color.green) : data.ScoreChange.ToString().SetColor(Color.red);
            CurPointValue.text = data.Score.ToString();
            TimeSpan timeSpan = TimeSpan.FromMilliseconds(CommonTools.CurrentTimestamp - data.BattleTime);
            if (timeSpan.TotalHours < 1)
            {
                Time.text = GameDocument.Instance.StrLib[345];
            }
            else if (timeSpan.TotalHours < 24)
            {
                Time.text = string.Format(GameDocument.Instance.StrLib[346], (int)timeSpan.TotalHours);
            }
            else
            {
                Time.text = string.Format(GameDocument.Instance.StrLib[347], (int)timeSpan.TotalDays);
            }
        }

        protected override void OnAwake()
        {
            btn_ButtonEx.onClick.Add(()=> 
            {
                if (crazyBattle!=null)
                {
                    RecordDifferencesSetting.ShowBattleDetailView(crazyBattle.BattleRecordId);
                }
            });
        }

        protected override void OnShow()
        {
        }
    }
}
