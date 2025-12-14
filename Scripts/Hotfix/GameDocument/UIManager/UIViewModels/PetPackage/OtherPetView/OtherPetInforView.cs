using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using GameClass;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using ETHotfix.PetUtils;
using UnityEngine.EventSystems;
using Google.Protobuf.Collections;

namespace ETHotfix
{
    [UIViewModel("OtherPetInforView", EnumUIType.Window)]
    public partial class OtherPetInforView : UIViewModelBase
    {
        PetViewManager manager;
        IPetWithProperty petInfo;
        List<Rune> runesData;
        PetGemInfo petGem;
        List<int> titleIds = new List<int>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            close.onClick.Add(Hide);

            for (int i = 0; i < equipRunes_EquipRune.Count; i++)
            {
                equipRunes_EquipRune[i].Init(i + 1);
                equipRunes_EquipRune[i].ClickRuneItem = OnClickRune;
            }
            petGemItem.clickAction = (it) =>
            {
                if (petGem != null)
                    GameDocument.Instance.UIManager.ShowUI<PetGemTip>().SetData(petGem);
            };
            equipToggle_CommToggle.ChoesAction += EquipToggle_CommToggle_ChoesAction;
            artifactToggle_CommToggle.ChoesAction += ArtifactToggle_CommToggle_ChoesAction;
            titleToggle_CommToggle.ChoesAction += TitleToggle_CommToggle_ChoesAction;
            equipNode.gameObject.SetActive(true);
            artifactNode.gameObject.SetActive(false);
            TitleNode.gameObject.SetActive(false);
        }
        protected override void OnShow()
        {
            equipToggle_CommToggle.ChoesIt();
            artifactToggle_CommToggle.NotChoesIt();
            titleToggle_CommToggle.NotChoesIt();
        }
        private void ArtifactToggle_CommToggle_ChoesAction(object arg1, bool arg2)
        {
            artifactNode.gameObject.SetActive(arg2);
        }

        private void EquipToggle_CommToggle_ChoesAction(object arg1, bool arg2)
        {
            equipNode.gameObject.SetActive(arg2);
        }


        private void TitleToggle_CommToggle_ChoesAction(object arg1, bool arg2)
        {
            TitleNode.gameObject.SetActive(arg2);
        }

        #region 外部接口
        public void SetPetCfg(int cfg, int lvl = 1, int rarity = 1)
        {
            var config = manager.FindPetCfgByBookId(cfg);
            SetPet(new PetWithPropertyInfo(new Pet() { Id = cfg.ToString(), PetLvl = lvl, PetRarity = rarity, PetBookId = cfg }), new List<Rune>(), null, null, null);
            SetPlayerHead(0, 0, 0, null, null);
        }
        public void SetInfo(string extra)
        {
            Dictionary<string, object> datas = ObjectToStringUtil.AnalysisPetStr(extra);
            Pet pet = (Pet)datas[ObjectToStringUtil.Pet];
            var runes = (List<Rune>)datas[ObjectToStringUtil.Rune];
            int gemId = (int)datas[ObjectToStringUtil.Gem];
            List<SimpleArtifact> simpleArtifacts = (List<SimpleArtifact>)datas[ObjectToStringUtil.Artifact];
            List<Vector2Int> artifactsAdditions = (List<Vector2Int>)datas[ObjectToStringUtil.ArtifactAddition];
            int avatarId = (int)datas[ObjectToStringUtil.AvatarId];
            int avatarBorderId = (int)datas[ObjectToStringUtil.AvatarBorderId];
            string playerName = (string)datas[ObjectToStringUtil.PlayerName];
            int rank = (int)datas[ObjectToStringUtil.Rank];
            string playerId = (string)datas[ObjectToStringUtil.PlayerId];
            List<int> titleId = (List<int>)datas[ObjectToStringUtil.TitleId];

            PetWithPropertyInfo petInfo = new PetWithPropertyInfo(pet, gemId);

            SetInfo(petInfo, runes, avatarBorderId, avatarId, playerName, rank, playerId, simpleArtifacts, artifactsAdditions, titleId);
        }

        public void SetInfo(SC_StrongestPetDetail detail, int avatarId, int avatarBorder, string playerName, int rankIndex)
        {
            List<Vector2Int> addtions = PetTools.GetArtifactPropertys(detail.ArtifactAdditionKeys, detail.ArtifactAdditionValues);

            SetInfo(new PetWithPropertyInfo(detail.Pet, detail.GemCfgId), detail.Runes.ToList(), avatarBorder, avatarId, playerName, rankIndex, detail.PlayerId, detail.Artifact.ToList(), addtions, detail.NewTitleId.ToList());
        }
        /// <summary>
        /// 外部通用接口
        /// </summary>
        /// <param name="pet"></param>
        /// <param name="runeDatas"></param>
        /// <param name="borderId"></param>
        /// <param name="headId"></param>
        /// <param name="playerName"></param>
        /// <param name="avatarRankIndex"></param>
        /// <param name="playerId"></param>
        /// <param name="simpleArtifacts"></param>
        /// <param name="artifactsAdditions"></param>
        public void SetInfo(IPetWithProperty pet, List<Rune> runeDatas, int borderId, int headId, string playerName, int avatarRankIndex, string playerId = "", List<SimpleArtifact> simpleArtifacts = null, List<Vector2Int> artifactsAdditions = null, List<int> titleId = null)
        {
            SetPet(pet, runeDatas, simpleArtifacts, artifactsAdditions, titleId);
            SetPlayerHead(headId, borderId, avatarRankIndex, playerId, playerName);

        }
        #endregion
        #region 基础方法

