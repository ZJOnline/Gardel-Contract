using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using Excel;
using System.Linq;
using System.Collections.Generic;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class QualifyingRankView_RankItem : UIControllerBase, ILoopListItem<PlayerRankingInfo>
    {
        [UIFieldInit("DanText")]
        public UnityEngine.UI.Text DanText;
        [UIFieldInit("NickName")]
        public UnityEngine.UI.Text NickName;
        [UIFieldInit("Rank_Img")]
        public CImage Rank_Img;
        [UIFieldInit("Rank_Txt")]
        public UnityEngine.UI.Text Rank_Txt;
        [UIFieldInit("ScoreText")]
        public UnityEngine.UI.Text ScoreText;
        [UIFieldInit("TeamText")]
        public TextEx TeamText_TextEx;
        [UIFieldInit("TeamText")]
        public ButtonEx TeamText_ButtonEx;
        [UIFieldInit("WinLostText")]
        public UnityEngine.UI.Text WinLostText;



        
        PlayerRankingInfo data;
        private QualifyingManager mgr;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.QualifyingManager;
            TeamText_ButtonEx.onClick.Add(OnClickTeam);
        }

        private void OnClickTeam()
        {
            // mgr.ReqMatchArenaLastBattleTeam();
            
            mgr.ReqMatchArenaLastBattleTeam(data.PlayerIdx, (baseInfo) =>
            {
                var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                view.SetInfo(baseInfo);
            });            
        }

        // private async void AvatarUI_OnClick()
        // {
        //     if (data != null)
        //     {
        //         var playerId = data.SimpleInfo.PlayerIdx;
        //
        //         if (GameDocument.Instance.PlayerManager.PlayerId == playerId)
        //         {
        //             var view = GameDocument.Instance.UIManager.ShowUI<RoleInfo>();
        //         }
        //         else
        //         {
        //             GameDocument.Instance.PlayerManager.QueryPlayerInfo(playerId, (baseInfo) =>
        //             {
        //                 var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
        //                 view.SetInfo(baseInfo);
        //             });
        //         }
        //     }
        // }
        
        public void SetData(PlayerRankingInfo data)
        {
            this.data = data;

            NickName.text = data.PlayerName;
            DanText.text = data.MatchArenaExtendInfo.DanId.ToString();
            ScoreText.text = data.RankingScore.ToString();
            WinLostText.text = $"{data.MatchArenaExtendInfo.WinCount}/{data.MatchArenaExtendInfo.FailedCount}"; 
            SetRankUI(data.Ranking);
        }

        private void SetRankUI(int ranking)
        {
            if (ranking > 3)
            {
                Rank_Img.gameObject.SetActiveEx(false);
                Rank_Txt.gameObject.SetActiveEx(true);

                Rank_Txt.text = ranking.ToString();
            }
            else
            {
                Rank_Img.gameObject.SetActiveEx(true);
                Rank_Txt.gameObject.SetActiveEx(false);

                switch (ranking)
                {
                    case 1: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: Rank_Img.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
        }
    }
}
