using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETModel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;

namespace ETHotfix.GameManager
{
    public partial class AncientCallManager : GameDocManagerBase
    {
        private MultiKeyDictionary<AltarConfig> altarConfigs;
        public ExcelModelBase.MultiKeyDictionary<Excel.AltarConfig> AltarConfigs
        {
            get { return altarConfigs; }
        }
        public event Action<List<Reward>> GetAncientAwardAction;
        public event Action<int> WillGetPetTransferAction;
        public event Action<bool, int> HasGetPetTransferAction;
        public event Action GetDrawTimesUpdateAction;
        private int targetPetId;
        private PetTransferInfo currentTransfer;
        public PetTransferInfo CurrentTransfer
        {
            get
            {
                if (currentTransfer == null)
                {
                    currentTransfer = GameDoc.PlayerManager.PetTransferInfo == null ? new PetTransferInfo() { } : GameDoc.PlayerManager.PetTransferInfo;
                }
                return currentTransfer;
            }
            set { currentTransfer = value; }

        }
        public List<AncientMustGetDrawTimes> AncientMustGetDrawTimes;

        protected override void OnInit()
        {
            base.OnInit();
            altarConfigs = GameDoc.ExcelLoader.GetExcelData<AltarConfig>();
        }
        public async void ReqClaimAncient()
        {
            var response = await MessageSendHelper.CsClaimancient(new CS_ClaimAncient());
            if (response.MustGetDrawTimes != null)
            {
                AncientMustGetDrawTimes = response.MustGetDrawTimes.ToList();
            }
            else
            {
                AncientMustGetDrawTimes = new List<AncientMustGetDrawTimes>(0);
            }
        }
        [MessageHandler(MessageId.SC_RefreshAltarMustGetDrawTimes)]
        void OnSC_RefreshAltarMustGetDrawTimes(SC_RefreshAltarMustGetDrawTimes notify)
        {
            var item = AncientMustGetDrawTimes.FirstOrDefault((it) => it.AltarType == notify.Type);
            if (item == null)
            {
                item = new AncientMustGetDrawTimes();
                AncientMustGetDrawTimes.Add(item);
            }
            item.AltarType = notify.Type;
            item.CurTimes = notify.NewTimes;
            GetDrawTimesUpdateAction?.Invoke();
        }
        public void TryReqCallAncient(int type)
        {
            if (ResUtil.EnoughRes(GetCallConsume(type)))
            {
                ReqCallAncient(type);
            }
            else
            {
                TipsView.ShowTipsView(GameDoc.StrLib[966]);
            }
        }
        public async void ReqCallAncient(int type)
        {
            var response = await MessageSendHelper.CsCallancient(new CS_CallAncient() { DoCount = 1, Type = type });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                GetAncientAwardAction?.Invoke(response.Rewards.ToList());
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public void TryReqPetTransfer(PetInfo petInfo)
        {
            if (ResUtil.TryUseResNotShowTip(GetTransferConsume(petInfo)))
            {
                ReqPetTransfer(petInfo.petProto.Id);
            }
            //else
            //{
            //    TipsView.ShowTipsView(GameDoc.StrLib[967]);
            //}
        }
        public async void ReqPetTransfer(string petIdx)
        {
            var response = await MessageSendHelper.CsPettransfer(new CS_PetTransfer() { PetIdx = petIdx });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                targetPetId = response.TargetPetId;
                WillGetPetTransferAction?.Invoke(response.TargetPetId);
                CurrentTransfer.SrcPetIdx = petIdx;
                CurrentTransfer.TargetPetCfgId = targetPetId;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public async void ReqEnsureTransfer(bool ensure)
        {
            if (!ensure)
                targetPetId = -1;
            var response = await MessageSendHelper.CsEnsuretransfer(new CS_EnsureTransfer() { Ensure = ensure });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                if (ensure)
                {
                    RewardView reward = new RewardView(RewardTypeEnum.RtePet, currentTransfer.TargetPetCfgId, 1);
                    PetInfo petInfo = GameDoc.PetViewManager.FindPetInfoByIdx(currentTransfer.SrcPetIdx);
                    reward.ExtraParameter = petInfo;
                    CommGetView.Invoke(new List<RewardView> { reward });
                }
                CurrentTransfer.SrcPetIdx = "";
                HasGetPetTransferAction?.Invoke(ensure, targetPetId);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public AltarConfig GetAltarConfig(int type)
        {
            return altarConfigs["id"][type];
        }
        /// <summary>
        /// 获得远古转换消耗
        /// </summary>
        /// <returns></returns>
        public List<int> GetCallConsume(int type)
        {
            return GetAltarConfig(type).price;
        }
        /// <summary>
        /// 转换消耗
        /// </summary>
        /// <param name="petInfo"></param>
        /// <returns></returns>
        public List<int> GetTransferConsume(PetInfo petInfo)
        {
            foreach (List<int> list in GameDoc.GameConfig.pettransferconsume)
            {
                if (list[0] == petInfo.Rarity)
                {
                    return new List<int> { list[1], list[2], list[3] };
                }
            }
            return null;
        }
        public PetTransfer GetPetTransfer(int id)
        {
            foreach (PetTransfer it in GameDoc.ExcelLoader.GetExcelData<PetTransfer>())
            {
                if (it.targetpetid == id)
                {
                    return it;
                }
            }
            //Debug.LogError($"Not find id:{id} in PetTransfer");
            return null;
        }
        /// <summary>
        /// 根据类型获得能过转化的宠物
        /// </summary>
        /// <param name="petType"></param>
        /// <returns></returns>
        public List<PetInfo> GetCanTranferPets(int petType)
        {
            return GameDocument.Instance.PetViewManager.PetQualitySortList.Where(
                (petData) => (petData.GetPetInfo().petProto.PetLockStatus == 0) && GetPetTransfer(petData.GetPetInfo().Id) != null &&
             (petType == 0 || GameDoc.PetViewManager.FindPetInfoByIdx(petData.insId).PetConfig.pettype == petType)).Select((it) => GameDocument.Instance.PetViewManager.FindPetInfoByIdx(it.insId)).ToList();
        }
        public override void Reset()
        {
            currentTransfer = null;
            targetPetId = 0;
        }

    }
}