using ETModel;
using ETModel.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    /// <summary> 管理单位Buff状态 </summary>
    public sealed class BuffSlot
    {
        private Dictionary<int, Buff> buffDict = new Dictionary<int, Buff>();
        private List<Buff> allBuff = new List<Buff>();
        public MistUnit Host { get; private set; }
        ExcelLoader configGetter => MistBattleEnvironment.ExcelGetter;

        public event Action<Buff> OnBuffUpdated;
        public event Action<Buff> OnBuffAdded;
        public event Action<Buff> OnBuffRemove;
        public event Action<int, float> OnTriggerEffect;

        public BuffSlot(MistUnit Host)
        {
            this.Host = Host;
        }

        public void ClearData()
        {
            ProgressBuff = null;
            buffDict.Clear();
            allBuff.Clear();
        }

        public Buff ProgressBuff { get; private set; }

        public void AddBuff(UnitBuffData buffData)
        {
            var newBuff = UpdateBuff(buffData);

            OnBuffAdded?.Invoke(newBuff);

            if (buffData.BuffId == MistBuffId.BOSS_KEY && Host.IsLocalUnit)
            {
                Debug.Log($"BOSS钥匙BUFF:{buffData.RemainLifeTime}");
                EventManager.Dispatch(EventId.OnMistLocalPlayerLootBossKey);
            }
        }

        public void TriggerEffect(int effectCfgId, float duration)
        {
            OnTriggerEffect?.Invoke(effectCfgId, duration);
        }

        /// <summary>
        /// 更新Buff信息,如果Buff已存在,则刷新Buff数据,否则创建新的Buff
        /// </summary>
        /// <param name="buffId"></param>
        /// <param name="stack"></param>
        /// <param name="lifeTime"></param>
        public Buff UpdateBuff(UnitBuffData buffData)
        {
            if (!buffDict.ContainsKey(buffData.BuffId))
            {
                var config = configGetter.GetExcelData<MistBuffConfig>()["id"][buffData.BuffId];
                var newBuff = new Buff(config, buffData);
                buffDict.Add(buffData.BuffId, newBuff);
                allBuff.Add(newBuff);
            }
            else
            {
                buffDict[buffData.BuffId].Merge(buffData);
            }
            OnBuffUpdated?.Invoke(buffDict[buffData.BuffId]);
            if (Host is PlayerUnit player && player.IsLocalPlayer)
                EventManager.Dispatch(EventId.OnMistLocalPlayerBuffChanged, player);
            updateTopProgressBuff();

            return buffDict[buffData.BuffId];
        }

        public void RemoveBuff(int buffId)
        {
            buffDict.TryGetValue(buffId, out Buff removeBuff);
            buffDict.Remove(buffId);
            allBuff.Remove(removeBuff);
            updateTopProgressBuff();
            if (removeBuff != null)
            {
                OnBuffRemove?.Invoke(removeBuff);
                if (Host is PlayerUnit player && player.IsLocalPlayer)
                    EventManager.Dispatch(EventId.OnMistLocalPlayerBuffChanged, player);
            }
        }

        public void Update()
        {
            for (int i = 0; i < allBuff.Count; i++)
            {
                var buff = allBuff[i];
                if (!buff.BuffPause)
                {
                    buff.CurrentLife -= Time.unscaledDeltaTime;
                    buff.CurrentLife = Mathf.Clamp(buff.CurrentLife, 0, float.MaxValue);
                }
            }
        }

        public bool HasBuff(int buffId)
        {
            return buffDict.ContainsKey(buffId);
        }

        public Buff GetBuff(int buffId)
        {
            if (buffDict.TryGetValue(buffId, out Buff value))
            {
                return value;
            }
            return null;
        }

        private void updateTopProgressBuff()
        {
            ProgressBuff = null;

            for (int i = 0; i < allBuff.Count; i++)
            {
                var buff = allBuff[i];
                if (buff.IsProgressBuff && buff.BuffId != MistBuffId.BOSS_KEY)
                {
                    ProgressBuff = buff;
                    break;
                }
            }
        }

        public List<Buff> GetAllBuff()
        {
            return allBuff;
        }
    }
}
