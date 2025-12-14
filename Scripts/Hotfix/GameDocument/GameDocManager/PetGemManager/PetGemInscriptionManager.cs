using ETHotfix.Proto;
using ETModel;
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
    public class InscriptionInfo
    {
        private int cfgId;
        private long number;
        private string guid;
        public int CfgId { get => cfgId; set => cfgId = value; }
        public long Number { get => number; set => number = value; }
        public InscriptionCfg Cfg { get => config; set => config = value; }
        public string Guid { get => guid; set => guid = value; }

        private InscriptionCfg config;
        public InscriptionInfo(InscriptionCfg iconfig, long inum)
        {
            number = inum;
            config = iconfig;
            cfgId = iconfig.id;
            guid = string.Empty;
        }
        public InscriptionInfo(InscriptionCfg iconfig, string guid)
        {
            number = 1;
            config = iconfig;
            cfgId = iconfig.id;
            this.guid = guid;
        }

        private InscriptionInfo()
        {
          
        }
        public InscriptionInfo ShallowCopy()
        {
            InscriptionInfo newObj =new InscriptionInfo();
            newObj.Cfg = this.Cfg;
            newObj.CfgId = this.CfgId;
            newObj.Guid = this.Guid;
            newObj.number = this.Number;
            return newObj;
        }
    }
    public class PetGemInscriptionManager : GameDocManagerBase, IFunctionUnLock
    {
        public static int MaxRarity = 9;
        private MultiKeyDictionary<Excel.InscriptionCfg> PetGemInscriptionCfg => GameDocument.Instance.ExcelLoader.GetExcelData<Excel.InscriptionCfg>();

        public EnumFunction Type => EnumFunction.EfInscription;

        public bool IsReqMessageAtLogin => true;

        public Dictionary<int, InscriptionInfo> NotEquippedInfo = new Dictionary<int, InscriptionInfo>();


        public Dictionary<string, InscriptionInfo> EquippedInfo = new Dictionary<string, InscriptionInfo>();

        public List<InscriptionInfo> PetGemInscriptionInfoList
        {
            get
            {
                return NotEquippedInfo.Values.OrderBy(s => s.Cfg.rarity *10000 + s.Cfg.type*1000).ToList();
            }
        }

        public List<InscriptionInfo> PetGemInscriptionInfoListByDesc
        {
            get
            {
                return NotEquippedInfo.Values.OrderByDescending(s => s.Cfg.rarity * 10000 + s.Cfg.type * 1000).ToList();
            }
        }
        public Action InscriptionDataChangeAction;

        public override void Reset()
        {
            NotEquippedInfo.Clear();
            EquippedInfo.Clear();
        }

        protected override void OnInit()
        {

        }

        public InscriptionCfg FindPetGemInscriptionCfgById(int id)
        {
            return PetGemInscriptionCfg["id"][id];
        }
        public void ReqInscriptionbaginit()
        {
            _ = MessageSendHelper.CsInscriptionbaginit(new CS_InscriptionBagInit());
        }
        public async ETTask OnUnLockFunction()
        {
            ReqInscriptionbaginit();
        }

        public async void InscriptionRarityUp(RepeatedField<int> CfgIds, RepeatedField<string> insIds)
        {
            var response = await MessageSendHelper.CsInscriptionrarityup(new CS_InscriptionRarityUp()
            {
                CfgId = CfgIds,
                InscriptionId = insIds
            },SessionType.GameServer,true);
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }


        public async void InscriptionEquip(int cfgId, string gemId)
        {
            var response = await MessageSendHelper.CsInscriptionequip(new CS_InscriptionEquip()
            {
                CfgId = cfgId,
                GemId = gemId
            },SessionType.GameServer, true);
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }


        public async void InscriptionUnEquip(string InsId, string gemId)
        {
            var response = await MessageSendHelper.CsInscriptionunequip(new CS_InscriptionUnEquip()
            {
                InscriptionId = InsId,
                GemId = gemId
            },SessionType.GameServer, true);
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }


        [MessageHandler(MessageId.SC_InscriptionBagInit)]
        private void scInscriptionBagInit(SC_InscriptionBagInit respones)
        {
            NotEquippedInfo.Clear();
            EquippedInfo.Clear();
            addNewInscription(respones.CfgId, respones.Num);
            addNewInscriptionObj(respones.Inscriptions);
        }

        private void addNewInscriptionObj(RepeatedField<Inscription> objs)
        {
            foreach (var item in objs)
            {
                var keyGuid = item.Id;
                if (!EquippedInfo.ContainsKey(keyGuid))
                {
                    var config = FindPetGemInscriptionCfgById(item.CfgId);
                    if (config != null)
                    {
                        var info = new InscriptionInfo(config, item.Id);
                        EquippedInfo.Add(keyGuid, info);
                    }
                }

            }
        }

        private void addNewInscription(RepeatedField<int> CfgIds, RepeatedField<int> Nums)
        {
            for (int i = 0; i < CfgIds.count; i++)
            {
                var key = CfgIds[i];
                if (NotEquippedInfo.ContainsKey(key))
                {
                    NotEquippedInfo[key].Number += Nums[i];
                }
                else
                {
                    var config = FindPetGemInscriptionCfgById(key);
                    if (config != null)
                    {
                        var info = new InscriptionInfo(config, Nums[i]);
                        NotEquippedInfo.Add(key, info);
                    }
                }
            }
        }

        [MessageHandler(MessageId.SC_RemoveInscription)]
        private void scRemoveInscription(SC_RemoveInscription respones)
        {
            foreach (var item in respones.Ids)
            {
                if (EquippedInfo.ContainsKey(item))
                {
                    EquippedInfo.Remove(item);
                }
            }

            for (int i = 0; i < respones.CfgId.count; i++)
            {
                var key = respones.CfgId[i];
                if (NotEquippedInfo.ContainsKey(key))
                {
                    var newNum = respones.Num[i];
                    NotEquippedInfo[key].Number -= newNum;
                    if (NotEquippedInfo[key].Number==0)
                    {
                        NotEquippedInfo.Remove(key);
                    }
                }
            }
            InscriptionDataChangeAction?.Invoke();
        }
        [MessageHandler(MessageId.SC_AddInscription)]
        private void scAddInscription(SC_AddInscription respones)
        {
            addNewInscription(respones.CfgId, respones.Num);
            addNewInscriptionObj(respones.Inscriptions);
            InscriptionDataChangeAction?.Invoke();
        }

        #region 自动解除契约
        public async ETTask<bool> Send_CS_PetBagSetting(bool autoFree)
        {
            CS_PetBagSetting send = new CS_PetBagSetting();
            send.AutoFree = autoFree;
            var reqeust = await MessageSendHelper.CsPetbagsetting(send);
            if(reqeust.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                GameDoc.PlayerManager.AutoFreePet = autoFree;
                return true;
            }
            return false;
        }
        #endregion

    }


}
