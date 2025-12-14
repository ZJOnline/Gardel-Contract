using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class PetGemAttributesData
    {
        public PetPropertyData OldpetProperty;
        public PetPropertyData NewpetProperty;
    }

    public class PetGemAttributesItemView : UIControllerBase,IUIPool<PetGemAttributesData>
    {
        [UIFieldInit("propertyNameNumber")]
        public GameClass.UI.LocalizationText propertyNameNumber;
        [UIFieldInit("OldNumbe")]
        public GameClass.UI.LocalizationText OldNumbe;
        [UIFieldInit("NewNumbe")]
        public GameClass.UI.LocalizationText NewNumbe_LocalizationText;
        [UIFieldInit("NewNumbe")]
        public UnityEngine.UI.LayoutElement NewNumbe_LayoutElement;
        [UIFieldInit("NewGet")]
        public UnityEngine.UI.LayoutElement NewGet_LayoutElement;
        [UIFieldInit("NewGet")]
        public GameClass.UI.LocalizationImage NewGet_LocalizationImage;


        public void PoolSetData(PetGemAttributesData data)
        {
            NewGet_LocalizationImage.gameObject.SetActive(false);
            if (data.OldpetProperty!=null)
            {
                propertyNameNumber.text = data.OldpetProperty.GetName();
                OldNumbe.text = PetTools.LoadPropertyStr((int)data.OldpetProperty.PropertyType, (long)data.OldpetProperty.Number);
                NewNumbe_LocalizationText.gameObject.SetActive(true);
                NewNumbe_LocalizationText.text = PetTools.LoadPropertyStr((int)data.NewpetProperty.PropertyType, (long)data.NewpetProperty.Number);
            }
            else
            {
                propertyNameNumber.text = data.NewpetProperty.GetName();
                OldNumbe.text = PetTools.LoadPropertyStr((int)data.NewpetProperty.PropertyType, (long)data.NewpetProperty.Number);
                NewNumbe_LocalizationText.gameObject.SetActive(false);
                NewGet_LocalizationImage.gameObject.SetActive(true);
            }
        }

        public void SetData(PetGemAttributesData petProperty)
        {
            NewGet_LocalizationImage.gameObject.SetActive(false);
            propertyNameNumber.text = petProperty.OldpetProperty.GetName();
            OldNumbe.text = PetTools.LoadPropertyStr((int)petProperty.OldpetProperty.PropertyType, (long)petProperty.OldpetProperty.Number);
            NewNumbe_LocalizationText.text = PetTools.LoadPropertyStr((int)petProperty.NewpetProperty.PropertyType, (long)petProperty.NewpetProperty.Number);


        }
    }
}
