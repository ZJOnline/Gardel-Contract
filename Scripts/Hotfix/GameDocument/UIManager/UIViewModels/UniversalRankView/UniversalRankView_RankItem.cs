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
using ILRuntime.Runtime;

namespace ETHotfix
{
    public class UniversalRankView_RankItem : UIControllerBase, ILoopListItem<PetRankingInfo>, ILoopListItem<PlayerRankingInfo>
    {
        [UIFieldInit("PlayerName")]
        public Text NickNameTxt;
        [UIFieldInit("rankText")]
        public Text RankTxt;
        [UIFieldInit("Rank_Icon")]
        public Image RankIcon;
        [UIFieldInit("ArenaDan")]
        public TitleIdentifyControl ArenaDanUI;
        [UIFieldInit("IDController")]
        public RoleNewTitleItem NewTitleUI;
        [UIFieldInit("rankValue")]
        public RankActivityPage_RankValue RankValueUI;
        [UIFieldInit("AvatarController")]
        public AvatarController AvatarUI;
        [UIFieldInit("Empty")]
        public GameObject Empty;
        [UIFieldInit("Pos4")]
        public UnityEngine.GameObject Pos4;
        [UIFieldInit("Pos5")]
        public UnityEngine.GameObject Pos5;
        [UIFieldInit("Level")]
        public UnityEngine.UI.Text Level;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower;
        [UIFieldInit("CommBattlePower")]
        public UnityEngine.GameObject CommBattlePower;


        public UniversalRankView HostView => GameDocument.Instance.UIManager.GetUIViewModel<UniversalRankView>();

        PetRankingInfo dataContenxt_Pet;
        PlayerRankingInfo dataContext_Player;
        private object dataExtInfo;
        protected override void OnAwake()
        {
            AvatarUI.OnClick += AvatarUI_OnClick;

            CommBattlePower?.gameObject.SetActiveEx(false);
            Level?.gameObject.SetActiveEx(false);
        }

        private async void AvatarUI_OnClick()
        {
            if (dataContext_Player != null)
            {
                var playerId = dataContext_Player.PlayerIdx;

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
            else if (dataContenxt_Pet != null)
            {
                var detail = await MessageSendHelper.CsQuerypetdetail(
                    new CS_QueryPetDetail { PetId = dataContenxt_Pet.PetId, PlayerId = dataContenxt_Pet.PlayerId });
                PetWithPropertyInfo info = new PetWithPropertyInfo(detail.Pet, detail.GemCfgId);
                List<SimpleArtifact> simpleArtifacts = detail.Artifact.ToList();
                List<Vector2Int> addtions = PetTools.GetArtifactPropertys(detail.ArtifactAdditionKeys, detail.ArtifactAdditionValues);
                List<int> titleId = new List<int>();
                GameDocument.Instance.UIManager.ShowUI<OtherPetInforView>()
                    .SetInfo(
                    info,
                    detail.Runes.ToList(),
                    dataContenxt_Pet.PlayerAvatar,
                    dataContenxt_Pet.AvatarBorder,
                    dataContenxt_Pet.PlayerName,
                    dataContenxt_Pet.AvatarBorderRank,
                    dataContenxt_Pet.PlayerId,
                    simpleArtifacts,
                    addtions,
                    detail.NewTitleId.ToList()
                    );
            }
        }

        public void SetNullUI(int rank)
        {
            dataContenxt_Pet = null;
            dataContext_Player = null;

            NickNameTxt.text = GameDocument.Instance.StrLib[1942];
            AvatarUI.gameObject.SetActiveEx(false);
            Empty?.SetActiveEx(true);
            ArenaDanUI.gameObject.SetActiveEx(false);
            NewTitleUI.gameObject.SetActiveEx(false);
            SetRankUI(rank);
            RankValueUI.gameObject.SetActiveEx(false);
            Level.gameObject.SetActiveEx(false);
            CommBattlePower.gameObject.SetActiveEx(false);
        }

        public void SetData(PetRankingInfo data)
        {
            dataContenxt_Pet = data;
            dataContext_Player = null;

            var petConf = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][data.PetBookId];
            if (petConf != null)
            {
                NickNameTxt.text = GameDocument.Instance.StrLib[petConf.petname];
                AvatarUI.gameObject.SetActiveEx(true);
                Empty?.SetActiveEx(false);
                AvatarUI.SetData(null, petConf.petres);
            }

            ArenaDanUI.gameObject.SetActiveEx(false);
            NewTitleUI.gameObject.SetActiveEx(false);

            SetRankUI(data.Ranking);

            RankValueUI.gameObject.SetActiveEx(true);

            string prefix = null;
            if (data.Ranking <= 3)
            {
                prefix = HostView.DataContext.RankDataType.GetRankScoreDesprefix();
            }
            RankValueUI.SetRankValue(HostView.DataContext.RankDataType, data.RankingScore, prefix);
            RankTypeHandle();
        }

