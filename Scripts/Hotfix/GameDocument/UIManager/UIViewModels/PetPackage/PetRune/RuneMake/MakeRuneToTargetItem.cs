using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class MakeRuneToTargetItem : UIControllerBase, IUIPool<Rune>
    {
        [UIFieldInit("currentRune")]
        public ETHotfix.PetRuneItem currentRune;
        [UIFieldInit("nextRune")]
        public ETHotfix.PetRuneItem nextRune;

        RuneManager runeManager;
        private Rune m_rune;
        RuneRarityUp rarityUpInfo;

        protected override void OnAwake()
        {
            runeManager = GameDocument.Instance.RuneManager;
        }
        public void SetData(Rune petRuneInfo)
        {
            m_rune = petRuneInfo;
            rarityUpInfo = runeManager.GetRarityUpInfo(petRuneInfo.RuneBookId);
            currentRune.SetData(m_rune);
            Rune targetRune = new Rune();
            m_rune.CopyToOtherRune(targetRune);
            targetRune.RuneBookId = rarityUpInfo.TargetRuneId;
            nextRune.SetData(targetRune);
        }

        public void PoolSetData(Rune data)
        {
            SetData(data);
        }
    }
}
