using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class PetGemPropertyNameOldValue : UIControllerBase,IUIPool<PetGemAttributesData>
    {
        [UIFieldInit("propertyName")]
        public GameClass.UI.LocalizationText propertyName;
        [UIFieldInit("propertyOldNumbe")]
        public GameClass.UI.LocalizationText propertyOldNumbe_LocalizationText;
        [UIFieldInit("propertyOldNumbe")]
        public UnityEngine.UI.ContentSizeFitter propertyOldNumbe_ContentSizeFitter;
        [UIFieldInit("propertyNewNumbe")]
        public GameClass.UI.LocalizationText propertyNewNumbe_LocalizationText;
        [UIFieldInit("propertyNewNumbe")]
        public UnityEngine.UI.ContentSizeFitter propertyNewNumbe_ContentSizeFitter;

        [UIFieldInit("NewGet")]
        public GameClass.UI.LocalizationImage NewGet_LocalizationImage;
        public void PoolSetData(PetGemAttributesData data)
        {
            NewGet_LocalizationImage.gameObject.SetActive(false);
            if (data.OldpetProperty != null)
            {
                propertyName.text = data.OldpetProperty.GetName();
                propertyOldNumbe_LocalizationText.text = PetTools.LoadPropertyStr((int)data.OldpetProperty.PropertyType, (long)data.OldpetProperty.Number);
                propertyNewNumbe_LocalizationText.gameObject.SetActive(true);
                propertyNewNumbe_LocalizationText.text = PetTools.LoadPropertyStr((int)data.NewpetProperty.PropertyType, (long)data.NewpetProperty.Number);
            }
            else
            {
                propertyName.text = data.NewpetProperty.GetName();
                propertyOldNumbe_LocalizationText.text = PetTools.LoadPropertyStr((int)data.NewpetProperty.PropertyType, (long)data.NewpetProperty.Number);
                propertyNewNumbe_LocalizationText.gameObject.SetActive(false);
                NewGet_LocalizationImage.gameObject.SetActive(true);
            }
        }
    }
}
