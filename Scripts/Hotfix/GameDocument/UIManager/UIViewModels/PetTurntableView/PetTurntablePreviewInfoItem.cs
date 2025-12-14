using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class PreviewInfo
    {
        public RewardView rewardView;
        public float thousand;
        public int RewardLv;
    }
    public class PetTurntablePreviewInfoItem : UIControllerBase, IUIPool<PreviewInfo>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;

        public void PoolSetData(PreviewInfo data)
        {
            if (data!=null)
            {
                CommItem_CommItem.SetData(data.rewardView);
                CommItem_CommItem.OpenEffectByActivity();
                Name.text = data.rewardView.Name;
                Number.text = $"{(data.thousand*100):N1}%";
            }
        }
    }
}
