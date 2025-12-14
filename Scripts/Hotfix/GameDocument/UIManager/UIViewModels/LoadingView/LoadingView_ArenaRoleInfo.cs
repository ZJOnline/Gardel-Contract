using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;
using System.Collections;
using FightLogic_Hotfix.Scripts.Data;
using System;
using ETHotfix.PetUtils;
using GPCommon;

namespace ETHotfix
{
    public class LoadingView_ArenaRoleInfo : UIControllerBase
    {
        [UISerializable]
        public bool IsSelf;

        [UIFieldInit("head")]
        public AvatarController Avatar;
        [UIFieldInit("RoleName")]
        public Text RoleName;
        [UIFieldInit("ServerName")]
        public Text ServerName;
        [UIFieldInit("scroeValue")]
        public Text ScroeValue;
        [UIFieldInit("BattlePower")]
        public Text BattlePower;
        [UIFieldInit("RankValue")]
        public Text RankValue;
        [UIFieldInit("Rank")]
        public GameObject RankNode;
        [UIFieldInit("CommBattlePower")]
        public GameObject BattlePowerNode;
        [UIFieldInit("ScoreNode")]
        public GameObject ArenaScoreNode;
        [UIFieldInit("mistScoreNode")]
        public GameObject MistScoreNode;
        [UIFieldInit("MistscroeValue")]
        public Text MistscroeValue;
        [UIFieldInit("TitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl TitleIdentifyControl;
        [UIFieldInit("NewTitleEffectNode")]
        public Transform NewTitleNode;

        private UIEffectObject newTitleEffect;

        protected override void OnShow()
        {
            RankNode.SetActive(false);
            BattlePowerNode.SetActive(false);
            ArenaScoreNode.SetActive(false);
            MistScoreNode.SetActive(false);

            SetData(IsSelf ? GameDocument.Instance.FightManager.SelfPlayerInfo : GameDocument.Instance.FightManager.EnemyPlayerInfo,
                GameDocument.Instance.FightManager.BattleSubType);
        }

        private void SetData(C_BattlePlayerInfo playerInfo, BattleSubTypeEnum battleSubType)
        {
            var playMode = GameDocument.Instance.FightManager.PlayMode;

            if (playerInfo == null) return;

            TitleIdentifyControl.gameObject.SetActiveEx(false);

            switch (GameDocument.Instance.FightManager.BattleSubType)
            {
                case BattleSubTypeEnum.BsteMistForest:
                case BattleSubTypeEnum.BsteArena:
                    RankNode.SetActive(true);
                    BattlePowerNode.SetActive(true);
                    ArenaScoreNode.SetActive(true);
                    ScroeValue.text = getPlayerExtDataTxt(playerInfo, PlayerExtDataEnum.PedeArenaScore).ToString();
                    var arenaRank = getPlayerExtDataTxt(playerInfo, PlayerExtDataEnum.PedeArenaRank);
                    if (arenaRank < 1)
                        RankValue.text = GameDocument.Instance.StrLib[1068];
                    else
                        RankValue.text = arenaRank.ToString();
                    TitleIdentifyControl.SetTitle(playerInfo.playerBaseInfo.titleId);
                    TitleIdentifyControl.gameObject.SetActiveEx(true);
                    break;
                //case BattleSubTypeEnum.BsteMistForest:
                //RankNode.SetActive(true);
                //BattlePowerNode.SetActive(true);
                //MistScoreNode.SetActive(true);
                //MistscroeValue.text = getPlayerExtDataTxt(playerInfo, PlayerExtDataEnum.PedeMistForestScore).ToString();
                //var mistRank = getPlayerExtDataTxt(playerInfo, PlayerExtDataEnum.PedeMistForestTransRank);
                //if (mistRank < 1)
                //    RankValue.text = GameDocument.Instance.StrLib[1068];
                //else
                //    RankValue.text = mistRank.ToString();
                //break;
                case BattleSubTypeEnum.BsteMineFight:
                    BattlePowerNode.SetActive(true);
                    break;
                case BattleSubTypeEnum.BsteMatchArenaLeitai:
                    BattlePowerNode.SetActive(true);
                    break;
            }

            Avatar.SetData(playerInfo.playerBaseInfo.avatarBorder, playerInfo.playerBaseInfo.avatar, playerInfo.playerBaseInfo.avatarBorderRank);
            RoleName.text = GameDocument.Instance.FightManager.GetPlayerName(playerInfo.playerBaseInfo);
            var serverName = GameDocument.Instance.LoginManager.GetServerNameByIndex((int)getPlayerExtDataTxt(playerInfo, PlayerExtDataEnum.PedeServerIndex));
            ServerName.text = string.IsNullOrEmpty(serverName) ? string.Empty : $"-{serverName}";

            long totalBattlePower = GetTotalPower(playerInfo, battleSubType, playMode);
            BattlePower.text = totalBattlePower.ToKMString();
            if (IsSelf)
            {
                if (CommonTools.IsShowFightNumberLog) CommonTools.ShowFightNumberLog("loading fightNumber =>" + totalBattlePower);
            }

            if (newTitleEffect != null)
            {
                ReleaseUIEffect(newTitleEffect);
            }
            var newTitleConfig = GameDocument.Instance.TitleManager.GetTitleCfg(playerInfo.playerBaseInfo.newTitleId);
            if (newTitleConfig != null)
            {
                CreateUIEffect(newTitleConfig.samllprefab, NewTitleNode);
            }
        }

        private long getPlayerExtDataTxt(C_BattlePlayerInfo playerInfo, PlayerExtDataEnum extType)
        {
            if (playerInfo == null || playerInfo.playerExtDataDict == null) return 0;

            playerInfo.playerExtDataDict.TryGetValue((int)extType, out long value);
            return value;
        }

        private long GetTotalPower(C_BattlePlayerInfo playerInfo, BattleSubTypeEnum battleSubType, BattlePlayMode playMode)
        {
            if (playerInfo.camp == GameDocument.Instance.FightManager.SelfCamp
                && playMode != BattlePlayMode.Watch && playMode != BattlePlayMode.ServerPlayback)
            {
                return GetLocalSelfTotalPower(playerInfo, battleSubType);
            }
            else
            {
                return GetServerTotalPower(playerInfo);
            }
        }

        private long GetLocalSelfTotalPower(C_BattlePlayerInfo playerInfo, BattleSubTypeEnum battleSubType)
        {
            return GameDocument.Instance.PrepareWarManager.GetSelfAbility(battleSubType);
        }

        private long GetServerTotalPower(C_BattlePlayerInfo playerInfo)
        {
            long totalBattlePower = 0;
            foreach (var petInfo in playerInfo.petList)
            {
                totalBattlePower += petInfo.ability;
            }
            return totalBattlePower;
        }
    }
}
