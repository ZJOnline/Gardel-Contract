using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("PetZone", EnumUIType.Window)]
    public partial class PetZone : UIViewModelBase
    {
        private int Index;

        private List<string> petIdx;
        protected override void OnAwake()
        {
            Ok_ButtonEx.onClick.Add(() => 
            {
                GameDocument.Instance.PlayerManager.SetPetZone(petIdx,()=> { Hide(); });
            });
            Close.onClick.Add(() => Hide());
        }

        protected override void OnShow()
        {
            petIdx = GameDocument.Instance.PlayerManager.PetZone.Select(s => s.LinkPetIdx).ToList();
            GameDocument.Instance.PlayerManager.OnPetZoneUpdate += PetZone_OnPetZoneUpdate;
            Init();
        }

        private void PetZone_OnPetZoneUpdate()
        {
            Init();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnPetZoneUpdate -= PetZone_OnPetZoneUpdate;
        }
        private void Init()
        {
            List<PetInfo> petInfos = GameDocument.Instance.PetViewManager.PetLvlSortList.Select((it)=>it.GetPetInfo()).ToList();
            ScrollView_LoopListView.UpdateList<PetInfo, PetZoneItem>(this, petInfos, (item) =>
            {
                item.action = OnClickItem;
                item.SetState(petIdx);
            });
        }
        public void setIndex(int index)
        {
            Index = index;
        }
        private void OnClickItem(PetZoneItem item)
        {
            if (petIdx.Contains(item.pet.petProto.Id))
            {
                petIdx.Remove(item.pet.petProto.Id);
                Init();
            }
            else
            {
                if (petIdx.Count < 5)
                {
                    petIdx.Add(item.pet.petProto.Id);
                    Init();
                }
            }
        }
    }
}

