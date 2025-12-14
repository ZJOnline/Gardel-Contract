using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
/// <summary>
/// 战斗回放（from server）
/// </summary>
/// 
namespace ETHotfix.GameManager
{
    public partial class FightManager
    {
        private BattleStatisticData _cacheStatisticData;
        private int _cacheObserverCamp;

        #region 战斗回放
        /// <summary> 标识该战斗是否支持本地回放 </summary>
        private bool EnablePlaybackCurBattle => IsInBattle && BattleSubType != BattleSubTypeEnum.BsteMistForest && BattleType != C_BattleTypeEnum.PVP;
        /// <summary> 回放当前战斗 </summary>
        private void PlaybackCurBattle()
        {
            var fightStartData = BattleLogic.FightStartData;
            fightStartData.playMode = BattlePlayMode.ClientPlayback;
            fightStartData.SetKeyFrames(BattleLogic.KeyFrames);
            EnterFight(fightStartData);
        }

        private void PlaybackBattle(SC_BattlePlayback tocPlayback)
        {
            CacheEnterResponse = tocPlayback.EnterFightData;
            CacheResultResponse = tocPlayback.BattleResult;
            var fightStartData = FightDataUtil.WrapFightStartData(tocPlayback.EnterFightData, BattlePlayMode.ServerPlayback);
            fightStartData.SetKeyFrames(tocPlayback.FrameData);
            EnterFight(fightStartData);
        }

        private void TosBattlePlayback(long battleId)
        {
            MessageSendHelper.Send(new CS_BattlePlayback() { BattleId = battleId, PlaybackVersion = GameDoc.GameConfig.fightplaybackversion });
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_BattlePlayback)]
        private void TocBattlePlayback(SC_BattlePlayback tocPlayback)
        {
            if (tocPlayback.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PlaybackBattle(tocPlayback);
            }
            else
            {
                TipsView.ShowTipsView(tocPlayback.RetCode);
            }
        }

        /// <summary>
        /// 退出回放
        /// </summary>
        public void QuitReplayBattle()
        {
#if FIGHT_CHECK
            ExitFightScene(null);
#else
            if (BattleLogic != null && CacheResultResponse != null)
            {
                BattleLogic.ForceFinish(CacheResultResponse.WinnerCamp);
                OnBattleResultFromServer(CacheResultResponse);
            }
            else
            {
                ExitFightScene(null);
            }
#endif
        }
        #endregion



        #region 观战
        [MessageHandler(ETHotfix.Proto.MessageId.SC_BattleWatch)]
        private void TocBattleWatch(SC_BattleWatch tocBattleWatch)
        {
            FightStart(tocBattleWatch.EnterFightData, tocBattleWatch.FrameData, tocBattleWatch.FrameIndex, BattlePlayMode.Watch);
        }

        /// <summary>
        /// 退出观看
        /// </summary>
        public void QuitWatchBattle()
        {
            MessageSendHelper.Send(new CS_BattleWatchQuit() { BattleId = BattleId });
            ExitFightScene(null);
        }
        #endregion



        #region 战斗数据统计

        public void ShowCurBattleDetailView(Action UIHideCallback)
        {
            var data = GetStatisticDataFromClient();
            if (data != null)
            {
                GameDocument.Instance.UIManager.ShowUI<BattleDetailView>().SetupData(data, _cacheObserverCamp,
                    EnablePlaybackCurBattle,
                    PlaybackCurBattle,
                    UIHideCallback);
            }
        }

        public async void ShowBattleDetailView(long battleId)
        {
            var data = await GetStatisticDataFromServer(battleId);
            if (data != null)
            {
                GameDocument.Instance.UIManager.ShowUI<BattleDetailView>().SetupData(data, _cacheObserverCamp,
                    true,
                    () => { TosBattlePlayback(battleId); },
                    null);
            }
        }

        private BattleStatisticData GetStatisticDataFromClient()
        {
            if (BattleLogic == null)
                return null;
            if (TryGetCacheStatisticData(BattleLogic.BattleId, out BattleStatisticData data))
            {
                return data;
            }
            _cacheStatisticData = FightDataUtil.GetBattleStatisticData(BattleLogic);
            _cacheObserverCamp = (int)BattleLogic.SelfCamp;
            return _cacheStatisticData;
        }

        private async ETTask<BattleStatisticData> GetStatisticDataFromServer(long battleId)
        {
            if (TryGetCacheStatisticData(battleId, out BattleStatisticData data))
            {
                return data;
            }
            var response = await MessageSendHelper.CsClaimbattlestatistic(new CS_ClaimBattleStatistic() { BattleId = battleId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                _cacheStatisticData = response.StatisticData;
                _cacheObserverCamp = response.ObserverCamp;
                return _cacheStatisticData;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
                return null;
            }
        }

        private bool TryGetCacheStatisticData(long battleId, out BattleStatisticData statisticData)
        {
            statisticData = null;
            if (_cacheStatisticData != null && battleId == _cacheStatisticData.BattleId)
            {
                statisticData = _cacheStatisticData;
                return true;
            }
            return false;
        }

        public C_StatisticData GetStatisticData(string petIndex)
        {
            return BattleLogic.GetStatisticData(petIndex);
        }
        #endregion
    }
}