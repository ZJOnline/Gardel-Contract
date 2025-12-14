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
    public interface IPatrolIcon
    {
        void SetData(PatrolPoint point);
        void SetArriveActive(bool isActivie);
    }
    public class PatrolNormalItem : UIControllerBase, IPatrolIcon
    {
        [UIFieldInit("name")]
        public GameClass.UI.LocalizationText name_LocalizationText;
        [UIFieldInit("name")]
        public UnityEngine.UI.Outline name_Outline;
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("arrive")]
        public CImage arrive;

        public void SetData(PatrolPoint point)
        {
            name_LocalizationText.text = PatrolTools.LoadPatrolMapName(point.MapEnum);
            Icon.SetSprite(PatrolTools.LoadPatrolMapSprite(point.MapEnum));
            SetArriveActive(GameDocument.Instance.PatrolManager.HasShowPoints.Contains(point));
        }

        public void SetArriveActive(bool isActivie)
        {
            arrive.gameObject.SetActive(isActivie);
        }
    }
}