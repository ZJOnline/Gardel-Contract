using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class EpisodeInfo
    {
        private EpisodeProgress episodeProgress;
        private EpisodeProgress oldEpisodeProgress;
        private int episodeId;
        public int EpisodeId => episodeId;
        public int CurEpisodeNodeId => episodeProgress != null ? episodeProgress.CurEpisodeId : 0;
        public EpisodeProgressType Step => episodeProgress != null ? episodeProgress.CompleteProgress[episodeProgress.CompleteProgress.count - 1] : EpisodeProgressType.EptNull;
        public bool isLock => episodeProgress == null;

        public int NeedPassMainLineNodeId { get;private set; }
        public List<int> SelectPlotId => episodeProgress != null ? episodeProgress.PersonalPlot.ToList() : new List<int>();

        public bool isFinish => episodeProgress != null ? episodeProgress.EpisodeFinish : false;

        public bool isNew => episodeProgress != null ? episodeProgress.New : false;

        private MainLineEpisodeNodeConfig _episodeNodeConfig;

        public bool GetBattlePlot()
        {

            if (oldEpisodeProgress != null && oldEpisodeProgress.CurEpisodeId == episodeProgress.CurEpisodeId)
            {
                return episodeProgress.CompleteProgress.Except(oldEpisodeProgress.CompleteProgress).Contains(EpisodeProgressType.EptFight);
            }
            return false;
        }

        public MainLineEpisodeConfig MainLineEpisodeConfig { get; }
        public EpisodeInfo(EpisodeProgress progress, MainLineEpisodeConfig config)
        {
            episodeProgress = progress;
            episodeId = episodeProgress.EpisodeId;
            MainLineEpisodeConfig = config;
            NeedPassMainLineNodeId = 0;
        }
        public void UpdateProgress(EpisodeProgress progress)
        {
            oldEpisodeProgress = episodeProgress;
            episodeProgress = progress;
            episodeId = episodeProgress.EpisodeId;
        }

        public void SetNewStateFalse()
        {
            episodeProgress.New = false;
        }

        public void RestOldProgress()
        {
            oldEpisodeProgress = null;
        }

        public EpisodeInfo(MainLineEpisodeConfig config,int iNeedPassMainLineNodeId)
        {
            MainLineEpisodeConfig = config;
            episodeId = config.id;
            NeedPassMainLineNodeId = iNeedPassMainLineNodeId;
        }
    }
    public class MainLineEpisodeManager : GameDocManagerBase
    {
        private MultiKeyDictionary<MainLineEpisodeConfig> EpisodeConfig => GameDoc.ExcelLoader.GetExcelData<MainLineEpisodeConfig>();

        private MultiKeyDictionary<MainLineEpisodeNodeConfig> EpisodeNodeConfig => GameDoc.ExcelLoader.GetExcelData<MainLineEpisodeNodeConfig>();

        private MultiKeyDictionary<MainLineNodeOpenEpisode> NodeOpenEpisodeConfig => GameDoc.ExcelLoader.GetExcelData<MainLineNodeOpenEpisode>();

        private MultiKeyDictionary<MainLineEpisodePlotReviewConfig> MainLineEpisodePlotReviewConfig => GameDoc.ExcelLoader.GetExcelData<MainLineEpisodePlotReviewConfig>();

        private MultiKeyDictionary<HelpPetCfg> HelpPetCfg => GameDoc.ExcelLoader.GetExcelData<HelpPetCfg>();

        private Dictionary<int, EpisodeInfo> episodeInfoDic = new Dictionary<int, EpisodeInfo>();

        private List<EpisodeInfo> episodeInfos = new List<EpisodeInfo>();

        public List<EpisodeInfo> EpisodeInfos => episodeInfos.OrderBy(s=>s.EpisodeId).ToList();

        /// <summary> 战斗中的奖励展示 </summary>
        public List<Reward> ShowRewardList;
        public EpisodeInfo ViewSelectEpisodeInfo
        {
            get => viewSelectEpisodeInfo;
            set
            {
                viewSelectEpisodeInfo = value;
                if (viewSelectEpisodeInfo!=null)
                {
                    var config = GetConfigByEpisodeNodeConfigId(viewSelectEpisodeInfo.CurEpisodeNodeId);
                    if (config != null && config.type == 2 && config.fightmakeid > 0)
                    {
                        InitPetDisplays();
                    }
                }
            }
        }

        public List<List<int>> Defaultskill { get => defaultskill;}

        public Action NewStatusChanged;

        public Action EpisodeInfoChanged;

        private EpisodeInfo viewSelectEpisodeInfo;
        protected override void OnInit()
        {

        }

        public void SetInit(RepeatedField<Proto.EpisodeProgress> episodeProgresses)
        {
            episodeInfoDic.Clear();
            episodeInfos.Clear();
            for (int i = 0; i < episodeProgresses.count; i++)
            {
                if (!episodeInfoDic.ContainsKey(episodeProgresses[i].EpisodeId))
                {
                    var Config = GetConfigByEpisodeConfigId(episodeProgresses[i].EpisodeId);
                    if (Config != null)
                    {
                        var info = new EpisodeInfo(episodeProgresses[i], Config);
                        episodeInfoDic.Add(Config.id, info);
                        episodeInfos.Add(info);
                    }
                }
            }
            FindNoOpenEpisode();
            EpisodeInfoChanged?.Invoke();
        }

        private void FindNoOpenEpisode()
        {
            var isfind = episodeInfos.Where(s => s.isLock);
            if (isfind.Count() == 0)
            {
                foreach (MainLineNodeOpenEpisode item in NodeOpenEpisodeConfig)
                {
                    if (!GameDoc.MainLineManager.PassCheckNode.Contains(item.id))
                    {
                        if (!episodeInfoDic.ContainsKey(item.episodeid))
                        {
                            var Config = GetConfigByEpisodeConfigId(item.episodeid);
                            if (Config != null)
                            {
                                var info = new EpisodeInfo(Config, item.id);
                                episodeInfoDic.Add(Config.id, info);
                                episodeInfos.Add(info);
                                break;
                            }
                        }
                    }
                }
            }

        }

        public MainLineEpisodeConfig GetConfigByEpisodeConfigId(int iEpisodeId)
        {
            var config = EpisodeConfig["Id"][iEpisodeId];
            return config;
        }

        public MainLineEpisodeNodeConfig GetConfigByEpisodeNodeConfigId(int iNodeId)
        {
            var config = EpisodeNodeConfig["Id"][iNodeId];
            return config;
        }

        public MainLineEpisodePlotReviewConfig GetConfigByEpisodePlotReviewId(int iNodeId)
        {
            var config = MainLineEpisodePlotReviewConfig["Id"][iNodeId];
            return config;
        }


        public int GetUnlockCount()
        {
            var config = GetConfigByEpisodeNodeConfigId(ViewSelectEpisodeInfo.CurEpisodeNodeId);
            return config != null ? config.helppetnum : 0;
        }
        private Dictionary<int, List<IPetDisplay>> petDisplayDic = new Dictionary<int, List<IPetDisplay>>();
        public List<IPetDisplay> GetPetDisplays(int petType)
        {
            List<IPetDisplay> bbb = new List<IPetDisplay>();
            petDisplayDic.TryGetValue(ViewSelectEpisodeInfo.CurEpisodeNodeId, out bbb);
            if (petType != 0)
            {
                return bbb.Where(s => s.PetType == petType).ToList();
            }
            return bbb;
        }


        private List<List<int>> defaultskill;
        private void InitPetDisplays()
        {
            var config = GetConfigByEpisodeNodeConfigId(ViewSelectEpisodeInfo.CurEpisodeNodeId);
            if (config != null)
            {
                if (!petDisplayDic.ContainsKey(ViewSelectEpisodeInfo.CurEpisodeNodeId))
                {
                    List<IPetDisplay> aaa = new List<IPetDisplay>();
                    foreach (var item in config.helppetpool)
                    {
                        var confg = HelpPetCfg["id"][item.ToString()];
                        if (confg != null)
                        {
                            aaa.Add(new PetInfo(confg.id, confg.petcfgid, confg.rarity, confg.level));
                        }
                    }
                    petDisplayDic.Add(ViewSelectEpisodeInfo.CurEpisodeNodeId, aaa);
                }
                var info = GameDoc.PrepareWarManager.GetTeamInfoByTeamNumber(TeamNumEnum.TneEpisode1);
                if (info != null)
                {
                    defaultskill = config.playerskill;
                    info.LinkSkillId1 = config.playerskill.Count > 0 ? config.playerskill[0][0] : 0;
                    info.LinkSkillId2 = config.playerskill.Count > 1 ? config.playerskill[1][0] : 0;
                }
            }   
        }

        public IPetDisplay FindPetInfoByIdx(string idx)
        {
            List<IPetDisplay> bbb = null;
            petDisplayDic.TryGetValue(ViewSelectEpisodeInfo.CurEpisodeNodeId, out bbb);
            if (bbb != null)
            {
                return bbb.FirstOrDefault(s => s.InsId.Equals(idx));
            }
            return null;
        }

        public override void Reset()
        {
            ShowRewardList = null;
            episodeInfoDic.Clear();
            petDisplayDic.Clear();
            episodeInfos.Clear();
        }


        public async void UpdateEpisodeStep(int iEpisodeId, int iNodeId, EpisodeProgressType iStep, Action action = null)
        {
            var response = await MessageSendHelper.CsUpdateepisodestep(new CS_UpdateEpisodeStep() { EpisodeId = iEpisodeId, CurEpisodeId = iNodeId, CompleteProgress = iStep }, SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                action?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public async void Enterepisode(int iEpisodeId)
        {
            var response = await MessageSendHelper.CsEnterepisode(new CS_EnterEpisode() { EpisodeId = iEpisodeId, }, SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                EpisodeInfo info = null;
                episodeInfoDic.TryGetValue(iEpisodeId, out info);
                if (info != null)
                {
                    info.SetNewStateFalse();
                }
                NewStatusChanged?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }



        [MessageHandler(MessageId.SC_RefreshEpisode)]
        private void scRefreshEpisode(SC_RefreshEpisode response)
        {
            EpisodeInfo episodeInfo = null;
            episodeInfoDic.TryGetValue(response.Episode.EpisodeId, out episodeInfo);
            if (episodeInfo != null)
            {
                episodeInfo.UpdateProgress(response.Episode);
                if (ViewSelectEpisodeInfo!=null&&ViewSelectEpisodeInfo.EpisodeId== episodeInfo.EpisodeId)
                {
                    ViewSelectEpisodeInfo = episodeInfo;
                }
            }
            else
            {
                var Config = GetConfigByEpisodeConfigId(response.Episode.EpisodeId);
                if (Config != null)
                {
                    var info = new EpisodeInfo(response.Episode, Config);
                    episodeInfoDic.Add(Config.id, info);
                    episodeInfos.Add(info);
                }
            }
            FindNoOpenEpisode();
            EpisodeInfoChanged?.Invoke();
        }
    }
}