        public void SetData(PlayerRankingInfo data)
        {
            dataContenxt_Pet = null;
            dataContext_Player = data;
            dataExtInfo = CommonTools.GetRankingDataExtInfo(data.ExInfo);

            if (int.Parse(LoginManager.ServerIndex) != data.ServerIndex)
            {
                NickNameTxt.text = GameDocument.Instance.ArenaManager.GetContinsServerName(data.PlayerName, data.ServerIndex); ;
            }
            else
            {
                NickNameTxt.text = data.PlayerName;
            }

            ArenaDanUI.gameObject.SetActiveEx(true);
            ArenaDanUI.SetTitle(data.TitleId);
            var danStr = ArenaDanUI.LocalText_LocalizationText.text;

            NewTitleUI.gameObject.SetActiveEx(true);
            NewTitleUI.SetTitleId(data.NewTitleId);

            SetRankUI(data.Ranking);
            RankValueUI.gameObject.SetActiveEx(true);
            string prefix = null;
            if (data.Ranking <= 3)
            {
                prefix = HostView.DataContext.RankDataType.GetRankScoreDesprefix();
            }
            RankValueUI.SetRankValue(HostView.DataContext.RankDataType, data.RankingScore, prefix, danStr, data.Ranking);
            Empty?.SetActiveEx(false);
            AvatarUI.gameObject.SetActiveEx(true);
            AvatarUI.SetData(data.AvatarBorder, data.PlayerAvatar, data.AvatarBorderRank);
            RankTypeHandle();
        }
        //跨服竞技场排行榜设置
        private void RankTypeArenaGainScore()
        {
            ArenaRankingExInfo exInfo = dataExtInfo as ArenaRankingExInfo;
            if (exInfo == null)
            {
                return;
            }
            int rank = dataContext_Player != null ? dataContext_Player.Ranking : dataContenxt_Pet.Ranking;
            int lv = dataContext_Player.PlayerLv;

            ArenaDanUI.gameObject.SetActiveEx(true);
            NewTitleUI.gameObject.SetActiveEx(false);
            Level.gameObject.SetActiveEx(false);
            CommBattlePower.gameObject.SetActiveEx(true);

            // if (Pos5 != null)
            // {
            //     RankValueUI.gameObject.transform.localPosition = Pos5.transform.localPosition;
            // }

            if (rank <= 3)
            {
                Level.text = $"{GameDocument.Instance.StrLib[1971]}{lv}";
            }
            else
            {
                Level.text = $"{lv}";
            }

            BattlePower.text = exInfo.FightAbility.ToKMString();
        }
        //排行榜控件设置；竞技场排行榜特殊处理：打开竞技场排行榜时开启的控件，再次打开其他排行榜时要关闭，否则会显示重叠
        private void RankTypeReset()
        {
            Level.gameObject.SetActiveEx(false);
            CommBattlePower.SetActiveEx(false);
        }

        private void RankTypeHandle()
        {
            switch (HostView.DataContext.RankDataType)
            {
                case EnumRankingType.ErtArenaScoreLocal:
                case EnumRankingType.ErtArenaGainScore:
                    RankTypeReset();
                    RankTypeArenaGainScore();
                    break;
                //case EnumRankingType.ErtSpire:
                //    Debug.Log("ErtSpire");
                //    RankTypeReset();
                //    break;
                default:
                    RankTypeReset();
                    break;
            }
        }
        private void SetRankUI(int ranking)
        {
            if (ranking > 3)
            {
                RankIcon.gameObject.SetActiveEx(false);
                RankTxt.gameObject.SetActiveEx(true);

                RankTxt.text = ranking.ToString();
            }
            else
            {
                RankIcon.gameObject.SetActiveEx(true);
                RankTxt.gameObject.SetActiveEx(false);

                switch (ranking)
                {
                    case 1: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1); break;
                    case 2: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2); break;
                    case 3: RankIcon.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3); break;
                }
            }
        }
    }
}
