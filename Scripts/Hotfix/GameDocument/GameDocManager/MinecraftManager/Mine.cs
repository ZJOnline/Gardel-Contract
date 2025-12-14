using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    /// <summary> 矿区类 </summary>
    public class Mine
    {
        /// <summary> 矿区状态 </summary>
        public EnumMineState State { get; private set; }
        /// <summary> 矿区品质 </summary>
        public EnumMineQuality Quality { get; private set; }
        /// <summary> 矿区等级 </summary>
        public EnumMineLevel Level { get; private set; }
        /// <summary> 矿区可选奖励列表 </summary>
        public List<RewardView> RewardOptions { get; private set; }
        /// <summary> 矿区掠夺和占领消耗券的数量 </summary>
        public int TicketCostCount => 1;
        /// <summary> 开采持续时间(秒) </summary>
        public float RemainMineTime => Mathf.Clamp(ExploitTotalTime - exploitTimeDelta, 0, ExploitTotalTime);
        /// <summary> 矿脉转换倒计时 </summary>
        public float RemainChangeConfigTime => Mathf.Clamp(changeConfigDelta, 0, changeConfigDelta);
        /// <summary> 状态最大持续时间(秒) </summary>
        public float ExploitTotalTime { get; private set; }
        /// <summary> 矿区ID,唯一标识 </summary>
        public int ID { get; private set; }
        /// <summary> 拥有者名称 </summary>
        public string OwnerName { get; private set; }
        /// <summary> 拥有者PlayerId </summary>
        public long OwnerId { get; private set; }
        /// <summary> 是否是自己拥有的矿脉 </summary>
        public bool IsSelfOwned => GameDocument.Instance.PlayerManager.PlayerIdInLong == OwnerId;
        /// <summary> 矿区部署的宠物部队血量百分比 </summary>
        public float MinePetFormHPTotalPer { get; private set; }
        /// <summary>
        /// 玩家称号
        /// </summary>
        public int PlayerTitleId { get; private set; }
        /// <summary> 矿脉驻扎宠物阵容 </summary>
        public async ETTask<List<PetItemData>> GetStandPetList()
        {
            var response = await MessageSendHelper.CsMinepetform(new CS_MinePetForm { MineId = ID.ToString() });
            List<PetItemData> res = new List<PetItemData>();
            foreach (var petData in response.PetData)
            {
                res.Add(new PetItemData(petData));
            }

            return res;
        }

        /// <summary> 当数据发生改变时触发事件 </summary>
        public event Action OnMineDataChanged;

        float exploitTimeDelta = 0;
        float changeConfigDelta = 0;

        public Mine(MineInfo mineData)
        {
            Parse(mineData);
        }

        public void Parse(MineInfo mineData)
        {
            State = mineData.State;
            Quality = mineData.GetQuality();
            Level = mineData.GetLevel();
            MinePetFormHPTotalPer = mineData.RemainHPRate.NetLong2Float();
            RewardOptions = mineData.GetRewardOption();
            exploitTimeDelta = mineData.ExploitTime * 0.001f;
            changeConfigDelta = mineData.ChangeConfigRemainTime * 0.001f;
            ExploitTotalTime = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineBaseConfig>()["type"][mineData.CfgId].needexploittime;
            ID = int.Parse(mineData.Id);
            if (mineData.OwnerInfo != null)
            {
                OwnerName = mineData.OwnerInfo.PlayerName;
                OwnerId = long.Parse(mineData.OwnerInfo.PlayerId);
                PlayerTitleId = mineData.OwnerInfo.TitleId;
            }
            else
            {
                OwnerId = default;
                OwnerName = default;
            }


            OnMineDataChanged?.Invoke();
        }

        public void UpdateTime()
        {
            if (State == EnumMineState.EmsProducting)
            {
                exploitTimeDelta += Time.unscaledDeltaTime;
            }
            changeConfigDelta -= Time.unscaledDeltaTime;
        }
    }
}