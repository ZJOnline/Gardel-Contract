using System.Collections.Generic;
using ETHotfix.Proto;
using SuperScrollView;

namespace ETHotfix
{
    public class ContestArenaQueueViewQueueItem : UIControllerBase, ILoopListItem<CrossArenaQueue>
    {
        [UIFieldInit("NumText")]
        public UnityEngine.UI.Text NumText;
        [UIFieldInit("AvatarController")]
        public ETHotfix.AvatarController AvatarController;
        [UIFieldInit("NameText")]
        public UnityEngine.UI.Text NameText;
        [UIFieldInit("BattlePower")]
        public UnityEngine.UI.Text BattlePower;
        [UIFieldInit("TeamList")]
        public UnityEngine.UI.HorizontalLayoutGroup TeamList_HorizontalLayoutGroup;
        [UIFieldInit("TeamList")]
        public ETHotfix.UIControlPool TeamList_UIControlPool;


        private int itemIndex;
        private LoopListViewItem loopListViewItem;
        public void SetItemIndex()
        {
            loopListViewItem = gameObject.GetComponent<LoopListViewItem>();
            itemIndex = loopListViewItem.ItemIndex;
            NumText.text = (itemIndex + 1).ToString();
        }
        
        public async void SetData(CrossArenaQueue data)
        {
            AvatarController.SetData(data.Base.AvatarBorder, data.Base.Avatar,
                data.Base.AvatarBorderRank);

            NameText.text = data.Base.PlayerName;
            BattlePower.text = data.Power.ToKMString();

            List<IPetDisplay> petInfos = new List<IPetDisplay>();
            for (int i = 0; i < data.Pet.Count && i < 5; i++)
            {
                var pet = data.Pet[i];
                petInfos.Add(new PetInfo(pet.PetCfgId.ToString(),pet.PetCfgId,pet.Grade,pet.Lv));
            }
            TeamList_UIControlPool.UpdateList<IPetDisplay,CommPetItem>(petInfos);
            
            await Awaiters.NextFrame;
            SetItemIndex();            
        }
    }
}