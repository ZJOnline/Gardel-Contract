using ETHotfix.PetUtils;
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
using GameClass;

namespace ETHotfix
{
    public partial class ArenaInfoItem : UIControllerBase, ILoopListItem<ArenaOpponent>
    {
        [UIFieldInit("DerectUp")]
        GameObject DerectUp;
        [UIFieldInit("consumeBar")]
        ConsumeBar consumeBar;
        [UIFieldInit("Btn_Challenge")]
        Button Btn_Challenge;
        [UIFieldInit("Point")]
        Text Point;
        [UIFieldInit("Power")]
        Text Power;
        [UIFieldInit("Lvl")]
        Text Lvl;
        [UIFieldInit("Name")]
        Text Name;
        [UIFieldInit("RankNumber")]
        Text RankNumber;
        [UIFieldInit("HeadIcon")]
        PlayerHeadItem HeadIcon;
        [UIFieldInit("infoText")]
        Text infoText;
        [UIFieldInit("Defeated")]
        GameObject Defeated;
        [UIFieldInit("Tip")]
        public TextEx Tip;
        ArenaManager manager;
        ArenaOpponent info;
        protected override void OnAwake()
        {
            Btn_Challenge.onClick.Add(OnChallenge);
            manager = GameDocument.Instance.ArenaManager;
            Tip.text = GameDocument.Instance.StrLib[1303];
        }

        private void OnChallenge()
        {
            manager.TryChallenge(info.SimpleInfo.PlayerIdx,false);
        }
        void OnShowPlayerInfo(string playerId)
        {
            GameDocument.Instance.ArenaManager.RequestClaimArenaOpponentTotalInfo(playerId, (it) =>
            {
                GameDocument.Instance.UIManager.ShowUI<ArenaPlayerView>().SetInfo(it);
            });
        }
        public void SetData(ArenaOpponent data)
        {
            this.info = data;
            consumeBar.gameObject.SetActive((manager.ArenaConfig.dailyfreetimes - manager.TodayFreeChallengeTimes) <= 0);
            consumeBar.SetCfgInfo(manager.ArenaConfig.challengeconsume);
            infoText.gameObject.SetActive((manager.ArenaConfig.dailyfreetimes - manager.TodayFreeChallengeTimes) > 0);
            HeadIcon.SetInfo(info.SimpleInfo.AvatarBorder, info.SimpleInfo.Avatar, info.SimpleInfo.AvatarBorderRank, info.SimpleInfo.PlayerIdx, OnShowPlayerInfo);
            Point.text = info.SimpleInfo.Score.ToKMString();
            Lvl.text = CommonTools.GetLvlString(info.SimpleInfo.Level);
            Power.text = (info.SimpleInfo.FightAbility.ToRealAbilityNumber()).ToKMString();
            Name.text = info.SimpleInfo.Name;
            RankNumber.text = info.Ranking > 0 ? info.Ranking.ToString() : GameDocument.Instance.StrLib[1068];


            DerectUp.SetActive(info.DerectUp);
            bool contains = manager.victoryIdx.Contains(data.SimpleInfo.PlayerIdx);
            Defeated.SetActive(contains);
            Btn_Challenge.gameObject.SetActive(!contains);
        }
    }
}