        private void SetPlayerHead(int headId, int borderId, int avatarRankIndex, string playerId, string playerName)
        {
            //if (headId == 0)
            //{
            //    BestFightPetComp_BestFightPetComp.Hide();
            //}
            //else
            //{
            //    BestFightPetComp_BestFightPetComp.Show();
            //    BestFightPetComp_BestFightPetComp.SetInfo(borderId, headId, avatarRankIndex, playerName, playerId);
            //}
            this.playerName.text = string.Format(GameDocument.Instance.StrLib[3931],playerName);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pet"></param>
        /// <param name="runeDatas"></param>
        /// <param name="gemId"></param>
        /// <param name="isAddExtraProp">是否增加自己的额外属性</param>
        private void SetPet(IPetWithProperty pet, List<Rune> runeDatas, List<SimpleArtifact> simpleArtifacts, List<Vector2Int> artifactsAdditions, List<int> titleIds)
        {
            runesData = runeDatas;
            this.titleIds = titleIds;
            petInfo = pet;
            petInfoView.InitInfo(petInfo);
            foreach (var item in equipRunes_EquipRune)
            {
                item.RestView();
            }
            if (runesData != null)
            {
                foreach (Rune it in runesData)
                {
                    PetRuneProperties petRune = GameDocument.Instance.RuneManager.PetRuneBaseFindId(it.RuneBookId);
                    int runesuit = petRune.runesuit;
                    int index = petRune.runetype - 1;
                    equipRunes_EquipRune[index].EquiRune(it);
                }
            }

            foreach (var item in skills_PetSkillIconItem)
            {
                item.gameObject.SetActive(false);
            }
            int j = 0;
            int evolutionIndex = -1;
            int petLvl = petInfo.Level;
            for (int i = 0; i < petInfo.PetConfig.skill.Count; i++)
            {
                PetSkillConfig skillConfig = manager.PetSkillByIdFindId(petInfo.PetConfig.skill[i]);
                if (skillConfig != null && skillConfig.showonui == 1)
                {
                    if (skillConfig.kind != (int)FightLogic_Hotfix.Scripts.Skill.SkillKindEnum.Evolution)
                    {
                        if (skills_PetSkillIconItem.Count <= j)
                        {
                            Debug.LogError($"宠物 id=>>{petInfo.PetConfig.petid}多配置了多余{skills_PetSkillIconItem.Count}个技能");
                            continue;
                        }
                        skills_PetSkillIconItem[j].SetInfo(petInfo.PetConfig, i, petLvl, petInfo.EvolveLv);
                        j++;
                    }
                    else
                    {
                        evolutionIndex = i;
                    }
                }
            }
            if (evolutionIndex >= 0)
            {
                EvolutionSkillIconItem_PetSkillIconItem.Show();
                EvolutionSkillIconItem_PetSkillIconItem.SetInfo(petInfo.PetConfig, evolutionIndex, petLvl, petInfo.EvolveLv);
            }
            else
            {
                EvolutionSkillIconItem_PetSkillIconItem.Hide();
            }
            petGemItem.gameObject.SetActive(pet.GemCfgId != 0);
            if (pet.GemCfgId != 0)
            {
                Gem gem = new Gem();
                gem.GemConfigId = pet.GemCfgId;
                petGem = new PetGemInfo(gem);
                if (petGem != null)
                    petGemItem.SetData(petGem);
                var rarityInfo = petGem.Rarity.GetRarityInfo();
                string raritySprite = string.Empty;
                switch (rarityInfo.Index)
                {
                    case 0:
                    case 1:
                        raritySprite = UISpriteLoader.PetView._grxx_lv;
                        break;
                    case 2:
                        raritySprite = UISpriteLoader.PetView._grxx_lan;
                        break;
                    case 3:
                        raritySprite = UISpriteLoader.PetView._grxx_zi;
                        break;
                    case 4:
                        raritySprite = UISpriteLoader.PetView._grxx_ceng;
                        break;
                    case 5:
                        raritySprite = UISpriteLoader.PetView._qq;
                        break;
                    default:
                        raritySprite = UISpriteLoader.PetView._qq;
                        break;
                }
                equipGemBg.SetSprite(raritySprite);

            }
            artifactNode.SetInfo(simpleArtifacts, artifactsAdditions);
            TitleNode.SetTitles(titleIds);
        }
        #endregion

        private void OnClickRune(int index)
        {
            int type = index;
            Rune info = runesData.FirstOrDefault((it) => GameDocument.Instance.RuneManager.PetRuneBaseFindId(it.RuneBookId).runetype == type);
            if (info != null)
            {
                int suitId = GameDocument.Instance.RuneManager.PetRuneBaseFindId(info.RuneBookId).runesuit;
                int count = 0;
                foreach (var it in runesData)
                {
                    if (it != info && GameDocument.Instance.RuneManager.PetRuneBaseFindId(it.RuneBookId).runesuit == suitId)
                    {
                        count++;
                    }
                }
                GameDocument.Instance.UIManager.ShowUI<OtherRuneView>().SetRuneInfo(info, count);
            }
        }
    }
}
