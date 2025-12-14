using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ExcelModelBase;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETModel;

namespace ETHotfix.GameManager
{
    //未接受任务
    public class PetmissionInfo
    {
        public Proto.PetMission petmissionProto;

        public PetmissionInfo(Proto.PetMission petmission)
        {
            petmissionProto = petmission;
        }
    }
    //接受任务
    public class AcceptedPetMissionInfo
    {
        public AcceptedPetMission acceptedPetMissionProto;
        public AcceptedPetMissionInfo(AcceptedPetMission acceptrdPetMission)
        {
            acceptedPetMissionProto = acceptrdPetMission;
        }
    }


    public partial class PetDelegateManager : GameDocManagerBase, IFunctionUnLock
    {
        private List<PetmissionInfo> petmissionInfo;
        private List<AcceptedPetMissionInfo> acceptedPetMissionInfo;

        private MultiKeyDictionary<PetMissionDescription> petMissionDescriptionInfo;
        /// <summary>
        /// 未接受委托
        /// </summary>
        public List<PetmissionInfo> PetmissionInfo { get => petmissionInfo; }
        /// <summary>
        /// 已接受委托
        /// </summary>
        public List<AcceptedPetMissionInfo> AcceptedPetMissionInfo
        {
            get => acceptedPetMissionInfo;
        }
        public MultiKeyDictionary<PetMissionDescription> PetMissionDescriptionInfo { get => petMissionDescriptionInfo; }
        public MultiKeyDictionary<PetMissionLevel> PetMissionLevelCfg { get; private set; }


        //任务初始化
        public delegate void petMissionInitSuccees();
        public event petMissionInitSuccees petMissionInit;

        //接受任务
        public delegate void petMissionAccept();
        public event petMissionAccept petMissionAcceptHandle;

        public delegate void petMisssionAcceptLoser();
        public event petMisssionAcceptLoser petMisssionAcceptLoserHandle;

        //删除任务
        public delegate void petMissionRemove();
        public event petMissionRemove petMissionRemoveHandle;

        //刷新宠物委托
        public delegate void petDelegateUpdate();
        public event petDelegateUpdate petDelegateUpdateHandle;

        //快速完成 还未完成
        public System.Action QuickComplteAction;
        //宠物委托完成（已经领取奖励）
        public delegate void MissionComplete(string id);
        public event MissionComplete petMissionCompleteHandle;

        public Consume NextRefreshConsume;

        public int CurrentLvl;

        public const int MaxStar = 6;
        public int MaxMissionLvl;
        public List<int> UpMissionStars = new List<int>();
        public List<int> UpMissionPros = new List<int>();
        public bool showQuickFinish = true;
        protected override void OnInit()
        {
            petmissionInfo = new List<PetmissionInfo>();
            acceptedPetMissionInfo = new List<AcceptedPetMissionInfo>();

            petMissionDescriptionInfo = GameDoc.ExcelLoader.GetExcelData<PetMissionDescription>();
            PetMissionLevelCfg = GameDoc.ExcelLoader.GetExcelData<PetMissionLevel>();
            foreach (PetMissionLevel it in PetMissionLevelCfg)
            {
                if (it.missionlv > 0 && it.uptarget.Count == 0)
                {
                    MaxMissionLvl = it.missionlv;
                    return;
                }
            }

        }
        public override void Reset()
        {
            petmissionInfo.Clear();
            acceptedPetMissionInfo.Clear();
            NextRefreshConsume = null;
            CurrentLvl = 0;
            UpMissionStars.Clear();
            UpMissionPros.Clear();
            showQuickFinish = true;
        }

        /// <summary>
        /// 宠物描述
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public PetMissionDescription PetMissionDescriptionById(int id)
        {
            return petMissionDescriptionInfo["id"][id];
        }
        public PetMissionLevel GetPetMissionLvlCfgByLvl(int level)
        {
            return PetMissionLevelCfg["missionlv"][level];
        }
        public int GetLevelPro(int star)
        {
            for (int i = 0; i < UpMissionStars.Count; i++)
            {
                if (star == UpMissionStars[i] && UpMissionPros.Count > i)
                {
                    return UpMissionPros[i];
                }
            }
            return 0;
        }

        /// <summary>
        /// 宠物委托界面初始化
        /// </summary>
        public void PetMissionInit()
        {
            MessageSendHelper.SendById(MessageId.CS_PetMissionInit);
        }
        [MessageHandler(MessageId.SC_PetMissionInit)]
        public void OnPetMissionInit(SC_PetMissionInit response)
        {
            if (response.Result.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
                return;
            }
            NextRefreshConsume = response.NextRefreshConsume;
            if (NextRefreshConsume == null)
            {
                Debug.LogError("服务器数据异常 NextRefreshConsume is not  null");
            }
            petmissionInfo.Clear();
            acceptedPetMissionInfo.Clear();
            if (response != null && response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                CurrentLvl = response.MissionLv;
                UpMissionPros = response.UpMissionPro.ToList();
                UpMissionStars = response.UpMissionStar.ToList();
                foreach (var data in response.Mission)
                {
                    petmissionInfo.Add(new GameManager.PetmissionInfo(data));
                }
                foreach (var data in response.AcceptedMission)
                {
                    acceptedPetMissionInfo.Add(new GameManager.AcceptedPetMissionInfo(data));
                }
                petMissionInit?.Invoke();
            }
        }

