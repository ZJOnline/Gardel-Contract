using ETHotfix.GameManager;
using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System.Linq;

namespace ETHotfix
{
    public class MainLinePassTeamPetItem : UIControllerBase, IUIPool<IPetDisplay>
    {
        [UIFieldInit("Lock")]
        public GameObject Lock;

        [UIFieldInit("CommPetItem")]
        public CommPetItem petInfo;

        [UIFieldInit("CommPetItem")]
        public ButtonEx petItemBtn;

        private IPetWithProperty petInfoinfo;
        private PetDict petDict;
        int borderId;
        int headId;
        string playerName;
        int avatarRankIndex;
        string playerId;
        List<SimpleArtifact> simpleArtifacts;
        List<Vector2Int> artifactsAdditions;
        List<int> newTitleIds;
        protected override void OnAwake()
        {
            petItemBtn.onClick.Add(() =>
            {
                if (petInfoinfo != null && petDict != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<OtherPetInforView>().SetInfo(petInfoinfo, petDict.Runes.ToList(), borderId, headId, playerName, avatarRankIndex, playerId, simpleArtifacts, artifactsAdditions, newTitleIds);
                }
            });
        }

        public void SetData(PetDict petDict, int borderId, int headId, string playerName, int avatarRankIndex, List<SimpleArtifact> simpleArtifacts, List<Vector2Int> artifactsAdditions, List<int> titleId, string playerId = "")
        {
            this.petDict = petDict;
            this.borderId = borderId;
            this.headId = headId;
            this.playerName = playerName;
            this.avatarRankIndex = avatarRankIndex;
            this.playerId = playerId;
            this.simpleArtifacts = simpleArtifacts;
            this.artifactsAdditions = artifactsAdditions;
            this.newTitleIds = titleId;

            Lock.gameObject.SetActive(false);
            petInfo.gameObject.SetActive(petDict != null);
            if (petDict != null)
            {
                if (petDict.Pet != null)
                {
                    petInfoinfo = new PetWithPropertyInfo(petDict.Pet, petDict.Gem != null ? petDict.Gem.GemConfigId : 0);
                    petInfo.SetPet(petInfoinfo);
                }
            }
        }
        public void SetData(PetVo pet)
        {

            petItemBtn.interactable = false;         

            Lock.gameObject.SetActive(false);
            petInfo.gameObject.SetActive(pet != null);
            if (pet != null)
            {
                petInfo.Show();
                var petDisplay = new PetDisplay(pet.PetId, pet.PetLv, pet.Rarity);
                petInfo.SetPet(petDisplay);
            }
            else {
                petInfo.Hide();
            }
        }
        public void PoolSetData(IPetDisplay data)
        {
            Lock.gameObject.SetActive(false);
            petInfo.gameObject.SetActive(data != null);
            if (data != null)
            {
                petInfo.SetPet(data);
            }
        }
    }


}
