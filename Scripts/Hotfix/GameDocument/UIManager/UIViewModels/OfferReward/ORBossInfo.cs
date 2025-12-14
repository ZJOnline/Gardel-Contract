using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using FightLogic_Hotfix.Scripts.Data.LogicData;

namespace ETHotfix
{
    public class ORBossInfo : UIControllerBase
    {
        [UIFieldInit("ImageHead")]
        public CImage ImageHead;
        [UIFieldInit("Buff")]
        public CImage Buff;
        [UIFieldInit("TextBuff")]
        public GameClass.UI.LocalizationTextEx TextBuff_LocalizationTextEx;
        [UIFieldInit("TextBuff")]
        public UnityEngine.UI.Outline TextBuff_Outline;
        [UIFieldInit("TextPower")]
        public GameClass.UI.LocalizationTextEx TextPower;
        [UIFieldInit("ImageIcon")]
        public CImage ImageIcon;
        [UIFieldInit("TextConsume")]
        public GameClass.UI.LocalizationTextEx TextConsume;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {

        }

        public void SetData(OfferRewardMonster data)
        {
            //战力处理
            long sumFightValue = 0;
            FightMakeBuff buffconfig = GameDocument.Instance.ExcelLoader.GetExcelData<FightMakeBuff>()["id"][data.FightMakeId];
            if (buffconfig != null)
            {
                List<Vector2Int> buffVector = new List<Vector2Int>();
                foreach (var it in buffconfig.enemybuffs)
                {
                    buffVector.Add(new Vector2Int() { x = it, y = 1 });
                }
                sumFightValue = FightPowerUtils.GetFightMakeSumFight(data.FightMakeId, 1, buffVector);//总战力
            }
            else
            {
                sumFightValue = FightPowerUtils.GetFightMakeSumFight(data.FightMakeId);
            }
            TextPower.text = sumFightValue.ToKMString();
            //buff处理
            LogicPetData petdata = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(data.FightMakeId);
            if (petdata.initBuffList.Count > 0)
            {
                Buff.gameObject.SetActive(true);
                var config = GameDocument.Instance.BossTowerManager.GetBuffDispById(petdata.initBuffList[0]);
                if (config != null)
                {
                    TextBuff_LocalizationTextEx.text = GameDocument.Instance.StrLib[config.name];
                }
            }
            else
            {
                Buff.gameObject.SetActive(false);
            }
            //头像处理
            var petconfig = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petdata.petCfgId];
            if (petconfig != null)
            {
                ImageHead.SetSprite(petconfig.petres);
            }
            else
            {
                Debug.LogError("PetBaseProperties 不存在Id " + petdata.petCfgId);
            }
        }
    }
}
