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
using ETHotfix.PetUtils;
using GameClass;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class PatrolGetPetItem : UIControllerBase
    {
        private static PatrolGetPetItem choesPet;
        public static PatrolGetPetItem ChoesPet
        {
            get => choesPet;
        }
        [UIFieldInit("chose")]
        GameObject chose;
        [UIFieldInit("atkNumber")]
        Text atkNumber;
        [UIFieldInit("lookButton")]
        Button lookButton;
        [UIFieldInit("CommPetItem")]
        CommPetItem CommPetItem;
        [UIFieldInit("bg")]
        ButtonEx bg;
        IPetWithProperty petInfo;
        List<Rune> petRuneInfos;
        public PatrolChamberEvent ChamberEventIndex;
        List<SimpleArtifact> simpleArtifacts = null;
        List<Vector2Int> artifactsAdditions = null;
        List<int> newTitleId = null;
        public static void RestChoesPet()
        {
            if (choesPet != null)
            {
                choesPet.SetChoesImg(false);
                choesPet = null;
            }
        }
        protected override void OnAwake()
        {
            lookButton.onClick.Add(OnLook);
            bg.onClick.Add(OnChoesIt);
        }
        protected override void OnHide()
        {
            SetChoesImg(false);
        }
        private void OnChoesIt()
        {
            if (choesPet != null)
            {
                choesPet.SetChoesImg(false);
            }
            choesPet = this;
            choesPet.SetChoesImg(true);
        }
        public void SetChoesImg(bool enable)
        {
            chose.SetActive(enable);
        }

        private void OnLook()
        {
            GameDocument.Instance.UIManager.ShowUI<OtherPetInforView>().SetInfo(petInfo, petRuneInfos,0, 0,
              null, 0, null,  simpleArtifacts, artifactsAdditions, newTitleId);
        }

        public void SetPetInfo(PatrolChamberEvent chamberEvent, Pet pet, PatrolChamber chamber)
        {
            this.ChamberEventIndex = chamberEvent;
            int gemCfgId = string.IsNullOrEmpty(pet.GemId) ? 0 : int.Parse(pet.GemId);
            this.petInfo = new PetWithPropertyInfo(pet, gemCfgId);
            this.petRuneInfos = chamber.PetRuneList.ToList();
            foreach (var rune in petRuneInfos)
            {
                rune.RunePet = string.Empty;
            }
            newTitleId = chamber.NewTitleId.ToList();
            CommPetItem.SetPet(petInfo);
            simpleArtifacts = chamber.Artifact.ToList();
            artifactsAdditions = PetTools.GetArtifactPropertys(chamber.ArtifactAdditionKeys, chamber.ArtifactAdditionValues);
            atkNumber.text = petInfo.Ability.ToKMString();
        }

        public void SetPetInfo(int petIdx, PatrolChamber chamber)
        {
            SetPetInfo((PatrolChamberEvent) petIdx, chamber.PetList[petIdx], chamber);
        }
    }
}