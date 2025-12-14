using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using System.Linq;
using System;

namespace ETHotfix
{
    public class ActivatedResonanceItem : UIControllerBase, ILoopListResizableItem<PetTeamResonance>
    {
        [UIFieldInit("grid")]
        public ETHotfix.UIControlPool grid_UIControlPool;
        [UIFieldInit("grid")]
        public UnityEngine.UI.HorizontalLayoutGroup grid_HorizontalLayoutGroup;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.Text Desc_Text;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.VerticalLayoutGroup Desc_VerticalLayoutGroup;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.ContentSizeFitter Desc_ContentSizeFitter;


        public event Action OnSizeChanged;

        protected override void OnAwake()
        {
        }
        public void SetData(PetTeamResonance keyValues)
        {
            Desc_Text.text = GameDocument.Instance.StrLib[keyValues.Cfg.tip];
            grid_UIControlPool.UpdateList<IBasePet, CommPetItem>(keyValues.Pets.Select(s => s).ToList());

            Canvas.ForceUpdateCanvases();
            var DescRect = Desc_VerticalLayoutGroup.transform as RectTransform;
            if (DescRect.rect.height>64)
            {
                (gameObject.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, DescRect.rect.height+10);
            }
            else
            {
                (gameObject.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 85f);
            }

           
            OnSizeChanged?.Invoke();
        }
    }
}
