using ETHotfix;
using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Excel;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using System;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;

namespace ETHotfix
{
    public enum CommPetItemPrefabType
    {
        CommPetItem,
        CommPetItemSkin
    }
    public class CommPetItem : UIControllerBase, IUIPool<IPetDisplay>, IUIPool<IBasePet>
    {
        [UIFieldInit("QualityItemPetVariant")]
        QualityItem QualityItem;

        [UIFieldInit("lvlParent")]
        public GameObject lvlParent;


        [UIFieldInit("lvlParent")]
        public CanvasGroup lvlParentGroup;

        [UIFieldInit("petLevel")]
        public Text petLevel;

        [UIFieldInit("lvlBg")]
        public Image lvlBg;

        [UIFieldInit("petType")]
        public Image petType;

        [UIFieldInit("petName")]
        public Text petName;
        [UIFieldInit("blackMask")]
        public GameObject blackMask;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;

        [UIFieldInit("inTeam")]
        public GameObject inTeam;
        [UIFieldInit("lock")]
        public GameObject lockObj;
        [UIFieldInit("petChange")]
        public GameObject petChange;
        [UIFieldInit("target")]
        public Transform target;
        [UIFieldInit("GemIcon")]
        public UnityEngine.UI.Image GemIcon;

        [UIFieldInit("di")]
        public CImage di;
        [UIFieldInit("bottomPetCore")]
        public CImage bottomPetCore;

        SimpleUIBehaviour SimpleUIBehaviour;

        [UISerializable]
        public bool NeedAutoScale = true;
        [UISerializable]
        public bool IsShowLvl = true;
        RectTransform Trans;
        public Vector2 baseSize = new Vector2(80, 80);
        readonly Color balckColor = new Color(0.5f, 0.5f, 0.5f);
        protected override void OnAwake()
        {
            SimpleUIBehaviour = gameObject.GetComponent<SimpleUIBehaviour>();
            Trans = gameObject.transform as RectTransform;
            SetLocalScale();
            if (NeedAutoScale)
                SimpleUIBehaviour.SizeChangeAction += Target_SimpleUIBehaviour_SizeChangeAction;
        }

        private void Target_SimpleUIBehaviour_SizeChangeAction()
        {
            SetLocalScale();
        }

        public void SetLocalScale()
        {
            if (NeedAutoScale)
            {
                target.localScale = new Vector3(Trans.rect.width / baseSize.x, Trans.rect.height / baseSize.y, 1);
            }
        }

        protected override void OnShow()
        {

        }
        public void SetBalck(bool isBlack)
        {
            blackMask.SetActive(isBlack);
            if (isBlack)
            {
                lvlParentGroup.alpha = 0.5f;
                //petLevel.color = new Color(1, 0.9f, 0.58f, 0.5f);
                if (petName != null)
                    petName.color = balckColor;
                if (bottomPetCore != null)
                    bottomPetCore.color = balckColor;
            }
            else
            {
                lvlParentGroup.alpha = 1;
                //petLevel.color = Color.white;
                if (petName != null)
                    petName.color = Color.white;
                if (bottomPetCore != null)
                    bottomPetCore.color = Color.white;
            }

        }
        #region  通用接口

        public void SetPet(PetInfo petInfo, bool Showcolor = false)
        {
            if (petInfo != null)
            {
                SetView(petInfo.PetConfig, petInfo.Rarity, petInfo.GemId, petInfo.Level, petInfo.EvolveLv, Showcolor);
                //if (petInfo.IsMap)
                //{
                //    petLevel.text = GameDocument.Instance.StrLib[1787];
                //}
                //else
                {
                    petLevel.text = CommonTools.GetLvlString(petInfo.petProto.PetLvl);
                }
            }
        }
        public void SetPet(LogicPetData petInfo, bool Showcolor = false)
        {
            if (petInfo != null)
            {
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petInfo.petCfgId];
                if (config == null) return;
                SetView(config, petInfo.petRarity, petInfo.GemId, petInfo.petLevel, petInfo.petEvolutionLvl, Showcolor);
            }
        }
        public void SetPet(IPetDisplay petInfo, bool Showcolor = false)
        {
            if (petInfo != null)
            {
                SetView(petInfo.PetConfig, petInfo.Rarity, petInfo.GemId, petInfo.Level, petInfo.EvolveLv, Showcolor);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="petInfo"></param>
        public void SetPet(PetFight_CardItem.ICardItemData petInfo)
        {
            if (petInfo != null)
            {
                var petCore = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(petInfo.PetId).petcore;
                SetView(0, petInfo.IconRes, petInfo.Pettype, petInfo.Quility, string.Empty, petInfo.PetLevel, 0, false, petCore);
            }
        }
        public void SetPet(PetDisplayInfo petInfo)
        {
            if (petInfo != null)
            {
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petInfo.PetBookId];
                if (config == null) return;
                SetView(config, petInfo.PetRarity, string.Empty, petInfo.PetLevel, petInfo.PetEvolveLv, false);
            }
        }
        public void SetPet(BattlePetData petInfo, bool Showcolor = false)
        {
            if (petInfo != null)
            {
                var config = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][petInfo.PetCfgId];
                if (config == null) return;
                SetView(config, petInfo.PetRarity, string.Empty, petInfo.PetLevel, petInfo.EvolveLv, Showcolor);
            }
        }
        public void SetView(PetBaseProperties petConfig, int rarity, string gemId, int petLvl, int evolveLv, bool showColor)
        {
            SetView(petConfig.petname, GameDocument.Instance.PetViewManager.GetPetHeadIcon(petConfig, evolveLv), petConfig.pettype, rarity, gemId, petLvl, evolveLv, showColor, petConfig.petcore);
        }

