using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class CrazyDuelBuffItem : UIControllerBase,IUIPool<int>
    {
        [UIFieldInit("FloatInvoker")]
        public FloatTipInvoker FloatInvoker_FloatTipInvoker;
        [UIFieldInit("FloatInvoker")]
        public SimpleRaycast FloatInvoker_SimpleRaycast;
        [UIFieldInit("PatrolBuffIcon")]
        public ETHotfix.PatrolBuffIcon PatrolBuffIcon;

        public void PoolSetData(int data)
        {
            var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.BuffDisplayCfg>()["id"][data];
            if (cfg == null || !cfg.isshowinfight)
            {
                PatrolBuffIcon.gameObject.SetActive(false);
            }
            else
            {
                PatrolBuffIcon.gameObject.SetActive(true);
                PatrolBuffIcon.SetData(data);
                FloatInvoker_FloatTipInvoker.ContentStrID = cfg.desc;
            }
        }

    }
}
