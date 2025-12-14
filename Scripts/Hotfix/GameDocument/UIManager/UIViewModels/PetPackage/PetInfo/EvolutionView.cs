//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using ETModel;
//using GameClass;
//using ETHotfix.GameManager;
//using System.Linq;
//using Excel;
//using ETHotfix.PetUtils;
//using ETHotfix.Proto;

//namespace ETHotfix
//{
//    /// <summary>
//    /// 宠物进化(1-5星升星)
//    /// </summary>
//    [UIViewModel("EvolutionView", EnumUIType.Window)]
//    public partial class EvolutionView : UIViewModelBase
//    {
//        private PetInfo petinfo;
//        private PetViewManager manager;
//        private BagManager bagManager;
//        private PlayerManager playerMnager;
//        private StrLib strLib;
//        protected override void OnAwake()
//        {
//            manager = GameDocument.Instance.PetViewManager;
//            bagManager = GameDocument.Instance.BagManager;
//            playerMnager = GameDocument.Instance.PlayerManager;
//            strLib = GameDocument.Instance.StrLib;
//            evolve_ButtonEx.onClick.Add(() =>
//            {
//                if (PetTools.CheckLevelUp(PetUpType.star, petinfo))
//                {
//                    manager.PetLvlUp(petinfo.petProto.Id, 1, petinfo.petProto.PetStar, null); this.Hide();
//                }
//                //else
//                //{
//                //    TipsView.ShowTipsView(strLib[566]);
//                //}

//            });
//            Btn_Close.onClick.Add(() => Hide());
//        }
//        public void Init(PetInfo petinfo)
//        {
//            this.petinfo = petinfo;
//            List<PetUpProperties> petUpProperty = new List<PetUpProperties>();
//            manager.PetUpPropertirs.TryGetValue(PetUpType.star, out petUpProperty);

//            //Debug.Log($"star{petinfo.petProto.PetStar}MaxStar{petinfo.PetConfig.maxstar}");
//            PetLevelStar1_PetLevelStarWithBalck.SetStar(petinfo.petProto.PetStar, petinfo.PetConfig.maxstar);
//            PetLevelStar2_PetLevelStarWithBalck.SetStar(petinfo.petProto.PetStar + 1, petinfo.PetConfig.maxstar);
//            currentLvl.text = petinfo.petProto.PetLvl.ToString();
//            var runes = manager.GetPetRunes(petinfo.petProto.Id);
//            Dictionary<int, double> currentDic = runes.GetSumPropety(petinfo.petProto);

//            currentAtk.text = currentDic[(int)PetProperty.Attack].ToIntStr();
//            currentDef.text = currentDic[(int)PetProperty.Defensive].ToIntStr();
//            currentHp.text = currentDic[(int)PetProperty.Health].ToIntStr();


//            int upPetStar = petinfo.petProto.PetStar + 1;
//            Dictionary<int, double> nextDic = runes.GetSumPropety(petinfo.PetConfig.petid, petinfo.petProto.PetLvl, upPetStar, petinfo.petProto.PetUpLvl);

//            maxlvl.text = petUpProperty.FirstOrDefault(s => s.lvl == upPetStar).maxlvl.ToString();

//            upAtk.text = nextDic[(int)PetProperty.Attack].ToIntStr();
//            upDef.text = nextDic[(int)PetProperty.Defensive].ToIntStr();
//            upHp.text = nextDic[(int)PetProperty.Health].ToIntStr();


//            List<List<int>> upconsume = PetTools.GetPetUpConsume(PetUpType.star, petinfo);
//            gold_ConsumeBar.SetCfgInfo(upconsume[0], true, true);
//            diamond_ConsumeBar.SetCfgInfo(upconsume[1], true, true);
//        }
//    }
//}