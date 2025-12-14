using System;
using System.Collections.Generic;
using ETModel.Proto;
using Excel;
using Google.Protobuf;
using GPCommon;

namespace GameClass
{
    public class MistVirualServerBuff
    {
        public int BuffId { private set; get; }
        public long HostId { private set; get; }
        protected MistBuffConfig buffConfig;

        public Action OnBuffTimeoutEnd;
        private Timer lifeTimer;

        protected MistVirualServerBuff(){}
        public static MistVirualServerBuff Create(long hostId, int buffId)
        {
            var buff = new MistVirualServerBuff();
            buff.SetData(hostId,buffId);
            buff.Start();
            return buff;
        }
        public void SetData(long hostId,int buffId)
        {
            buffConfig = MistBattleEnvironment.ExcelGetter.GetExcelData<MistBuffConfig>()["id"][buffId];
            BuffId = buffId;
            HostId = hostId;
        }

        public virtual void Start()
        {
            lifeTimer?.TryKill();
            lifeTimer = Timer.DelayAction(buffConfig.lifetime/1000.0f,OnBuffTimeOver);
            MistBattleVirtualServer.Instance.SC_AddBuff(HostId,BuffId,0,buffConfig.lifetime);
        }

        private void OnBuffTimeOver()
        {
            MistBattleVirtualServer.Instance.SC_RemoveBuff(HostId,BuffId);
            OnBuffTimeoutEnd?.Invoke();
            Dispose();
        }
        
        public virtual void End()
        {
            
        }
        /// <summary>
        /// 中断
        /// </summary>
        public virtual void Stop()
        {
            Dispose();
            MistBattleVirtualServer.Instance.SC_RemoveBuff(HostId,BuffId);
        }
        
        public virtual void Dispose()
        {
            lifeTimer?.TryKill();
        }
    }
    /// <summary>
    /// 加速buff
    /// </summary>
    // public class MistVirualServerBuffSpeedUp : MistVirualServerBuff
    // {
    //     public override void Start()
    //     {
    //         
    //     }
    //
    //     public override void End()
    //     {
    //         
    //     }
    //
    //     public override void Dispose()
    //     {
    //         
    //     }
    // }
    /// <summary>
    /// 读条buff
    /// </summary>
    // public class MistVirualServerBuffReadProgress : MistVirualServerBuff
    // {
    //     
    //     public override void Start()
    //     {
    //         int buffId = 3;
    //         BattleCMD_AddBuff buff = new BattleCMD_AddBuff
    //         {
    //             BuffData = new UnitBuffData
    //             {
    //                 HostId = toucher.UnitId,
    //                 BuffId = buffId,
    //                 StackCount = 0,
    //                 MaxLifeTime = 3000,
    //                 RemainLifeTime = 3000
    //             }
    //         };
    //         MistBattleEnvironment.Instance.CmdExecuter.ExecuteCommand<CMD_AddBuff>(buff.ToByteString(), MistBattleEnvironment.Instance);            
    //     }
    //
    //     public override void End()
    //     {
    //         throw new System.NotImplementedException();
    //     }
    //
    //     public override void Dispose()
    //     {
    //         throw new System.NotImplementedException();
    //     }
    // }
    
    public class MistVirualServerBuffManager
    {
        private MistBattleVirtualServer server;
        private Dictionary<int, MistVirualServerBuff> buffDict;

        public MistVirualServerBuffManager(MistBattleVirtualServer s)
        {
            server = s;
            buffDict = new Dictionary<int, MistVirualServerBuff>();
        }
        public void AddBuff(long hostId, int buffId, Action startCallback,Action endCallback)
        {
            var buff = MistVirualServerBuff.Create(hostId, buffId);
            buff.OnBuffTimeoutEnd = endCallback;
            // buffDict.Add(buffId,buff);
            buffDict[buffId] = buff;
            
            startCallback?.Invoke();
        }

        /// <summary>
        /// 中断buff
        /// </summary>
        /// <param name="buffId"></param>
        public bool StopBuff(int buffId)
        {
            if (!buffDict.ContainsKey(buffId))
            {
                return false;
            }
            buffDict[buffId].Stop();
            buffDict.Remove(buffId);
            return true;
        }
        public void Dispose()
        {
            foreach (var buff in buffDict)
            {
                buff.Value.Dispose();
            }
            buffDict.Clear();
        }
    }
}