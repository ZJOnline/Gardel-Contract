using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 录像功能差异设置
    /// </summary>
    public static class RecordDifferencesSetting
    {
        public const bool EnableRecord = true;
        public static void ShowBattleDetailView(long battleRecordId)
        {
            GameDocument.Instance.FightManager.ShowBattleDetailView(battleRecordId);
        }
    }
}