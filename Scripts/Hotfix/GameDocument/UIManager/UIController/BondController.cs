using ETModel;
using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class BondController : UIControllerBase
    {
        [UISerializable]
        public bool isShowEffect = false;

        [UIFieldInit("natureLights")]
        public List<GameObject> NatureLights;
        [UIFieldInit("wildLights")]
        public List<GameObject> WildLights;
        [UIFieldInit("hellLights")]
        public List<GameObject> HellLights;
        [UIFieldInit("abyssLights")]
        public List<GameObject> AbyssLights;
        [UIFieldInit("Bg")]
        public ButtonEx BgButton;

        private UIEffectObject effect;

        private Dictionary<PetType, int> CurbondData = new Dictionary<PetType, int>();


        List<PetTeamVibration> ResonanceDic = new List<PetTeamVibration>();
        protected override void OnAwake()
        {
            BgButton.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<BondageInfoView>().SetData(CurbondData);
                //GameDocument.Instance.UIManager.ShowUI<ResonanceView>().SetData(ResonanceDic);
                // GameDocument.Instance.UIManager.ShowUI<ActivatedEffectView>().SetData(CurbondData, ResonanceDic);
            });
        }

        public void SetData(IDictionary<PetType, int> bondData)
        {
            foreach (var item in bondData)
            {
                SetData(item.Key, item.Value);
            }
 
        }

        public void SetData(IDictionary<int, int> bondData)
        {
            foreach (var item in bondData)
            {
                SetData((PetType)item.Key, item.Value);
            }
        }

        public void SetData<PetData>(IDictionary<int, int> bondData, List<PetData> list = null) where PetData : IBasePet
        {
            //List<PetTeamResonance> dic = ResonanceManager.Ins.GetTeamResonances(list);
            //SetData(bondData, dic);
            SetData(bondData);
        }


        public void TurnOff()
        {
            foreach (var go in NatureLights)
                go.SetActive(false);
            foreach (var go in WildLights)
                go.SetActive(false);
            foreach (var go in HellLights)
                go.SetActive(false);
            foreach (var go in AbyssLights)
                go.SetActive(false);

            CurbondData.Clear();
        }

        public void SetData(PetType race, int number, bool dataIsLevel = false)
        {
            if (race == PetType.All) return;

            int level = dataIsLevel ? number : GetRaceLevel(race, number);
            List<GameObject> lightLevelList = null;
            switch (race)
            {
                case PetType.Abyss:
                    lightLevelList = AbyssLights;
                    break;
                case PetType.Hell:
                    lightLevelList = HellLights;
                    break;
                case PetType.Nature:
                    lightLevelList = NatureLights;
                    break;
                case PetType.Wild:
                    lightLevelList = WildLights;
                    break;
            }

            for (int i = 0; i < lightLevelList.Count; i++)
            {
                var light = lightLevelList[i];
                bool needLight = i <= level - 1;
                if (isShowEffect == true && !light.activeSelf && needLight)
                {
                    StartCoroutine(ShowEffect());
                }
                light.SetActive(needLight);
            }

            CurbondData[race] = dataIsLevel ? GetRaceNumberByLevel(race, number) : number;
        }

        /// <summary> 获取指定种族的羁绊激活等级 </summary>
        public int GetCurrentLevel(PetType race)
        {
            CurbondData.TryGetValue(race, out int number);
            return GetRaceLevel(race, number);
        }

        public IEnumerator ShowEffect()
        {
            if (effect == null)
            {
                effect = CreateUIEffect(UIEffectloader.ui_xsyd_jiban_01, gameObject.transform);
            }
            else
            {
                effect.gameObject.SetActive(true);
            }
            yield return new WaitForSeconds(0.6f);
            effect.gameObject.SetActive(false);
        }

        /// <summary>
        /// 获得羁绊激活等级(从1开始，0表示未激活等级)
        /// </summary>
        /// <param name="race"></param>
        /// <param name="petNumber"></param>
        /// <returns></returns>
        int GetRaceLevel(PetType race, int petNumber)
        {
            for (int i = GameDocument.Instance.GameConfig.bondlevel.Count - 1; i >= 0; i--)
            {
                var levelNumber = GameDocument.Instance.GameConfig.bondlevel[i];
                if (petNumber >= levelNumber) return i + 1;
            }

            return 0;
        }

        int GetRaceNumberByLevel(PetType race, int petLevel)
        {
            for (int i = GameDocument.Instance.GameConfig.bondlevel.Count - 1; i >= 0; i--)
            {
                var number = GameDocument.Instance.GameConfig.bondlevel[i];
                if (petLevel == i + 1) return number;
            }

            return 0;
        }
    }
}
