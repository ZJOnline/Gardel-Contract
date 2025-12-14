using Google.Protobuf;
using ETModel.Proto;
using UnityEngine;
using ETModel;

namespace GameClass
{
    public struct CMD_ItemSkillChanged : IBattleCommandBase
    {
        private BattleCMD_UpdateItemSkill cmd;
        private PlayerUnit target;

        public void Execute()
        {
            if (target != null)
            {
                foreach (var itemData in cmd.MistItemData)
                {
                    target.ItemBag.ChangeItem(itemData.Index, itemData.ItemCfgId,true);
                }

                target.RaiseItemChanged();
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_UpdateItemSkill.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.HostId) as PlayerUnit;
            return this;
        }

        public string ToLog()
        {
            return $"道具变化->Target:{target.UnitId},Content:{Dumper.DumpAsString(cmd)}";
        }
    }
}

