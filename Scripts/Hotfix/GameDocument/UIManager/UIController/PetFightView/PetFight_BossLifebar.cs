using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using ETHotfix.GameManager;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class PetFight_BossLifebar : UIControllerBase 
    {
        [UIFieldInit("progress")]
        Image ProgressImg;
        [UIFieldInit("Value")]
        Text LifebarValue;
        [UIFieldInit("shadowP")]
        Image ShadowProgress;

        private TweenerCore<float, float, FloatOptions> shadowAni;

        protected override void OnShow()
        {
            UpdateBossLifebar(GameDocument.Instance.FightManager.ActivityBossTotalDmg);

            EventManager.Regist(EventId.ActivityBossDmgUpdate, UpdateBossLifebar);
        }

        protected override void OnHide()
        {
            shadowAni?.Kill();
            EventManager.UnRegist(EventId.ActivityBossDmgUpdate, UpdateBossLifebar);
        }

        private void UpdateBossLifebar(object totalDmg)
        {
            var data = FightFormula.GetBossLifeValue((Fix64)totalDmg);
            ProgressImg.fillAmount = data.current / (float)data.maxValue;
            LifebarValue.text = $"{data.current:N0}/{data.maxValue:N0}";

            shadowAni?.Kill();
            if (ShadowProgress.fillAmount > ProgressImg.fillAmount)
                ShadowProgress.fillAmount = ProgressImg.fillAmount;
            else
                shadowAni = ILDotween.To(() => ShadowProgress.fillAmount, (x) => ShadowProgress.fillAmount = x, ProgressImg.fillAmount, 1f);
        }
    }
}

