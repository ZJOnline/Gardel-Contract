using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System.Linq;
using FightLogic_Hotfix.Scripts.Core.Config;

namespace ETHotfix
{
    public class GodOfWarListEntity : UIControllerBase, ILoopListItem<CrossArenaRankItem>
    {
        [UIFieldInit("rank")]
        public UnityEngine.UI.Text rankText;
        [UIFieldInit("rankImage")]
        public CImage rankImage;
        [UIFieldInit("head")]
        public CImage head_Image;
        [UIFieldInit("head")]
        public CircleImageSetter head_CircleImageSetter;
        [UIFieldInit("playerName")]
        public UnityEngine.UI.Text playerName;
        [UIFieldInit("honor")]
        public CImage honor;
        [UIFieldInit("arenaLevel")]
        public UnityEngine.UI.Text arenaLevel;
        [UIFieldInit("winStreakContent")]
        public UnityEngine.GameObject winStreakContent;
        [UIFieldInit("scoreContent")]
        public UnityEngine.GameObject scoreContent;
        [UIFieldInit("battleContent")]
        public UnityEngine.GameObject battleContent;

        //连胜榜子物体
        [UIFieldInit("winImage")]
        public CImage winImage;
        [UIFieldInit("desText")]
        public UnityEngine.UI.Text desText;
        [UIFieldInit("mostWinCountText")]
        public UnityEngine.UI.Text mostWinCountText;

        //积分榜子物体
        [UIFieldInit("roundCountText")]
        public UnityEngine.UI.Text roundCountText;
        [UIFieldInit("winRateText")]
        public UnityEngine.UI.Text winRateText;
        [UIFieldInit("scoreText")]
        public UnityEngine.UI.Text scoreText;

        //对决榜子物体
        [UIFieldInit("attackWinRateText")]
        public UnityEngine.UI.Text attackWinRateText;
        [UIFieldInit("defendWinRateText")]
        public UnityEngine.UI.Text defendWinRateText;
        [UIFieldInit("battleScoreText")]
        public UnityEngine.UI.Text battleScoreText;

        private CrossArenaRankItem data;

        protected override void OnShow()
        {
            head_CircleImageSetter.RefreshCircleShader();
        }

        public void SetData(CrossArenaRankItem data)
        {
            this.data = data;

            //设置排名
            this.rankText.gameObject.SetActiveEx(false);
            this.rankImage.gameObject.SetActiveEx(false);
            switch (data.Rank)
            {
                case 1:
                    this.rankImage.gameObject.SetActive(true);
                    this.rankImage.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm1);
                    break;
                case 2:
                    this.rankImage.gameObject.SetActive(true);
                    this.rankImage.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm2);
                    break;
                case 3:
                    this.rankImage.gameObject.SetActive(true);
                    this.rankImage.SetSprite(UISpriteLoader.UIBase._tsdxc_icon_pm3);
                    break;
                default:
                    this.rankText.gameObject.SetActiveEx(true);
                    this.rankText.text = data.Rank.ToString();
                    break;
            }

            //设置头像
            var headerConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.Head>()["id"][data.Header];
            string headerString = headerConfig != null ? headerConfig.icon : null;
            this.head_Image.SetSprite(headerString);
            this.head_CircleImageSetter.RefreshCircleShader();

            //设置玩家名字
            this.playerName.text = data.PlayerName;

            //设置荣誉等级
            var crossArenaLvConfig = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(data.HonorLv);
            if (crossArenaLvConfig != null)
            {
                this.honor.SetSprite(crossArenaLvConfig.icon);
            }

            //设置所在道场的等级
            this.arenaLevel.text = GameDocument.Instance.StrLib[82016 + data.ScienceId];
        }

        public void SetRankType(CrossArenaRankType type)
        {
            this.winStreakContent.SetActiveEx(false);
            this.scoreContent.SetActiveEx(false);
            this.battleContent.SetActiveEx(false);
            switch (type)
            {
                case CrossArenaRankType.CartScore:
                    this.scoreContent.SetActiveEx(true);
                    this.roundCountText.text = this.data.ExData.FirstOrDefault(exData => { return exData.Key == CrossArenaRankExKey.CaredScoreBattleCount; })?.Value.ToString();
                    this.winRateText.text = $"{this.data.ExData.FirstOrDefault(exData => { return exData.Key == CrossArenaRankExKey.CaredScoreWinRate; })?.Value / 10}%";//服务端为千分位
                    this.scoreText.text = this.data.RankScore.ToString();
                    break;
                case CrossArenaRankType.CartSerialWin:
                    this.winStreakContent.SetActiveEx(true);
                    //最高次数
                    int maxWinCount = this.data.ExData.FirstOrDefault(exData => { return exData.Key == CrossArenaRankExKey.CaredSerialWinMaxWinNum; })?.Value ?? 0;
                    this.mostWinCountText.text = maxWinCount.ToString();
                    //最高连胜
                    int maxStreakCount = Mathf.Clamp((int)data.RankScore, 0, 10);//图标最多十连胜
                    var imgConfig = LogicConfigManager.Instance.WinningStreakConfig_wincount[maxStreakCount];
                    this.winImage.SetSprite(imgConfig.icon);
                    this.desText.text = maxStreakCount.ToString();
                    break;
                case CrossArenaRankType.CartDuel:
                    this.battleContent.SetActiveEx(true);
                    this.attackWinRateText.text = $"{this.data.ExData.FirstOrDefault(exData => { return exData.Key == CrossArenaRankExKey.CaredDuelAttackWinRate; })?.Value / 10}%";
                    this.defendWinRateText.text = $"{this.data.ExData.FirstOrDefault(exData => { return exData.Key == CrossArenaRankExKey.CaredDuelDefendWinRate; })?.Value / 10}%";
                    this.battleScoreText.text = this.data.RankScore.ToString();
                    break;
            }
        }

    }
}
