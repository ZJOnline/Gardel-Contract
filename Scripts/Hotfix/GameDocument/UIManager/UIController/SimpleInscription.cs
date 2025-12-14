using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    public class SimpleInscription : UIControllerBase, ViewItem
    {
        [UIFieldInit("Num")]
        public GameClass.UI.LocalizationText Num_LocalizationText;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Outline Num_Outline;
        [UIFieldInit("ItemNumImage")]
        public CImage ItemNumImage_Image;
        [UIFieldInit("ItemNumImage")]
        public UnityEngine.UI.HorizontalLayoutGroup ItemNumImage_HorizontalLayoutGroup;
        [UIFieldInit("ItemNumImage")]
        public UnityEngine.UI.ContentSizeFitter ItemNumImage_ContentSizeFitter;
        [UIFieldInit("ItemNumImage")]
        public UnityEngine.UI.LayoutElement ItemNumImage_LayoutElement;
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;

        public bool IsShowNumber { get; set; }
        public GameObject GameObject => gameObject;

        public void SetInfo(RewardView view)
        {
            SetNumber(view.Num);
            ItemNumImage_Image.SetSprite(view.Icon);
            QualityItem.SetInfo(view.Icon, view.Quality);
  
        }
        public void SetNumber(long number)
        {
            if (IsShowNumber)
            {
                if (number > 1)
                {
                    Num_LocalizationText.text = number.ToKMString();
                }
                else
                {
                    Num_LocalizationText.text = string.Empty;
                }
            }
            else
            {
                Num_LocalizationText.text = string.Empty;
            }

        }
        public void SetUIGray()
        {
            QualityItem.SetUIGray();
        }

        public void Recovery()
        {
            QualityItem.Recovery();
        }


        public void SetInfo(object data)
        {
            SetInfo((RewardView)data);
        }
        public void SetShowRarity(bool isShow)
        {
            QualityItem.SetShowRarity(isShow);
        }
    
}
}
