using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public class MineAttackTip
    {
        public float RemainHandleTime;
        public int MineId;
        public bool IsTimeout => RemainHandleTime <= 0;

        public EnumMineLevel AttackedMineLevel { get; set; }
        public EnumMineQuality AttackedMineQuality { get;  set; }

        public bool IsHanded;

        public void UpdateTime()
        {
            RemainHandleTime = Mathf.Clamp(RemainHandleTime - Time.deltaTime, 0, RemainHandleTime);
        }
    }
}
