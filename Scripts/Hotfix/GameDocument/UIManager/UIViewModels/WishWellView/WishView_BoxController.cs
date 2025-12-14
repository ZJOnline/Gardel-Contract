using ETHotfix.GameManager;
using ETModel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class WishView_BoxController : UIControllerBase
    {
        [UIFieldInit("Animation")]
        public Animation animationController;
        [UIFieldInit("Boxguan")]
        public Image BoxGuan;
        [UIFieldInit("tipTxt")]
        public Text RemainClaimTime;
        [UIFieldInit("BoxOpenEffect")]
        public GameObject BoxOpenEffect;

        protected override void OnAwake()
        {
            animationController.enabled = false;
            animationController.enabled = true;
        }

        public async ETTask PlayOpenAnimation(bool immediately)
        {
            if (immediately)
            {
                BoxGuan.gameObject.transform.localPosition = new Vector3(0, -29, 0);
                BoxOpenEffect.SetActiveEx(true);
            }
            else
            {
                animationController.Play("ui_xuyuanchi_kaixiang_01");
                await Awaiters.Until(() => !animationController.isPlaying);
                BoxOpenEffect.SetActiveEx(true);
            }
        }

        public void PlayerCloseAnimation(bool immediately)
        {
            if (immediately)
            {
                BoxGuan.gameObject.transform.localPosition = new Vector3(0, -127, 0);
                BoxOpenEffect.SetActiveEx(false);
            }
        }

        public void PlayAbsorAnimation()
        {
            animationController.Play("ui_xuyuanchi_xz_02");
        }
    }
}
