using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
namespace ETHotfix
{
    public class MistForestElementItem : UIControllerBase,IUIPool<int>
    {
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("FloatTipInvoker")]
        public SimpleRaycast FloatTipInvoker_SimpleRaycast;
        [UIFieldInit("FloatTipInvoker")]
        public FloatTipInvoker FloatTipInvoker_FloatTipInvoker;

        public void PoolSetData(int data)
        {
         var config=GameDocument.Instance.ExcelLoader.GetExcelData<MistWordMapElementsConfig>()["id"][data];
            if (config!=null)
            {
                Icon.SetSprite(config.icon);
                
                FloatTipInvoker_FloatTipInvoker.TitleStrID = config.name;
                FloatTipInvoker_FloatTipInvoker.ContentStrID = config.desc_tips;
            }
        }
    }
}
