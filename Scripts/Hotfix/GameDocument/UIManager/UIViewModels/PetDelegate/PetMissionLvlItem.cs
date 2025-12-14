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
    public partial class PetMissionLvlItem : UIControllerBase
    {
        [UIFieldInit("Level")]
        public GameClass.UI.LocalizationText Level;
        [UIFieldInit("PoolControl")]
        public UnityEngine.UI.VerticalLayoutGroup PoolControl_VerticalLayoutGroup;
        [UIFieldInit("PoolControl")]
        public ETHotfix.UIControlPool PoolControl_UIControlPool;
        PetDelegateManager manager;
        List<Vector2Int> vector2s = new List<Vector2Int>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetDelegateManager;
        }

        public void SetLevel(int level)
        {
            vector2s.Clear();
            Level.text = string.Format(GameDocument.Instance.StrLib[1839], level);
            var cfg = manager.GetPetMissionLvlCfgByLvl(level);
            double sum = cfg.missinratio.Sum(s => s[1]);
            foreach (var item in cfg.missinratio)
            {
                Vector2Int vector2 = new Vector2Int(item[0], (int)(item[1] * PropertyUtil.Hundred / sum));
                vector2s.Add(vector2);
            }
            vector2s = vector2s.OrderByDescending(s => s.x).ToList();
            int listCount = vector2s.Count;
            for (int i = 0; i < PetDelegateManager.MaxStar - listCount; i++)
            {
                vector2s.Add(Vector2Int.zero);
            }
            int sum1 = vector2s.Sum(s => s.y);
            var last = vector2s.Last();
            last.y = 100 - sum1 + last.y;//让总数为100
            vector2s.RemoveAt(vector2s.Count - 1);
            vector2s.Add(last);
            PoolControl_UIControlPool.UpdateList<Vector2Int, PetMissionLvlStarItem>(vector2s);
        }
    }
}