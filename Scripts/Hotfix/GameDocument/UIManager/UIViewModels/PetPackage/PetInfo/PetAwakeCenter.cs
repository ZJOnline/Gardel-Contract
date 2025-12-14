//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using ETHotfix.GameManager;
//using ETModel;
//using System.Linq;
//using ETHotfix.Proto;
//using Excel;
//using UnityEngine.UI;
//using System;
//using GameClass;
//using ETHotfix.PetUtils;

//namespace ETHotfix
//{
//    public partial class PetAwakeCenter : UIControllerBase
//    {
//        [UIFieldInit("fightNumber")]
//        public UnityEngine.UI.Text fightNumber_Text;
//        [UIFieldInit("fightNumber")]
//        public UnityEngine.UI.ContentSizeFitter fightNumber_ContentSizeFitter;
//        [UIFieldInit("fightNumber")]
//        public Coffee.UIExtensions.UIShiny fightNumber_UIShiny;
//        [UIFieldInit("fightNumber")]
//        public ETHotfix.RollingAdnShinyNumber fightNumber_RollingAdnShinyNumber;
//        [UIFieldInit("upLvl")]
//        public GameClass.UI.LocalizationText upLvl;
//        [UIFieldInit("normalAwake")]
//        public UnityEngine.GameObject normalAwake;
//        [UIFieldInit("awakBtn")]
//        public UnityEngine.UI.Image awakBtn_Image;
//        [UIFieldInit("awakBtn")]
//        public ButtonEx awakBtn_ButtonEx;
//        [UIFieldInit("awakBtn")]
//        public ETHotfix.ResCondtionBtn awakBtn_ResCondtionBtn;
//        [UIFieldInit("maxAwake")]
//        public UnityEngine.GameObject maxAwake;
//        [UIFieldInit("types")]
//        public List<GameClass.UI.LocalizationText> types;
//        [UIFieldInit("oldNumbers")]
//        public List<GameClass.UI.LocalizationText> oldNumbers;
//        [UIFieldInit("newNumbers")]
//        public List<GameClass.UI.LocalizationText> newNumbers;
//        [UIFieldInit("oldName")]
//        public GameClass.UI.LocalizationText oldName;
//        [UIFieldInit("newName")]
//        public GameClass.UI.LocalizationText newName;
//        [UIFieldInit("awkeBars")]
//        public ETHotfix.UIControlPool awkeBars_UIControlPool;
//        [UIFieldInit("awkeBars")]
//        public UnityEngine.UI.HorizontalLayoutGroup awkeBars_HorizontalLayoutGroup;
//        [UIFieldInit("effect")]
//        public UnityEngine.GameObject effect;
//        [UIFieldInit("lvlLimit")]
//        public UnityEngine.GameObject lvlLimit;
//        [UIFieldInit("lvlLimitText")]
//        public GameClass.UI.LocalizationText lvlLimitText;


//        PetInfo currentPetInfo = new PetInfo();
//        Dictionary<int, int> oldAwakeUpPropertie = new Dictionary<int, int>();
//        Dictionary<int, int> newAwakeUpPropertie = new Dictionary<int, int>();
//        public List<int> propertys = new List<int> { 1, 2, 3 };
//        PetViewManager manager;
//        protected override void OnAwake()
//        {
//            manager = GameDocument.Instance.PetViewManager;

//            //觉醒
//            awakBtn_ButtonEx.onClick.Add((Action)(() =>
//            {
//                if (PetTools.CheckLevelUp(PetUpType.upLvl, currentPetInfo))
//                {
//                    manager.PetLvlUp(currentPetInfo.petProto.Id, 2, currentPetInfo.petProto.PetUpLvl, null);
//                }
//                //else
//                //{
//                //    TipsView.ShowTipsView(strLib[566]);
//                //}
//            }));
//        }
//        protected override void OnShow()
//        {

//            effect.gameObject.SetActive(false);
//            //manager.OnPetAwakenUpdate += PetAwakenUpdate;
//            manager.OnPetAwaken += PetAwaken;
//            manager.PetUpdateAction += OnPetUpdate;
//            RefreshView();
//        }

//        private void OnPetUpdate(List<string> petIds)
//        {
//            foreach (var petId in petIds)
//            {
//                if (currentPetInfo.petProto.Id == petId)
//                {
//                    manager.PetInfoDic[petId].CopyTo(currentPetInfo);
//                    RefreshView(true);
//                    break;
//                }
//            }
//        }

//        protected override void OnHide()
//        {
//            //manager.OnPetAwakenUpdate -= PetAwakenUpdate;
//            manager.OnPetAwaken -= PetAwaken;
//            manager.PetUpdateAction -= OnPetUpdate;
//            if (effectCoroutine != null)
//            {
//                StopCoroutine(effectCoroutine);
//                effectCoroutine = null;
//            }
//        }


