/* ========================================================================
* 宠物放生管理类
* 
* 作者：zxl 时间：2021/12/21 14:30:08
* 文件名：PetFreeManger
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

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
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    public enum DischargeMode { 
        /// <summary>
        /// 宠物解除
        /// </summary>
        Remove,
        ///// <summary>
        ///// 宠物重生
        ///// </summary>
        Rebirth,
        /// <summary>
        /// 宠物回退
        /// </summary>
        PetBack = 2
    }

    /// <summary>
    ///  宠物放生管理类
    /// </summary>
    public class PetFreeManger : GameDocManagerBase
    {
        //读取返还资源配置表
        public MultiKeyDictionary<PetFreeConfig> petFreeConfig => GameDocument.Instance.ExcelLoader.GetExcelData<PetFreeConfig>();
        public Dictionary<PetUpType, Dictionary<int, PetFreeConfig>> PetFrees;

        /// <summary>
        /// key: 品质、种族
        /// </summary>
        public Dictionary<Vector2Int, PetBackConfig> PetBackDic = new Dictionary<Vector2Int, PetBackConfig>();



        public delegate void OnPetCompoundUpdateHandle(DischargeMode discharge,List<Reward> rewards);
        public event OnPetCompoundUpdateHandle OnPetCompoundUpdata;
        public event System.Action OnPetCompoundUpdataError;


        protected override void OnInit()
        {
            InitPetFreeConfig();

        }
        void InitPetFreeConfig()
        {
            PetFrees = new Dictionary<PetUpType, Dictionary<int, PetFreeConfig>>();
            foreach (PetFreeConfig it in petFreeConfig)
            {
                var type = (PetUpType)it.freetype;
                if (PetFrees.ContainsKey(type))
                {
                    PetFrees[type][it.lvl] = it;
                }
                else
                {
                    PetFrees.Add(type, new Dictionary<int, PetFreeConfig>() { { it.lvl, it } });
                }
            }
            var petBackCfg = GameDocument.Instance.ExcelLoader.GetExcelData<PetBackConfig>();
            foreach (PetBackConfig cfg in petBackCfg)
            {
                var key = new Vector2Int(cfg.rarity, cfg.petclass);
                PetBackDic.Add(key, cfg);
            }
        }

        /// <summary>
        /// 根据等级读取
        /// </summary>
        /// <param name="Lvl"></param>
        /// <returns></returns>
        public PetFreeConfig FindPetFree(PetUpType type, int Lvl)
        {
            if (PetFrees[type].ContainsKey(Lvl))
            {
                return PetFrees[type][Lvl];
            }
            else
            {
                Debug.LogError($"not find type :{type} lvl:{Lvl}");
            }
            return new PetFreeConfig();
        }
        public PetBackConfig GetPetBackCfg(int rarity, int petType)
        {
            var key = new Vector2Int(rarity, petType);
            if (PetBackDic.TryGetValue(key, out var value))
            {
                return value;
            }
            return null;
        }
        /// <summary>
        /// 宠物放生 discharge 0是放生宠物，1是重生宠物 2回退宠物
        /// </summary>
        /// <param name="petidList"></param>
        /// <param name="discharge">0是放生宠物，1是重生宠物 2回退宠物</param>
        public async void PetLeave(List<string> petidList, DischargeMode discharge)
        {
            List<string> idList = new List<string>();
            foreach (var item in petidList)
            {
                idList.Add(item);
            }
            var temp = new Google.Protobuf.Collections.RepeatedField<string>();
            temp.AddRange(idList);
            var response = await MessageSendHelper.CsPetdischarge(new CS_PetDisCharge()
            {
                Id = temp,
                Discharge = (int)discharge
            });
            if (response.Result.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OnPetCompoundUpdata?.Invoke(discharge,response.RewardList.ToList());
            }
            else
            {
                OnPetCompoundUpdataError?.Invoke();
                TipsView.ShowTipsView(response.Result.RetCode_, response.Result.Params);
            }
        }



        public override void Reset()
        {

        }
    }
}