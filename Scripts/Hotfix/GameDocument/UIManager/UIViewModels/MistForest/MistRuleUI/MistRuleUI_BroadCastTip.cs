using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using Excel;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MistRuleUI_BroadCastTip : UIControllerBase
    {
        [UIFieldInit("TipContent")]
        public GameObject TipContent;
        [UIFieldInit("layout")]
        public Transform TipLayout;

        protected override void OnAwake()
        {
            TipContent.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MistBattleManager.OnBroadCastTip += OnBroadCastTip;
            EventManager.Regist(HotfixEventId.MistErrorBroadcastTextAdd, OnErrorBroadCast);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MistBattleManager.OnBroadCastTip -= OnBroadCastTip;
            EventManager.UnRegist(HotfixEventId.MistErrorBroadcastTextAdd, OnErrorBroadCast);

            GameDocument.Instance.BroadcastManager.RemoveCastByFlag(CommonTools.BroadcastFlagType.Mist);
        }

        private void SetBroadcast(string content)
        {
            GameDocument.Instance.BroadcastManager.RemoveCastByFlag(CommonTools.BroadcastFlagType.Mist);
            //以跑马灯形式展示
            var broadcast = new Broadcast(1, content, CommonTools.BroadcastFlagType.Mist);
            broadcast.broadcastType = CommonTools.BroadcastType.EMS_Mist;
            GameDocument.Instance.BroadcastManager.AddBroadCastTip(broadcast);
        }

        private void OnErrorBroadCast(object errorEnum_obj, object paramArray_obj)
        {
            if (errorEnum_obj is EnumErrorOp errorOp)
            {
                var param = paramArray_obj as int[];

                SetErrorBroadcast(errorOp, param);
            }
        }

        private void OnBroadCastTip(EnumMistTipsType tipType, IList<MistTipsParma> tipParam)
        {
            var paramList = tipParam.Select(p => p.GetValue()).ToArray();
            try
            {
                string content = string.Empty;
                switch (tipType)
                {
                    case EnumMistTipsType.EmttBeyondBossTimeForTouchKey:
                        content = GameDocument.Instance.StrLib[2337];
                        TipsView.ShowTipsView(content);
                        break;
                    case EnumMistTipsType.EmttBeyondBossTimeForTouchPlayer:
                        content = GameDocument.Instance.StrLib[2338];
                        TipsView.ShowTipsView(content);
                        break;
                    case EnumMistTipsType.EmttBeyondDailyGainBagCount:
                        content = GameDocument.Instance.StrLib[2339];
                        TipsView.ShowTipsView(content);
                        break;
                    case EnumMistTipsType.EmttKillPlayer:
                        content = string.Format(GameDocument.Instance.StrLib[2340], paramList);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttKillPlayerWithKey:
                        content = string.Format(GameDocument.Instance.StrLib[2341], paramList);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttPickupBox:
                        {
                            var playerName = (string)paramList[0];
                            var boxRewardConfId = (int)paramList[1];
                            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistBox>()["rewardid"][boxRewardConfId];
                            var boxNameId = config.boxname;
                            var boxName = GameDocument.Instance.StrLib[boxNameId];
                            boxName = boxName.SetNameByQuality(config.qualitylevel);
                            content = string.Format(GameDocument.Instance.StrLib[2342], playerName, boxName);
                            SetBroadcast(content);
                            if (playerName == GameDocument.Instance.MistBattleManager.LocalPlayerInfo.PlayerName)
                            {
                                TipsView.ShowTipsView(GameDocument.Instance.StrLib[6266]);
                            }
                        }
                        break;
                    case EnumMistTipsType.EmttTerminateKill:
                        content = string.Format(GameDocument.Instance.StrLib[2343], paramList);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttOpenBossKey:
                        content = string.Format(GameDocument.Instance.StrLib[2045], paramList);
                        SetBroadcast(content);
                        var showPos = new Vector2((float)((int)tipParam[1].GetValue()), (float)((int)tipParam[2].GetValue()));
                        EventManager.Dispatch(HotfixEventId.MistShowBossKeyPos, showPos);
                        break;
                    case EnumMistTipsType.EmttWantedPlayer:
                        content = string.Format(GameDocument.Instance.StrLib[5108], paramList);
                        SetBroadcast(content);
                        var pos = new Vector2((float)((int)tipParam[1].GetValue()), (float)((int)tipParam[2].GetValue()));
                        EventManager.Dispatch(HotfixEventId.MistMapWantedPlayerChanged, pos);
                        break;
                    case EnumMistTipsType.EmttBossKeyAppear:
                        content = GameDocument.Instance.StrLib[2046];
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttContinualKill:
                        content = string.Format(GameDocument.Instance.StrLib[2047], paramList);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttKillBossFailed:
                        content = GameDocument.Instance.StrLib[2048];
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttKillBossSuccess:
                        content = string.Format(GameDocument.Instance.StrLib[2049], paramList);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttTeammateKillBossSuccess:
                        content = string.Format(GameDocument.Instance.StrLib[2050], paramList);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttCallerExitMist:
                        content = GameDocument.Instance.StrLib[1781];
                        TipsView.ShowTipsView(content);
                        break;
                    case EnumMistTipsType.EmttPvpModeCannotBeCalledInSafeRegion:
                        content = GameDocument.Instance.StrLib[1860];
                        TipsView.ShowTipsView(content);
                        break;
                    case EnumMistTipsType.EmttBossKeyCannotBeCalledInSafeRegion:
                        content = GameDocument.Instance.StrLib[1859];
                        TipsView.ShowTipsView(content);
                        break;
                    case EnumMistTipsType.EmttItemUsed:
                        var itemConf = GameDocument.Instance.ExcelLoader.GetExcelData<MistItem>()["itemid"][paramList[1]];
                        string itemName = string.Empty;
                        if (itemConf != null)
                        {
                            var itemColor = CommonTools.GetQualityColor(itemConf.quality);
                            itemName = GameDocument.Instance.StrLib[itemConf.itemname].SetColor(itemColor);
                        }
                        content = string.Format(GameDocument.Instance.StrLib[4100], paramList[0], itemName);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttTrapTriggered:
                        string trapName = string.Empty;
                        var trapConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistTrapConfig>()["traptype"][paramList[1]];
                        if (trapConfig != null)
                        {
                            var trapColor = CommonTools.GetQualityColor(trapConfig.trapquality);
                            trapName = GameDocument.Instance.StrLib[trapConfig.trapname].SetColor(trapColor);
                        }
                        content = string.Format(GameDocument.Instance.StrLib[4101], paramList[0], trapName);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttUnitTriggered:
                        string unitName = string.Empty;
                        var unitConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistUnitTypeConfig>()["unittype"][paramList[1]];
                        if (unitConfig != null)
                        {
                            var unitColor = CommonTools.GetQualityColor(unitConfig.unitquality);
                            unitName = GameDocument.Instance.StrLib[unitConfig.unitname].SetColor(unitColor);
                        }
                        content = string.Format(GameDocument.Instance.StrLib[4101], paramList[0], unitName);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttTeamMonsterReward:
                        var monsterName = MistBattleEnvironment.GetUnitName(MistUnitTypeEnum.MutMonster, (int)paramList[1]);
                        int stoneAmount = (int)paramList[2];
                        int friendCardAmount = (int)paramList[3];
                        if (stoneAmount != 0 && friendCardAmount != 0)
                        {
                            content = string.Format(GameDocument.Instance.StrLib[4104], paramList[0], monsterName, stoneAmount, friendCardAmount);
                        }
                        else if (stoneAmount != 0)
                        {
                            content = string.Format(GameDocument.Instance.StrLib[4102], paramList[0], monsterName, stoneAmount);
                        }
                        else if (friendCardAmount != 0)
                        {
                            content = string.Format(GameDocument.Instance.StrLib[4103], paramList[0], monsterName, friendCardAmount);

                        }
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttPlayerTouchGhost:
                        var name = (string)paramList[0];
                        var ghostType = (int)paramList[1];
                        var scor = (int)paramList[2];
                        var ghostName = MistBattleEnvironment.GetUnitName(MistUnitTypeEnum.MutGhost, ghostType);
                        if (ghostType == 3)
                        {
                            content = string.Format(GameDocument.Instance.StrLib[4205], name, ghostName);
                        }
                        else
                        {
                            content = string.Format(GameDocument.Instance.StrLib[4204], name, ghostName, scor);
                        }
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttPlayerExitGhostRoom:
                        var nameStr = (string)paramList[0];
                        content = string.Format(GameDocument.Instance.StrLib[4209], nameStr);
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttEliteMonsterAppear:
                        {
                            int nameId = MistBattleEnvironment.GetUnitImageConfig(MistUnitTypeEnum.MutEliteMonster, (int)paramList[0]).name;
                            content = string.Format(GameDocument.Instance.StrLib[7805], GameDocument.Instance.StrLib[nameId]);
                            SetBroadcast(content);
                        }
                        break;
                    case EnumMistTipsType.EmttEliteMonsterDead:
                        {
                            int nameId = MistBattleEnvironment.GetUnitImageConfig(MistUnitTypeEnum.MutEliteMonster, (int)paramList[0]).name;
                            content = string.Format(GameDocument.Instance.StrLib[7806], GameDocument.Instance.StrLib[nameId]);
                            SetBroadcast(content);
                        }
                        break;
                    case EnumMistTipsType.EmttWantedPlayerCannotBeCalled:
                        content = GameDocument.Instance.StrLib[10027];
                        SetBroadcast(content);
                        break;
                    case EnumMistTipsType.EmttCaughtByWolf:
                        {
                            string playerName = (string)paramList[0];
                            string wolfName = MistBattleEnvironment.GetUnitName(MistUnitTypeEnum.MutWolf, (int)paramList[1]);
                            content = string.Format(GameDocument.Instance.StrLib[6268], playerName, wolfName);
                            SetBroadcast(content);
                            if (playerName == GameDocument.Instance.MistBattleManager.LocalPlayerInfo.PlayerName)
                            {
                                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[6267], wolfName));
                            }
                        }
                        break;
                    case EnumMistTipsType.EmttHitByLavaLord:
                        {
                            string playerName = (string)paramList[0];
                            string wolfName = MistBattleEnvironment.GetUnitName(MistUnitTypeEnum.MutLavaLord, (int)paramList[1]);
                            content = string.Format(GameDocument.Instance.StrLib[6268], playerName, wolfName);
                            SetBroadcast(content);
                            if (playerName == GameDocument.Instance.MistBattleManager.LocalPlayerInfo.PlayerName)
                            {
                                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[6267], wolfName));
                            }
                        }
                        break;
                    case EnumMistTipsType.EmttLuckyBoxReward:
                        {
                            var playerName = (string)paramList[0];
                            var vipLvl = (int)paramList[1];
                            var boxRewardConfId = (int)paramList[2];
                            var boxNum = (int)paramList[3];
                            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistBox>()["rewardid"][boxRewardConfId];
                            if (config != null)
                            {
                                var boxNameId = config.boxname;
                                var boxName = GameDocument.Instance.StrLib[boxNameId];
                                boxName = boxName.SetNameByQuality(config.qualitylevel);
                                content = string.Format(GameDocument.Instance.StrLib[6520], playerName, boxName, vipLvl, boxName, boxNum);
                                SetBroadcast(content);
                                if (playerName == GameDocument.Instance.MistBattleManager.LocalPlayerInfo.PlayerName)
                                {
                                    TipsView.ShowTipsView(5519, boxNum, boxName);
                                }
                            }
                            else
                            {
                                Log.Error($"策划大大，迷雾森林玩家额外获得宝箱奖励，无法在MistBox找到对应配置，rewardid:{boxRewardConfId}");
                            }
                        }
                        break;
                    case EnumMistTipsType.EmttEliteMonsterDisappear:
                        {
                            int nameId = MistBattleEnvironment.GetUnitImageConfig(MistUnitTypeEnum.MutEliteMonster, (int)paramList[0]).name;
                            content = string.Format(GameDocument.Instance.StrLib[5771014], GameDocument.Instance.StrLib[nameId]);
                            SetBroadcast(content);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }




        public void SetErrorBroadcast(EnumErrorOp errorType, int[] paramArray)
        {
            string content = string.Empty;
            switch (errorType)
            {
                case EnumErrorOp.EntryBuilding_BossWaiting_NoEnter:
                    content = GameDocument.Instance.StrLib[2328];
                    break;
                case EnumErrorOp.ItemBagIsFull:
                    content = GameDocument.Instance.StrLib[2331];
                    break;
                case EnumErrorOp.NotAllowedEnterSafeRegion_WaitBoss:
                    content = GameDocument.Instance.StrLib[2397];
                    break;
                case EnumErrorOp.NotAllowedSwitchModeInSafeRegion:
                    content = GameDocument.Instance.StrLib[2398];
                    break;
                case EnumErrorOp.NotAllowedUseItemInSafeRegion:
                    content = GameDocument.Instance.StrLib[2399];
                    break;
                case EnumErrorOp.NotAllowedTransformBackToSafeRegionByUnderControll:
                    content = GameDocument.Instance.StrLib[2487];
                    break;
                case EnumErrorOp.NotAllowedTransformBackToSafeRegionByBossKey:
                    content = GameDocument.Instance.StrLib[2488];
                    break;
                case EnumErrorOp.NotAllowedTransfomBackToSafeRegionByBeWanted:
                    content = GameDocument.Instance.StrLib[10028];
                    break;
                case EnumErrorOp.NotAllowedEnterSafeRegion_InAttackMode:
                    var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<MessageBox>();
                    if (msgBox == null || msgBox.UIState != EnumViewState.Shown)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[3669],
                            GameDocument.Instance.StrLib[3670],
                            MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK,
                            (flag) =>
                            {
                                if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                {
                                    var localPlayer = GameDocument.Instance.MistBattleManager.MistEnv.LocalPlayer;
                                    if (localPlayer != null)
                                    {
                                        GameDocument.Instance.MistBattleManager.MistEnv.EventInvoker.RequestChangeAttackState(localPlayer, MistAttackModeEnum.EamePeace, true);
                                    }
                                }
                            });
                    }
                    break;
                case EnumErrorOp.NotAllowedCancelAttackMode:
                    if (MistBattleEnvironment.Instance != null && MistBattleEnvironment.Instance.LocalPlayer != null)
                    {
                        var localPlayer = MistBattleEnvironment.Instance.LocalPlayer;
                        var remainStr = TimeSpan.FromSeconds(localPlayer.RemainCancelAttackCD).ToAutoDayOrHMS();
                        content = string.Format(GameDocument.Instance.StrLib[3671], remainStr);
                    }
                    break;
                case EnumErrorOp.LootPackLimited:
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][paramArray[0]];
                    if (conf != null)
                    {
                        var reward = RewardView.GetDetailData((RewardTypeEnum)conf.rewardtype, conf.rewardid);
                        content = string.Format(GameDocument.Instance.StrLib[3936], GameDocument.Instance.StrLib[reward.NameId]);
                    }
                    break;
                case EnumErrorOp.NotAllowedExitByBossKey:
                    content = GameDocument.Instance.StrLib[1991];
                    break;
                case EnumErrorOp.NotAllowedExitSafeRegion_ActivityNotStart:
                    content = GameDocument.Instance.StrLib[2668];
                    break;
                case EnumErrorOp.NotAllowedExitSafeRegion_Penalty:
                    content = GameDocument.Instance.StrLib[2669];
                    break;
                case EnumErrorOp.CollectFailedBecauseOfUnitDead:
                    content = GameDocument.Instance.StrLib[7808];
                    break;
                case EnumErrorOp.TouchUnlockSelfChooseBoxTip:
                    content = GameDocument.Instance.StrLib[7809];
                    break;
                case EnumErrorOp.TouchUnlockSealBoxTip:
                    content = GameDocument.Instance.StrLib[6241];
                    break;
                case EnumErrorOp.TouchUnlockDecipheringBoxTip:
                    content = GameDocument.Instance.StrLib[6254];
                    break;
                case EnumErrorOp.TouchUnlockMagicCircleBoxTip:
                    content = GameDocument.Instance.StrLib[6290];
                    break;
                case EnumErrorOp.NotAllowedTouchInvincibleSkeletonKing:
                    content = GameDocument.Instance.StrLib[6538];
                    break;
                case EnumErrorOp.StaminaNotEnough:
                    content = GameDocument.Instance.StrLib[1001264];
                    break;
            }

            TipsView.ShowTipsView(content);
        }
    }
}
