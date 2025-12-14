using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public struct ResonanceLvlData
    {
        public bool IsCurrentLvl;
        public int Rarity;
        public string Tip;
        public ResonanceLvlData(int rarity, string tip, bool isCurrentLvl)
        {
            Rarity = rarity;
            Tip = tip;
            IsCurrentLvl = isCurrentLvl;
        }
    }
    [UIViewModel("ResonanceLevelListView", EnumUIType.Window)]
    public partial class ResonanceLevelListView : UIViewModelBase
    {
        public void SetInfo(PetResonanceCfg cfg, bool isUnLock)
        {
            int currentRarity = cfg.needpet[0][1];
            List<ResonanceLvlData> list = new List<ResonanceLvlData>();
            foreach (var it in ResonanceManager.Ins.PetResonanceLevel[cfg.groupid])
            {
                int rarity = it.needpet[0][1];
                ResonanceLvlData lvlData = new ResonanceLvlData(rarity, GameDocument.Instance.StrLib[it.tip], isUnLock && currentRarity == rarity);
                list.Add(lvlData);
            }
            levels_UIControlPool.UpdateList<ResonanceLvlData, ResonanceLvlItem>(list);
        }
    }
}