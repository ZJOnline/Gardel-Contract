using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class ORPetRecommend : UIControllerBase, IUIPool<int>
    {
        [UIFieldInit("CommPetItem")]
        public ETHotfix.CommPetItem CommPetItem;

        protected override void OnAwake()
        {

        }

        protected override void OnShow()
        {

        }

        public void PoolSetData(int data)
        {
            PetBaseProperties config = GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>()["petid"][data];
            if(config == null)
            {
                Debug.LogError("PetBaseProperties找不到对应id:" + data);
                return;
            }
            CommPetItem.SetPet(new PetInfo(config), true);
        }
    }
}
