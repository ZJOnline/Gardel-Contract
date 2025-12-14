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
    public class PatrolBossItem : UIControllerBase, IPatrolIcon
    {
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("protectionCover")]
        public UnityEngine.Animation protectionCover;
        [UIFieldInit("arrive")]
        public CImage arrive;

        public const string animation2 = "ui_xkmj_hudun_02";
        public const string animation1 = "ui_xkmj_hudun_01";

        public void SetData(PatrolPoint point)
        {
            Icon.SetSprite(PatrolTools.LoadPatrolMapSprite(point.MapEnum));
            if (GameDocument.Instance.PatrolManager.PlayerStatus.ObtainBossKey)
            {
                protectionCover.gameObject.SetActive(false);
            }
            else
            {
                protectionCover.gameObject.SetActive(true);
                protectionCover.Play(animation1);
            }
            SetArriveActive(GameDocument.Instance.PatrolManager.HasShowPoints.Contains(point));
        }
        /// <summary>
        /// 播放防护罩消失的动画
        /// </summary>
        public async ETTask PlayDisappearCover()
        {
            protectionCover.gameObject.SetActive(true);
            protectionCover.CrossFade(animation2);
            await protectionCover.GetClip(animation2).length;
            protectionCover.gameObject.SetActive(false);
        }
        public void SetArriveActive(bool isActivie)
        {
            arrive.gameObject.SetActive(isActivie);
        }
    }
}