using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class CATWinItem : UIControllerBase
    {
        [UIFieldInit("ui_lianshen_shengxing_001")]
        public UnityEngine.Animation ui_lianshen_shengxing_001;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }

        public void SetState_Default()
        {
            ui_lianshen_shengxing_001.Play("ui_lianshen_shengxing_001");
        }

        public async void SetState_UnLock()
        {
            ui_lianshen_shengxing_001.Play("ui_lianshen_shengxing_002");
            while (ui_lianshen_shengxing_001.IsPlaying("ui_lianshen_shengxing_002"))
            {
                await Awaiters.EndOfFrame;
            }
            SetState_Win();
        }

        public void SetState_Win()
        {
            ui_lianshen_shengxing_001.Play("ui_lianshen_shengxing_003");
        }
    }
}
