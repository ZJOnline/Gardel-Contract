using ETModel.Proto;

namespace GameClass
{
    public abstract class MistVirtualServerItem
    {
        public abstract void Use();
    }

    public class MistVirtualServerItemSpeedUp : MistVirtualServerItem
    {
        private const int SPEED_BUFF_ID = 12;
        private const double SPEED_ADD_PRECENT = 0.4f;
        private long originSpeed;
        public override void Use()
        {
            MistBattleVirtualServer.Instance.Env.LocalPlayer.GetProperties().TryGetValue(MistUnitPropTypeEnum.MuptSpeed,out originSpeed);

            var add = originSpeed * SPEED_ADD_PRECENT;
            long speed = originSpeed + (long)add; 
            
            var hostId = MistBattleVirtualServer.Instance.Env.LocalPlayer.UnitId; 
            
            MistBattleVirtualServer.Instance.SC_PropertyChange(-1,MistUnitPropTypeEnum.MuptSpeed,speed);
            MistBattleVirtualServer.Instance.BuffMgr.AddBuff(hostId,SPEED_BUFF_ID,null,OnBuffEnd);
        }

        private void OnBuffEnd()
        {
            MistBattleVirtualServer.Instance.SC_PropertyChange(-1,MistUnitPropTypeEnum.MuptSpeed,originSpeed);
        }
    }
    public class MistVirtualServerItemManager
    {
        private MistBattleVirtualServer server;
        
        public MistVirtualServerItemManager(MistBattleVirtualServer s)
        {
            server = s;
        }

        public void Use(int itemCfgId)
        {
            switch (itemCfgId) //MistItemTypeEnum
            {
                case 7:
                    new MistVirtualServerItemSpeedUp().Use();
                    break;
            }
        }
        public void UseItemAndSkill(long hostId, int index)
        {
            var itemInfo = server.GetItemAndSkill(index);
            if (itemInfo == null || itemInfo.ItemCfgId == 0)
            {
                return;
            }
            Use(itemInfo.ItemCfgId);
            
            server.UseItemAndSkill(index);
        }

        public void Dispose()
        {
            
        }
    }
}