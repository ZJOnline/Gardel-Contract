using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class RoleInfoCrossArenaPetItem : UIControllerBase, IUIPool<RoleInfoCrossArenaPetInfo>
    {
        [UIFieldInit("Info")]
        public UnityEngine.GameObject Info;
        [UIFieldInit("RateNum")]
        public GameClass.UI.LocalizationText RateNum;
        [UIFieldInit("UseNum")]
        public GameClass.UI.LocalizationText UseNum;
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;

        public void PoolSetData(RoleInfoCrossArenaPetInfo data)
        {
            Info.gameObject.SetActive(data != null);
            if (data != null)
            {
                UseNum.text = $"{data.UseNum}{GameDocument.Instance.StrLib[83021]}";
                RateNum.text = $"{GameDocument.Instance.StrLib[83020]}{data.RateNum / RoleInfoCrossArenaControll.RaenaRatio:0}";

                var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(data.PetId);
                if (config != null)
                {
                    CommPetItem.SetPetConfig(config);
                }
            }
        }

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }
    }
}
