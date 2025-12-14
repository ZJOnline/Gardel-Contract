using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class ChallengeReadyFightItem : UIControllerBase
    {
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        [UIFieldInit("PetGrid")]
        public UnityEngine.UI.GridLayoutGroup PetGrid_GridLayoutGroup;
        [UIFieldInit("PetGrid")]
        public ETHotfix.UIControlPool PetGrid_UIControlPool;
        [UIFieldInit("TeamToggles")]
        public UnityEngine.UI.HorizontalLayoutGroup TeamToggles_HorizontalLayoutGroup;
        [UIFieldInit("TeamToggles")]
        public UnityEngine.UI.ToggleGroup TeamToggles_ToggleGroup;
        [UIFieldInit("Toggles")]
        public List<CImage> Toggles_Image;
        [UIFieldInit("Toggles")]
        public List<UnityEngine.UI.Toggle> Toggles_Toggle;
        [UIFieldInit("Toggles")]
        public List<ToggleAudioPlayer> Toggles_ToggleAudioPlayer;
        [UIFieldInit("headIcon")]
        public ETHotfix.AvatarController headIcon;
        [UIFieldInit("Lv")]
        public UnityEngine.UI.Text Lv;
        [UIFieldInit("Vip")]
        public UnityEngine.UI.Text Vip;
        [UIFieldInit("TitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl TitleIdentifyControl_TitleIdentifyControl;
        [UIFieldInit("TitleIdentifyControl")]
        public UnityEngine.UI.HorizontalLayoutGroup TitleIdentifyControl_HorizontalLayoutGroup;


        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetInfo(ChallengData challengData)
        {
            Name.text = challengData.PlayerName;
            headIcon.SetData(challengData.AvatarBorder,challengData.AvatarId,challengData.AvatarBorderRank);
            Vip.text = challengData.VipLv.ToString();
            Lv.text = challengData.PlayerLv.ToString();
            TitleIdentifyControl_TitleIdentifyControl.SetTitle(challengData.TitleId);

            if (challengData.IsSelf)
            {
                List<IPetDisplay> petDisplays = new List<IPetDisplay>();
                var teamInfo = GameDocument.Instance.PrepareWarManager.TeamInfos[GameDocument.Instance.PrepareWarManager.Selection];
                foreach (var item in teamInfo.PetMap)
                {
                    var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                    if (petInfo != null)
                    {
                        petDisplays.Add(petInfo);
                    }
                }
                BattlePower_Text.text = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteMainLineCheckPoint, teamInfo.TeamNum).ToKMString();
                PetGrid_UIControlPool.UpdateList<IPetDisplay, CommPetItem>(petDisplays);
            }
            else
            {
                PetGrid_UIControlPool.UpdateList<IPetDisplay, CommPetItem>(challengData.Pets);
                BattlePower_Text.text = challengData.Ability.ToKMString();
            }
        }
    }
}
