using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GPCommon;
using HotfixExcel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 魔灵躲避活动
    /// </summary>
    public class PetEscapeManager : GameDocManagerBase
    {
        public enum BulletType
        {
            Gold = 1,
            Star,
            Monster
        }

        public GeneralWithRankActivity Activity { get => GameDoc.ActivityManager.PetEscapeActivity; }
        public int MaxType;
        public int PlayTimes;

        #region 游戏配置
        /// <summary>
        /// 游戏可玩最大次数
        /// </summary>
        public int TimesLimit;
        #endregion
        public static bool IsOpen { get => GameDocument.Instance.PetEscapeManager.Activity != null && GameDocument.Instance.PetEscapeManager.Activity.State == GameManager.Activity.EnumActivityState.Activiting; }


        public ExcelModelBase.MultiKeyDictionary<HotfixExcel.Hotfix_PetEscapeBulletCfg> BulletCfg;
        public ExcelModelBase.MultiKeyDictionary<HotfixExcel.Hotfix_PetEscapeBulletInvokeCfg> BulletInvokeCfg;
        public ExcelModelBase.MultiKeyDictionary<HotfixExcel.Hotfix_PetEscapeBulletDropRuleCfg> BulletDropRuleCfg;
        public HotfixExcel.Hotfix_PetEscapeSettingCfg PetEscapeSettingCfg;
        public Dictionary<int, HotfixExcel.Hotfix_PetEscapeBulletCfg> BulletCfgDic = new Dictionary<int, HotfixExcel.Hotfix_PetEscapeBulletCfg>();
        public Dictionary<int, List<HotfixExcel.Hotfix_PetEscapeBulletCfg>> BulletCfgByTypeDic = new Dictionary<int, List<HotfixExcel.Hotfix_PetEscapeBulletCfg>>();
        public List<Hotfix_PetEscapeBulletInvokeCfg> InvokeCfgs = new List<Hotfix_PetEscapeBulletInvokeCfg>();

        public System.Action UpdateTimeAction;
        public event System.Action<int> GameEndAciton;

        protected override void OnInit()
        {
            BulletCfg = GameDoc.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PetEscapeBulletCfg>();
            BulletInvokeCfg = GameDoc.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PetEscapeBulletInvokeCfg>();
            BulletDropRuleCfg = GameDoc.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PetEscapeBulletDropRuleCfg>();
            PetEscapeSettingCfg = GameDoc.HotfixExcelLoader.GetExcelData<HotfixExcel.Hotfix_PetEscapeSettingCfg>()["id"][1];

            foreach (HotfixExcel.Hotfix_PetEscapeBulletCfg item in BulletCfg)
            {
                BulletCfgDic.Add(item.id, item);
                if (!BulletCfgByTypeDic.ContainsKey(item.type))
                {
                    BulletCfgByTypeDic.Add(item.type, new List<HotfixExcel.Hotfix_PetEscapeBulletCfg>());
                }
                BulletCfgByTypeDic[item.type].Add(item);
                MaxType = Mathf.Max(item.type);
            }
            foreach (Hotfix_PetEscapeBulletInvokeCfg item in BulletInvokeCfg)
            {
                InvokeCfgs.Add(item);
            }
        }
        public override void Reset()
        {
            PlayTimes = 0;
            TimesLimit = 0;
        }

        public async ETTask RequestServerData(long activityId)
        {
            var response = await MessageSendHelper.CsClaimpetavoidance(new CS_ClaimPetAvoidance() { ActivityId = activityId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                PlayTimes = response.Times;
                TimesLimit = response.TimesLimit;
                UpdateTimeAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        [MessageHandler(MessageId.SC_PetAvoidanceUpdate)]
        public void OnSC_PetAvoidanceUpdate(SC_PetAvoidanceUpdate notify)
        {
            PlayTimes = notify.Times;
            TimesLimit = notify.TimesLimit;
            UpdateTimeAction?.Invoke();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="onfinsh">游戏时长</param>
        public async void ReqPetAvoidanceStart(System.Action<int> onfinsh)
        {
            var response = await MessageSendHelper.CsPetavoidancestart(new CS_PetAvoidanceStart() { });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke(response.DurationTime);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        public void ReqPetAvoidanceFrameData(int score)
        {
            MessageSendHelper.Send(new CS_PetAvoidanceFrameData() { Score = score });
        }
        public void ReqPetAvoidanceEnd(int score)
        {
            MessageSendHelper.CsPetavoidanceend(new CS_PetAvoidanceEnd() { Score = score },SessionType.GameServer, true);
        }
        [MessageHandler(MessageId.SC_PetAvoidanceEnd)]
        public void OnPetAvoidanceEnd(SC_PetAvoidanceEnd response)
        {
            PlayTimes = response.Times;
            UpdateTimeAction?.Invoke();
            GameEndAciton?.Invoke(response.Score);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }

        public async void ReqPetAvoidanceStatus(System.Action<PetAvoidanceStatus> action)
        {
            var reponse = await MessageSendHelper.CsPetavoidancestatus(new CS_PetAvoidanceStatus() { });
            action?.Invoke(reponse.Status);
        }
        public List<Hotfix_PetEscapeBulletCfg> GetPetEscapeBulletCfgsByType(int type)
        {
            if (BulletCfgByTypeDic.TryGetValue(type, out var value))
            {
                return value;
            }
            return null;
        }
        public Hotfix_PetEscapeBulletDropRuleCfg GetEscapeBulletRuleCfg(int pointId)
        {
            return BulletDropRuleCfg["id"][pointId];
        }
        public Hotfix_PetEscapeBulletCfg GetPetEscapeBulletCfg(int id)
        {
            if (BulletCfgDic.TryGetValue(id, out var cfg))
            {
                return cfg;
            }
            return null;
        }

    }
}