//        //private void PetAwakenUpdate(int petLvlUp, string petId)
//        //{
//        //    RefreshView();
//        //}
//        public void SetInfo(PetInfo petInfo)
//        {
//            currentPetInfo = petInfo;
//            //petInfo.CopyTo(currentPetInfo);
//            RefreshView();
//        }
//        public void RefreshView(bool isModify = false)
//        {
//            newAwakeUpPropertie.Clear();
//            oldAwakeUpPropertie.Clear();
//            int oldUpLvl = currentPetInfo.UpLvl;
//            int maxUpLvl = currentPetInfo.PetConfig.maxuplvl;
//            int newUpLvl = Mathf.Min(oldUpLvl + 1, maxUpLvl);
//            PetInfo newPetInfo = null;
//            newPetInfo = new PetInfo(currentPetInfo.PetConfig);
//            currentPetInfo.CopyTo(newPetInfo);
//            newPetInfo.petProto.PetUpLvl = 0;
//            newPetInfo.CalculationAndCreateProperty();


//            oldName.text = GameDocument.Instance.StrLib[currentPetInfo.PetConfig.petname].AddAwakeLvlString(oldUpLvl).SetPetNameByQuality(currentPetInfo.Rarity);
//            newName.text = GameDocument.Instance.StrLib[currentPetInfo.PetConfig.petname].AddAwakeLvlString(newUpLvl).SetPetNameByQuality(currentPetInfo.Rarity);
//            long atkIntNumber = (currentPetInfo.petProto.Ability.ToRealAbilityNumber() - newPetInfo.Ability.ToRealAbilityNumber());
//            Debug.Log("Atak===>>" + atkIntNumber);
//            fightNumber_RollingAdnShinyNumber.IsPlayRoll = isModify;
//            fightNumber_RollingAdnShinyNumber.SetNumber(atkIntNumber, currentPetInfo.petProto.Id);
//            var data = ETHotfix.GameDocument.Instance.PetViewManager.GetAwakeCfg(currentPetInfo.Id, oldUpLvl);
//            if (data != null)
//            {
//                foreach (var it in data.properties)
//                    oldAwakeUpPropertie.Add(it[0], it[1]);
//            }
//            data = ETHotfix.GameDocument.Instance.PetViewManager.GetAwakeCfg(currentPetInfo.Id, newUpLvl);
//            if (data != null)
//            {
//                foreach (var it in data.properties)
//                    newAwakeUpPropertie.Add(it[0], it[1]);
//            }
//            for (int i = 0; i < propertys.Count; i++)
//            {
//                int key = propertys[i];
//                int number = oldAwakeUpPropertie.ContainsKey(key) ? oldAwakeUpPropertie[key] : 0;
//                oldNumbers[i].text = number.ToKMString();

//                number = newAwakeUpPropertie.ContainsKey(key) ? newAwakeUpPropertie[key] : 0;
//                newNumbers[i].text = number.ToKMString();
//            }
//            UpdateAwakeUpLevel();
//            UpdatePetAwaken(currentPetInfo.petProto.PetUpLvl, currentPetInfo.petProto.Id);
//        }
//        /// <summary>
//        /// 更新觉醒数字
//        /// </summary>
//        void UpdateAwakeUpLevel()
//        {
//            List<List<int>> upconsume = PetTools.GetPetUpConsume(PetUpType.upLvl, currentPetInfo);
//            awkeBars_UIControlPool.UpdateList<List<int>, ConsumeBar>(upconsume);
//            awakBtn_ResCondtionBtn.SetCfgInfo(upconsume, EnumFunction.PetEvolution);

//        }
//        public void UpdatePetAwaken(int petLvlUp, string petId)
//        {
//            int upLvl = currentPetInfo.PetConfig.maxuplvl;
//            GameDocument.Instance.UIManager.ShowUI<TipsView>();

//            if (petLvlUp >= upLvl)
//            {
//                normalAwake.gameObject.SetActive(false);
//                maxAwake.SetActive(true);
//                lvlLimit.gameObject.SetActive(false);
//            }
//            else
//            {
//                var cfg = PetTools.GetPetUpConsumeCfg(PetUpType.upLvl, currentPetInfo.UpLvl, currentPetInfo.Id);
//                if (currentPetInfo.Level >= cfg.needpetlv)
//                {
//                    normalAwake.gameObject.SetActive(true);
//                    maxAwake.SetActive(false);
//                    lvlLimit.gameObject.SetActive(false);
//                }
//                else
//                {
//                    normalAwake.gameObject.SetActive(false);
//                    maxAwake.SetActive(false);
//                    lvlLimit.gameObject.SetActive(true);
//                    lvlLimitText.text = string.Format(GameDocument.Instance.StrLib[1663], cfg.needpetlv);
//                }
//            }
//        }
//        /// <summary>
//        /// 宠物觉醒提示
//        /// </summary>
//        /// <param name="isSucceed"></param>
//        private void PetAwaken(bool isSucceed)
//        {
//            //RefreshView();
//            if (isSucceed)
//            {
//                effect.gameObject.SetActive(true);
//                if (effectCoroutine != null)
//                {
//                    StopCoroutine(effectCoroutine);
//                    effectCoroutine = null;
//                }
//                effectCoroutine = StartCoroutine(PlayEffect());
//            }
//        }
//        Coroutine effectCoroutine;
//        IEnumerator PlayEffect()
//        {
//            effect.gameObject.SetActive(false);
//            yield return 1;
//            effect.gameObject.SetActive(true);
//        }
//    }
//}