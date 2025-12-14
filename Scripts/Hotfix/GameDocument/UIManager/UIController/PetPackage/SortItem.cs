using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using System;

namespace ETHotfix
{
    public partial class SortItem : UIControllerBase
    {
        [UIFieldInit("level")]
        public UnityEngine.UI.Toggle level_Toggle;
        [UIFieldInit("level")]
        public ToggleAudioPlayer level_ToggleAudioPlayer;
        [UIFieldInit("level")]
        public SimpleRaycast level_SimpleRaycast;
        [UIFieldInit("quality")]
        public UnityEngine.UI.Toggle quality_Toggle;
        [UIFieldInit("quality")]
        public ToggleAudioPlayer quality_ToggleAudioPlayer;
        [UIFieldInit("quality")]
        public SimpleRaycast quality_SimpleRaycast;
        [UIFieldInit("btn")]
        public CImage btn_Image;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;


        public System.Action<SortPetEnum> ChoesSort;
        SortPetEnum currentSelect = SortPetEnum.Quality;
        public SortPetEnum CurrentSelect => currentSelect;
        //public SortPetEnum CurrentSelect
        //{
        //    get
        //    {
        //        if (level_Toggle.isOn) return SortPetEnum.Level;
        //        if (quality_Toggle.isOn) return SortPetEnum.Quality;

        //        return default;
        //    }
        //}

        protected override void OnAwake()
        {
        //    level_Toggle.onValueChanged.Add((it) =>
        //    {
        //        if (it)
        //        {
        //            ChoesSort?.Invoke(SortPetEnum.Level);
        //        }
        //    });
        //    quality_Toggle.onValueChanged.Add((it) =>
        //    {
        //        if (it)
        //        {
        //            ChoesSort?.Invoke(SortPetEnum.Quality);
        //        }
        //    });
            btn_ButtonEx.onClick.Add(OnClickBtn);
        }

        private void OnClickBtn()
        {
            switch (currentSelect)
            {
                case SortPetEnum.Level:
                    currentSelect = SortPetEnum.Quality;
                    break;
                case SortPetEnum.Quality:
                    currentSelect = SortPetEnum.Level;
                    break;
                default:
                    break;
            }
            UpdateView();
            ChoesSort?.Invoke(currentSelect);
        }

        private void UpdateView()
        {
            switch (currentSelect)
            {
                case SortPetEnum.Level:
                    Text.text = GameDocument.Instance.StrLib[504];
                    break;
                case SortPetEnum.Quality:
                    Text.text = GameDocument.Instance.StrLib[505];
                    break;
                default:
                    break;
            }
        }

        public void SetSortType(SortPetEnum sortPetEnum)
        {
            //switch (sortPetEnum)
            //{
            //    case SortPetEnum.Level:
            //        level_Toggle.isOn = true;
            //        quality_Toggle.isOn = false;
            //        break;
            //    case SortPetEnum.Quality:
            //        level_Toggle.isOn = false;
            //        quality_Toggle.isOn = true;
            //        break;
            //}
            currentSelect = sortPetEnum;
            UpdateView();

        }
    }
}