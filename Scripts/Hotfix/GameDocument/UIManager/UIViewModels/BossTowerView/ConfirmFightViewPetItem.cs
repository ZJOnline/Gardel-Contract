using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class ConfirmFightViewPetItem : UIControllerBase
    {
        [UIFieldInit("PetItem")]
        public UnityEngine.GameObject PetItem;
        [UIFieldInit("Lock")]
        public UnityEngine.UI.Image Lock;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.ContentSizeFitter LockText_ContentSizeFitter;
        [UIFieldInit("LockText")]
        public GameClass.UI.LocalizationText LockText_LocalizationText;

        [UISerializable]
        public int Pos;

        private string CurPetIdx;

        private CommPetItem commPetItem;

        public PetInfo petInfo;
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetData(string petIdx, int LockSum)
        {
            var IsOpen = Pos <= LockSum;
            Lock.gameObject.SetActive(!IsOpen);
            if (IsOpen)
            {
                CurPetIdx = petIdx;
                Init();
            }
            else
            {
                LockStatus();
            }
        }
        private void LockStatus()
        {
            var config = GameDocument.Instance.PrepareWarManager.FindTeamPositionConfigById(Pos);
            if (config != null)
            {
                LockText_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[127], config.unlocklv);
            }
        }

        private void Init()
        {
            petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(CurPetIdx);

            if (petInfo != null)
            {
                if (commPetItem == null)
                {
                    commPetItem = CreateChildController<CommPetItem>(PrepareWarItem.AssetList.CommPetItem, PetItem.transform);
                }
                commPetItem.SetPet(petInfo);
                PetItem.gameObject.SetActive(true);

            }
            else
            {
                Lock.gameObject.SetActive(false);
                PetItem.gameObject.SetActive(false);
            }

        }
    }
}
