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
    public class PatrolTreasureChestItem : UIControllerBase, IPatrolIcon
    {
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("greed")]
        public GameClass.UI.LocalizationText greed;
        [UIFieldInit("greedItem")]
        public CImage greedItem;
        [UIFieldInit("arrive")]
        public CImage arrive;

        PatrolPoint m_point;
        PatrolManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PatrolManager;
        }
        public void SetData(PatrolPoint point)
        {
            this.m_point = point;
            Icon.SetSprite(PatrolTools.LoadPatrolMapSprite(point.MapEnum));
            if (point == null)
            {
                Debug.LogError("point is null");
            }
            List<int> treasureGreedConfig = manager.GetTreasureGreedConfig(point.TreasureGreedConfig);
            if (treasureGreedConfig.Count == 0 || treasureGreedConfig[0] == -1)
            {
                greedItem.gameObject.SetActive(false);
            }
            else
            {
                greedItem.gameObject.SetActive(true);
                greed.text = string.Format(GameDocument.Instance.StrLib[1604], treasureGreedConfig[0], treasureGreedConfig[1]);
            }
            SetArriveActive(GameDocument.Instance.PatrolManager.HasShowPoints.Contains(point));
        }
        public void SetArriveActive(bool point)
        {
            arrive.gameObject.SetActive(point);
        }
    }
}