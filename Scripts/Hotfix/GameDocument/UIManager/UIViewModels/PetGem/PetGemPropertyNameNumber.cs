using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class PetGemPropertyNameNumber : UIControllerBase, IUIPool<PetPropertyData>
    {
        [UIFieldInit("propertyName")]
        public GameClass.UI.LocalizationText propertyName_LocalizationText;
        [UIFieldInit("propertyNumbe")]
        public GameClass.UI.LocalizationText propertyNumbe_LocalizationText;
        [UIFieldInit("propertyNumbe")]
        public UnityEngine.UI.ContentSizeFitter propertyNumbe_ContentSizeFitter;

        public void PoolSetData(PetPropertyData data)
        {
            propertyName_LocalizationText.text = data.GetName();
            propertyNumbe_LocalizationText.text = PetTools.LoadPropertyStr((int)data.PropertyType, (long)data.Number);
        }

        public void SetData(PetPropertyData petProperty)
        {
            propertyName_LocalizationText.text = petProperty.GetName();
            propertyNumbe_LocalizationText.text = PetTools.LoadPropertyStr((int)petProperty.PropertyType,(long)petProperty.Number);
        }
    }
}