        private void SetPetCore(int petCore, PetRarity petRarity)
        {
            if (petCore == 0)
            {
                bottomPetCore.gameObject.SetActive(false);
                di?.SetSprite(petRarity.Cfg.nopetcorebg);
                return;
            }
            bool isPetCore = petCore.IsPetCore();

            if (isPetCore)
            {
                di?.SetSprite(petRarity.Cfg.petcorebg);
            }
            else
            {
                di?.SetSprite(petRarity.Cfg.nopetcorebg);
            }
            if (isPetCore)
            {
                bottomPetCore.gameObject.SetActive(true);
                bottomPetCore.SetSprite(petRarity.Cfg.petcoredecoration);
            }
            else
            {
                bottomPetCore.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// 底层接口
        /// </summary>
        /// <param name="petConfig">配置</param>
        /// <param name="rarity">品质</param>
        /// <param name="gemId">宝石id</param>
        /// <param name="petLvl">宠物等级</param>
        /// <param name="evolveLv">进化等级</param>
        /// <param name="showColor">是否根据宠物的觉醒等级显示颜色</param>
        public void SetView(int name, string icon, int type, int rarity, string gemId, int petLvl, int evolveLv, bool showColor, int petCore)
        {
            PetRarity petRarity = rarity.GetRarityInfo();
            QualityItem.SetInfo(icon, petRarity.Index, petRarity.IsHightRarity);
            petType.SetTypeRes(type);
            lvlParent.gameObject.SetActive(IsShowLvl);
            GemIcon.gameObject.SetActive(!string.IsNullOrEmpty(gemId));
            petLevel.text = CommonTools.GetLvlString(petLvl);
            //petLevelStar.SetStar(petInfo.Star);
            if (petName != null && name > 0)
            {
                if (showColor)
                {
                    petName.text = GameDocument.Instance.StrLib[name].AddEvolveLvString(evolveLv).SetPetNameByQuality(rarity);
                }
                else
                {
                    petName.text = GameDocument.Instance.StrLib[name].AddEvolveLvString(evolveLv);
                }
            }
            SetPetCore(petCore, petRarity);
        }

        #endregion

        /// <summary>
        /// 设置预览宠物item展示 没有等级，品质为初始品质
        /// </summary>
        /// <param name="petInfo"></param>
        /// <param name="starLvl"></param>
        public void SetPreviewPet(PetBaseProperties petInfo, int rarity = -1)
        {
            if (petInfo != null)
            {
                if (rarity == -1)
                {
                    rarity = petInfo.startrarity;
                }
                PetRarity petRarityInfo = rarity.GetRarityInfo();
                QualityItem.SetInfo(petInfo.petres, petRarityInfo.Index, petRarityInfo.IsHightRarity);
                GemIcon.gameObject.SetActive(false);
                petType.SetTypeRes(petInfo.pettype);
                petLevel.text = "";
                lvlParent.gameObject.SetActive(false);
                if (petName != null)
                {
                    petName.text = GameDocument.Instance.StrLib[petInfo.petname];
                }
                SetPetCore(petInfo.petcore, petRarityInfo);
            }
        }
        public void SetUnknownPet(int petrarity, int pettype)
        {
            QualityItem.SetUnknownPet(petrarity);
            GemIcon.gameObject.SetActive(false);
            if (pettype > 0)
            {
                petType.SetTypeRes(pettype);
            }
            else
            {
                petType.gameObject.SetActive(false);
            }
            petLevel.text = "";
            lvlParent.gameObject.SetActive(false);
            if (petName != null)
            {
                petName.text = "";
            }
            PetRarity petRarityInfo = petrarity.GetRarityInfo();
            SetPetCore(0, petRarityInfo);

        }
        public void SetPetConfig(PetBaseProperties petInfo, int lv = 0, int rairty = 0, int evolveLv = 0)
        {
            PetRarity petRarity = rairty.GetRarityInfo();
            var headIcon = GameDocument.Instance.PetViewManager.GetPetHeadIcon(petInfo, evolveLv);
            QualityItem.SetInfo(headIcon, petRarity.Index, petRarity.IsHightRarity);
            GemIcon.gameObject.SetActive(false);
            petType.SetTypeRes(petInfo.pettype);
            petLevel.text = CommonTools.GetLvlString(lv);
            //petLevel.text = lv == 0 ? CommonTools.GetLvlString(petInfo.maxrarity.GetPetMaxLvlByRarity()) : CommonTools.GetLvlString(lv);
            //petLevel.text = lv == -1 ? CommonTools.GetLvlString("?") : CommonTools.GetLvlString(lv);
            lvlParent.gameObject.SetActive(lv > 0);
            if (lvlBg != null)
                lvlBg.gameObject.SetActive(lv > 0);
            //petLevelStar.SetStar(rairty == 0 ? petInfo.maxstar : rairty);
            //petFrameBg.SetQualityResBg(petInfo.petrarity);
            if (petName != null)
            {
                petName.text = GameDocument.Instance.StrLib[petInfo.petname];
            }
            SetPetCore(petInfo.petcore, petRarity);
        }



        /// <summary>
        /// 设置为宠物信息里的头像
        /// </summary>
        /// <param name="info"></param>
        public void SetPetInfoHeadIcon(PetBaseProperties petInfo, int petrarity, int evolveLv)
        {
            petType.gameObject.SetActive(true);

            PetRarity petRarity = petrarity.GetRarityInfo();
            QualityItem.SetInfo(GameDocument.Instance.PetViewManager.GetPetHeadIcon(petInfo, evolveLv), petRarity.Index, petRarity.IsHightRarity);

            petType.SetTypeRes(petInfo.pettype);
            petLevel.text = "";
            lvlParent.gameObject.SetActive(false);
            GemIcon.gameObject.SetActive(false);
            //petFrameBg.SetQualityResBg(petInfo.petrarity);
            if (petName != null)
            {
                petName.text = GameDocument.Instance.StrLib[petInfo.petname];
            }
            SetPetCore(petInfo.petcore, petRarity);
        }
        public void SetPetDebrisIcon(PetDebrisInfo petDebrisInfo)
        {
            PetRarity petRarity = petDebrisInfo.petDebrisConfig.debrisrarity.GetRarityInfo();
            QualityItem.SetInfo(petDebrisInfo.petDebrisConfig.icon1, petRarity.Index, petRarity.IsHightRarity);
            GemIcon.gameObject.SetActive(false);
            if (petDebrisInfo.petDebrisConfig.debristype == 0)
            {
                petType.gameObject.SetActive(false);
            }
            else
            {
                petType.SetTypeRes(petDebrisInfo.petDebrisConfig.debristype);
            }
            if (petName != null)
            {
                petName.text = GameDocument.Instance.StrLib[petDebrisInfo.petDebrisConfig.name];
            }
            if (petLevel != null)
            {
                lvlParent.gameObject.SetActive(false);
                petLevel.text = string.Empty;
            }
            int petId = petDebrisInfo.petDebrisConfig.petid;

            int petCore = petDebrisInfo.petDebrisConfig.petcore;
            if (petId > 0)
            {
                var cfg = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(petId);
                petCore = cfg.petcore;
            }
            SetPetCore(petCore, petRarity);
        }
        public void SetRedPoint(string nodeName, string insObj)
        {
            comRedPoint.SetPoint(nodeName, insObj);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="isInTeam">组队</param>
        /// <param name="isLock">锁定</param>
        /// <param name="isChange">转化中</param>
        public void SetStatus(Pet pet)
        {
            bool isInTeam = pet.PetTeamStatus > 0;
            bool isLock = pet.PetLockStatus > 0;
            bool isChange = pet.PetChangeStatus > 0;
            SetBalck(isInTeam || isLock || isChange);
            if (isLock)
            {
                lockObj.SetActive(true);
                petChange.SetActive(false);
                inTeam.SetActive(false);
            }
            else if (isChange)
            {
                lockObj.SetActive(false);
                petChange.SetActive(true);
                inTeam.SetActive(false);
            }
            else if (isInTeam)
            {
                lockObj.SetActive(false);
                petChange.SetActive(false);
                inTeam.SetActive(true);
            }
            else
            {
                petChange.SetActive(false);
                lockObj.SetActive(false);
                inTeam.SetActive(false);
            }

        }
        public void RestRedPtState()
        {
            comRedPoint.Rest();
        }

        public void PoolSetData(IPetDisplay data)
        {
            SetPet(data);
        }
        public void SetUIGray()
        {
            QualityItem.SetUIGray();
            petType.SetUIGray();
            bottomPetCore.SetUIGray();
        }
        public void Recovery()
        {
            QualityItem.Recovery();
            petType.Recovery();
            bottomPetCore.Recovery();
        }
        /// <summary>
        /// 只显示品质和icon
        /// </summary>
        /// <param name="data"></param>
        public void PoolSetData(IBasePet data)
        {
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][data.Id];
            if (config == null) return;
            SetPreviewPet(config, data.Rarity);
        }
    }
}