        /// <summary>
        /// 接受任务
        /// </summary>
        /// <param name="id"></param>
        public async void PetMissionAccept(string id, List<string> petId)
        {
            var dataList = new Google.Protobuf.Collections.RepeatedField<string>();
            foreach (var data in petId)
            {
                dataList.Add(data);
            }
            var response = await MessageSendHelper.CsPetmissionaccept(new CS_PetMissionAccept() { MissionId = id, PetId = dataList });
            if (response.Mission != null && response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                acceptedPetMissionInfo.Add(new GameManager.AcceptedPetMissionInfo(response.Mission));
                for (int i = 0; i < petmissionInfo.Count; i++)
                {
                    if (petmissionInfo[i].petmissionProto.MissionId == response.Mission.MissionId)
                    {
                        petmissionInfo.Remove(petmissionInfo[i]);
                    }
                }
                petMissionAcceptHandle?.Invoke();
            }
            else
            {
                petMisssionAcceptLoserHandle?.Invoke();
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        ///// <summary>
        ///// 放弃任务
        ///// </summary>
        ///// <param name="id"></param>
        //public async void PetMissionAbandon(string id)
        //{
        //    var response = await MessageSendHelper.CsPetmissionabandon(new CS_PetMissionAbandon() { MissionId = id });
        //    if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        petmissionInfo.Add(new PetmissionInfo(response.Mission));
        //        foreach (var it in petmissionInfo)
        //            Debug.Log(it.petmissionProto.MissionId + "???" + id);
        //        for (int i = 0; i < acceptedPetMissionInfo.Count; i++)
        //        {
        //            if (acceptedPetMissionInfo[i].acceptedPetMissionProto.MissionId == id)
        //            {
        //                acceptedPetMissionInfo.Remove(AcceptedPetMissionInfo[i]);
        //                petMissionRemoveHandle?.Invoke();
        //                return;
        //            }
        //        }
        //    }
        //}

        /// <summary>
        /// 添加任务
        /// </summary>
        public async void PetMissionAdd()
        {
            var response = await MessageSendHelper.CsPetmissionadd(new CS_PetMissionAdd());
            if (response != null && response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                petmissionInfo.Add(new PetmissionInfo(response.Mission));
                petMissionInit?.Invoke();
                TipsView.ShowTipsView(GameDoc.StrLib[1063]);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        /// <summary>
        /// 宠物委托刷新
        /// </summary>
        public async void PetMissionUpdate()
        {
            var response = await MessageSendHelper.CsPetmissionrefresh(new CS_PetMissionRefresh());
            petmissionInfo.Clear();
            if (response.Mission != null && response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (NextRefreshConsume == null)
                {
                    Debug.LogError("服务器数据异常 NextRefreshConsume is not  null");
                }
                else
                {
                    NextRefreshConsume = response.NextRefreshConsume;
                }
                foreach (var data in response.Mission)
                {
                    petmissionInfo.Add(new GameManager.PetmissionInfo(data));
                }
                TipsView.ShowTipsView(GameDoc.StrLib[1062]);
                petDelegateUpdateHandle?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        /// <summary>
        /// 宠物委托完成
        /// </summary>
        /// <param name="id"></param>
        public async void PetMissionComplete(string id)
        {
            var response = await MessageSendHelper.CsPetmissioncomplete(new CS_PetMissionComplete() { MissionId = id });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (acceptedPetMissionInfo.FirstOrDefault(s => s.acceptedPetMissionProto.MissionId == id) != null)
                {
                    acceptedPetMissionInfo.Remove(acceptedPetMissionInfo.FirstOrDefault(s => s.acceptedPetMissionProto.MissionId == id));
                }
                petMissionCompleteHandle?.Invoke(id);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }

        /// <summary>
        /// 宠物委托一键完成（已经完成的委托）
        /// </summary>
        /// <param name="ids">已完成委托的missionID</param>
        public async ETVoid PetMissionOneKeyFinish()
        {
            var response = await MessageSendHelper.CsPetmissionallcomplete(new CS_PetMissionAllComplete());
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var ids = response.MissionIds;
                for (int i = 0; i < ids.Count; ++i)
                {
                    var missionInfo = acceptedPetMissionInfo.FirstOrDefault(s => s.acceptedPetMissionProto.MissionId == ids[i]);
                    if (missionInfo != null)
                    {
                        acceptedPetMissionInfo.Remove(missionInfo);
                    }
                }
                petMissionCompleteHandle?.Invoke(null);
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }



        /// <summary>
        /// 宠物委托快速完成
        /// </summary>
        /// <param name="id"></param>
        public async void PetMissionFinish(string id)
        {
            var response = await MessageSendHelper.CsPetmissionfinish(new CS_PetMissionFinish() { MissionId = id });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (response.AcceptedMission != null)
                {
                    //让服务器和客户端时间统一
                    response.AcceptedMission.TimeStamp = (long)CommonTools.CurrentTimestamp;
                    acceptedPetMissionInfo.FirstOrDefault(s => s.acceptedPetMissionProto.MissionId == id).acceptedPetMissionProto = response.AcceptedMission;
                }
                QuickComplteAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }
        public event System.Action MissionLvlChangeAction;
        [MessageHandler(MessageId.SC_PetMissionLvUp)]
        public void OnSC_PetMissionLvUp(SC_PetMissionLvUp response)
        {
            CurrentLvl = response.CurLv;
            GameDoc.UIManager.ShowUI<PetMissionLvlUp>().SetLvl(response.CurLv);
            MissionLvlChangeAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_PetMissionUpProUpdate)]
        public void OnSC_PetMissionUpProUpdate(SC_PetMissionUpProUpdate response)
        {
            UpMissionPros = response.UpMissionPro.ToList();
            UpMissionStars = response.UpMissionStar.ToList();
        }
        #region 功能解锁
        EnumFunction IFunctionUnLock.Type => EnumFunction.PetDelegate;
        bool IFunctionUnLock.IsReqMessageAtLogin => true;
        async ETTask IFunctionUnLock.OnUnLockFunction()
        {
            PetMissionInit();
        }
        #endregion
    }
}
