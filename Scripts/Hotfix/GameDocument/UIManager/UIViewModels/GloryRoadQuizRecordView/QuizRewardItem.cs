using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GameClass.UI;
using GPCommon;

namespace ETHotfix
{
    public class QuizRewardItem : UIControllerBase, ILoopListItem<GloryBettingManul.BettingRecord>
    {
        public static readonly Color COLOR_RED = "#ff2a2aff".ToColor();
        public static readonly Color COLOR_GREEN = "#42ff46ff".ToColor();

        [UIFieldInit("Player_L")]
        public AvatarController Player_L;
        [UIFieldInit("Player_R")]
        public AvatarController Player_R;
        [UIFieldInit("NickName_L")]
        public Text NickName_L;
        [UIFieldInit("NickName_R")]
        public Text NickName_R;
        [UIFieldInit("RoleNewTitleItem_L")]
        public RoleNewTitleItem newTitle_L;
        [UIFieldInit("RoleNewTitleItem_R")]
        public RoleNewTitleItem newTitle_R;
        [UIFieldInit("ResultIcon_L")]
        public LocalizationImage resultIcon_L;
        [UIFieldInit("ResultIcon_R")]
        public LocalizationImage resultIcon_R;
        [UIFieldInit("ScheduleName")]
        public Text ScheduleName;
        [UIFieldInit("PlayButton")]
        public Button PlayBtn;
        [UIFieldInit("CurrentcyIcon")]
        public Image incomingIcon;
        [UIFieldInit("Value")]
        public Text incomingNum;
        [UIFieldInit("result")]
        public Text resultTxt;
        [UIFieldInit("noData_L")]
        public GameObject noData_L;
        [UIFieldInit("noData_R")]
        public GameObject noData_R;
        [UIFieldInit("hasData_L")]
        public GameObject hasData_L;
        [UIFieldInit("hasData_R")]
        public GameObject hasData_R;

        private NodePlayerInfo leftPlayer;
        private NodePlayerInfo rightPlayer;
        long battleRecordId;
        protected override void OnAwake()
        {
            PlayBtn.onClick.Add(OnClickPlay);
            Player_L.OnClick += Player_L_OnClick;
            Player_R.OnClick += Player_R_OnClick;
        }

        private void Player_R_OnClick()
        {
            var playerId = rightPlayer.PlayerIdx;

            if (GameDocument.Instance.PlayerManager.PlayerId == playerId)
            {
                var view = GameDocument.Instance.UIManager.ShowUI<RoleInfo>();
            }
            else
            {
                GameDocument.Instance.PlayerManager.QueryPlayerInfo(playerId, (baseInfo) =>
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                    view.SetInfo(baseInfo);
                });
            }
        }

        private void Player_L_OnClick()
        {
            var playerId = leftPlayer.PlayerIdx;

            if (GameDocument.Instance.PlayerManager.PlayerId == playerId)
            {
                var view = GameDocument.Instance.UIManager.ShowUI<RoleInfo>();
            }
            else
            {
                GameDocument.Instance.PlayerManager.QueryPlayerInfo(playerId, (baseInfo) =>
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                    view.SetInfo(baseInfo);
                });
            }
        }

        public void SetData(GloryBettingManul.BettingRecord data)
        {
            battleRecordId = data.BattleRecordId;
            leftPlayer = data.Left;
            rightPlayer = data.Right;

            if (leftPlayer != null)
            {
                noData_L.SetActiveEx(false);
                hasData_L.SetActiveEx(true);

                Player_L.SetData(leftPlayer.AvatarBorder, leftPlayer.Avatar, leftPlayer.AvatarBorderRank);
                NickName_L.text = leftPlayer.Name;
                newTitle_L.SetTitleId(leftPlayer.NewTitleId);
                resultIcon_L.SetSprite(data.IsWinner(leftPlayer) ? UISpriteLoader.UIBase2._kqzd_icon_sheng : UISpriteLoader.UIBase2._kqzd_icon_bai);
            }
            else
            {
                noData_L.SetActiveEx(true);
                hasData_L.SetActiveEx(false);
            }
            if (rightPlayer != null)
            {
                noData_R.SetActiveEx(false);
                hasData_R.SetActiveEx(true);

                Player_R.SetData(rightPlayer.AvatarBorder, rightPlayer.Avatar, rightPlayer.AvatarBorderRank);
                NickName_R.text = rightPlayer.Name;
                newTitle_R.SetTitleId(rightPlayer.NewTitleId);
                resultIcon_R.SetSprite(data.IsWinner(rightPlayer) ? UISpriteLoader.UIBase2._kqzd_icon_sheng : UISpriteLoader.UIBase2._kqzd_icon_bai);
            }
            else
            {
                noData_R.SetActiveEx(true);
                hasData_R.SetActiveEx(false);
            }

            ScheduleName.text = data.NameOfMatch;
            incomingIcon.SetSprite(data.BettingIncoming.Icon);
            incomingNum.text = data.BettingIncoming.Num.ToKMString();
            incomingNum.color = data.IsWin ? COLOR_GREEN : COLOR_RED;
            resultTxt.color = incomingNum.color;
            resultTxt.text = GameDocument.Instance.StrLib[data.IsWin ? 9268 : 9269];
        }

        private void OnClickPlay()
        {
            if (battleRecordId == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[9275]);
                return;
            }
            RecordDifferencesSetting.ShowBattleDetailView(battleRecordId);
        }
    }
}
