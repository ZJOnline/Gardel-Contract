using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using ETModel.Proto;
using UnityEngine;
using ETModel;

namespace GameClass
{
    public struct CMD_TakeInTreasureBag : IBattleCommandBase
    {
        //static List<int> s_cacheIntList = new List<int>() { 0, 0, 0, 0 };
        static readonly string CONFIG_BAGID_NAME = "bagid";
        private BattleCMD_TreasureBagTakeIn cmd;
        private MistBattleEnvironment m_env;

        public void Execute()
        {
            if (cmd.BagInfo == null || cmd.BagInfo.Count == 0) return;

            foreach (var bag in cmd.BagInfo)
            {
                var takedBag = m_env.GetUnitById(bag.TargetId) as TreasureBagUnit;
                var taker = m_env.GetUnitById(bag.TakerId);

                if (takedBag == null) continue;

                if (taker != null) takedBag.Taker = taker;

                MistBattleEnvironment.Instance.UnitSystem.RemoveUnit(takedBag.UnitId, true);
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_TreasureBagTakeIn.Parser.ParseFrom(cmdBytes);
            m_env = env;
            return this;
        }

        public string ToLog()
        {
            return $"福袋吸收->{cmd.BagInfo.count}个";
        }
    }
}
