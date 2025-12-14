using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using GameClass.UI;

namespace ETHotfix
{
    public class MIstRuleUI_ActivityTimeCounter : UIControllerBase
    {
        [UIFieldInit("TimeValue")]
        public LocalizationImage timeValue;
        [UIFieldInit("tipTxt")]
        public Text tipTxt;

        protected override void OnAwake()
        {
            timeValue.NeedLocaliztion = false;
            timeValue.gameObject.SetActiveEx(false);
        }

        public async void SetRemain(int remainTimeSec)
        {
            if (timeValue.gameObject.activeSelf) return;
            timeValue.gameObject.SetActiveEx(true);

            for (int i = remainTimeSec; i >= 0; i--)
            {
                if (timeValue != null)
                {
                    switch (i)
                    {
                        case 3:
                            (timeValue as Image).SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_zhandou_mz_3, true);
                            break;
                        case 2:
                            (timeValue as Image).SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_zhandou_mz_2, true);
                            break;
                        case 1:
                            (timeValue as Image).SetSprite(UISpriteLoader.MistForestBattleUI._mwsl_zhandou_mz_1, true);
                            break;
                        default:
                            timeValue.SetSprite(UISpriteLoader.PetFightView._zhandou_mz_kaishi, true);
                            break;
                    }
                }
                else
                {
                    break;
                }
                await 1f;
            }

            timeValue.gameObject.SetActiveEx(false);
        }
    }
}
