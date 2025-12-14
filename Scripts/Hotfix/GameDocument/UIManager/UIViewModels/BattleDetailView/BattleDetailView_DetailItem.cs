using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using DG.Tweening;

namespace ETHotfix
{
    public class PetBattleDetailData
    {
        public PetStatisticData PetStatisticData;
        public BattleResultEnum WinnerResult;
        public long MaxDamageValue;
        public long MaxCureValue;
        public long MaxDamagedValue;
        public string PlayerId;

        public bool isLeft;
        public bool FirstShow = true;
    }

    public class BattleDetailView_DetailItem : UIControllerBase, ILoopListItem<PetBattleDetailData>
    {
        public bool IsWinner { get; internal set; }

        [UIFieldInit("bgWin")]
        public Image bgWin;
        [UIFieldInit("bgLose")]
        public Image bgLose;
        [UIFieldInit("CommItem")]
        public CommItem CommItem;
        [UIFieldInit("DamageTxt")]
        public Text DamageTxt;
        [UIFieldInit("HealTxt")]
        public Text HealTxt;
        [UIFieldInit("DRTxt")]
        public Text DamagedTxt;

        [UIFieldInit("DamageProgress")]
        public Slider DamageProgress;
        [UIFieldInit("HealProgress")]
        public Slider HealProgress;
        [UIFieldInit("DRProgress")]
        public Slider DamagedProgress;

        private List<Tweener> animations = new List<Tweener>();

        public void SetData(PetBattleDetailData data)
        {
            if (animations.Count > 0)
            {
                foreach (var ani in animations)
                    ani.Kill();
                animations.Clear();
            }

            if (data.WinnerResult == BattleResultEnum.Draw)
            {
                bgWin.gameObject.SetActive(data.isLeft);
                bgLose.gameObject.SetActive(!data.isLeft);
            }
            else
            {
                bgWin.gameObject.SetActive(data.WinnerResult == BattleResultEnum.Win);
                bgLose.gameObject.SetActive(data.WinnerResult == BattleResultEnum.Lose);
            }

            var petData = data.PetStatisticData;
            var petInfo = new PetInfo(new Pet
            {
                PetBookId = petData.PetBookId,
                PetLvl = petData.PetLvl,
                PetRarity = petData.PetRarity,
                PetUpLvl = 1
            });
            CommItem.SetPet(petInfo);

            var battleRecorders = data.PetStatisticData.StatisticData;

            long damage = battleRecorders.Damage;
            long cure = battleRecorders.Cure;
            long damaged = battleRecorders.Damaged;

            float damagePer = data.MaxDamageValue == 0 ? 0 : damage / (float)data.MaxDamageValue;
            float curePer = data.MaxCureValue == 0 ? 0 : cure / (float)data.MaxCureValue;
            float damagedPer = data.MaxDamagedValue == 0 ? 0 : damaged / (float)data.MaxDamagedValue;

            if (data.FirstShow)
            {
                DamageTxt.text = "0";
                HealTxt.text = "0";
                DamagedTxt.text = "0";

                DamageProgress.value = 0;
                HealProgress.value = 0;
                DamagedProgress.value = 0;

                animations.Add(ILDotween.To(() => DamageProgress.value, (x) => { DamageProgress.value = x; DamageTxt.text = (data.MaxDamageValue * x).ToKMString(); }, damagePer, 1f));
                animations.Add(ILDotween.To(() => HealProgress.value, (x) => { HealProgress.value = x; HealTxt.text = (data.MaxCureValue * x).ToKMString(); }, curePer, 1f));
                animations.Add(ILDotween.To(() => DamagedProgress.value, (x) => { DamagedProgress.value = x; DamagedTxt.text = (data.MaxDamagedValue * x).ToKMString(); }, damagedPer, 1f));
            }
            else
            {
                DamageTxt.text = damage.ToKMString();
                HealTxt.text = cure.ToKMString();
                DamagedTxt.text = damaged.ToKMString();

                DamageProgress.value = damagePer;
                HealProgress.value = curePer;
                DamagedProgress.value = damagedPer;

            }
            data.FirstShow = false;
        }
    }
}
