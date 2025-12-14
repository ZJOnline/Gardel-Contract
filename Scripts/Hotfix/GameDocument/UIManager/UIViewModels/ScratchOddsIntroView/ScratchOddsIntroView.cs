using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("ScratchOddsIntroView", EnumUIType.Window)]
    public partial class ScratchOddsIntroView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            foreach (var oddConf in GameDocument.Instance.ActivityManager.ActivityConfig.scratchoddconfig)
            {
                var go = GameObject.Instantiate(OddDetailItemTemplate.gameObject, OddDetailItemTemplate.transform.parent);
                go.SetActive(true);
                var oddItem = AddMissingController<ScratchOddsIntroView_OddItem>(go);
                oddItem.SetData(oddConf[0], oddConf[1]);
            }
            OddDetailItemTemplate.gameObject.SetActive(false);
        }
    }
}
