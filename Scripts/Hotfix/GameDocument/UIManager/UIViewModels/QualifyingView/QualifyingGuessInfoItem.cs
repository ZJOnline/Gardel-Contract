using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class QualifyingGuessInfoItem : UIControllerBase
    {
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name_LocalizationText;
        [UIFieldInit("Name")]
        public UnityEngine.UI.ContentSizeFitter Name_ContentSizeFitter;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower_Text;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.ContentSizeFitter BattlePower_ContentSizeFitter;
        [UIFieldInit("PetGrid")]
        public UnityEngine.UI.GridLayoutGroup PetGrid_GridLayoutGroup;
        [UIFieldInit("PetGrid")]
        public ETHotfix.UIControlPool PetGrid_UIControlPool;
        [UIFieldInit("headIcon")]
        public ETHotfix.AvatarController headIcon;

        List<IPetDisplay> petDiaplay = new List<IPetDisplay>();
        public void SetData(Proto.BattlePlayerInfo battlePlayerInfo)
        {
            if (battlePlayerInfo!=null)
            {
                Name_LocalizationText.text = battlePlayerInfo.PlayerInfo.PlayerName.ToString();
                //BattlePower_Text.text = (0).ToKMString();
                headIcon.SetData(battlePlayerInfo.PlayerInfo.AvatarBorder, battlePlayerInfo.PlayerInfo.Avatar, battlePlayerInfo.PlayerInfo.AvatarBorderRank);
                petDiaplay.Clear();
                foreach (var s in battlePlayerInfo.PetList)
                {
                    petDiaplay.Add(new PetDisplay(s.PetCfgId, s.PetLevel, s.PetRarity, s.Awake, s.EvolveLv));
                }
                PetGrid_UIControlPool.UpdateList<IPetDisplay, CommPetItem>(petDiaplay);
            }
        }
    }
}
