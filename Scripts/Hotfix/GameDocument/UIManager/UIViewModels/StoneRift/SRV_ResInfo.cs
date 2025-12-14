using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class SRV_ResInfo : UIControllerBase, IUIPool<RewardView>
    {
        [UIFieldInit("ResIcon")]
        public CImage ResIcon;
        [UIFieldInit("TextSpeed")]
        public GameClass.UI.LocalizationTextEx TextSpeed;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void PoolSetData(RewardView data)
        {
            ResIcon.SetSprite(data.Icon);
            TextSpeed.text = $"<color=#FFE99E>{data.Num}</color><color=#9d9089>/h</color>"; 
        }
    }
}
