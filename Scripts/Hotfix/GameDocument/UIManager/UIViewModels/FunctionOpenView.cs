using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{

    [UIViewModel("FunctionOpenView", EnumUIType.Window)]
    public partial class FunctionOpenView : UIViewModelBase
    {
        public enum TitleEffectEnum
        {
            Func,
            Mist,
        }

        public void SetData(FunctionOpenLvConfig config, TitleEffectEnum titleEffectType = TitleEffectEnum.Func)
        {
            Name.text = GameDocument.Instance.StrLib[config.functionname];
            sprite.SetSprite(config.res);
        }


        public void SetData(string tips, string icon, TitleEffectEnum titleEffectType = TitleEffectEnum.Func)
        {
            Name.text = tips;
            sprite.SetSprite(icon);
            SetTitleEffect(titleEffectType);
        }

        private void SetTitleEffect(TitleEffectEnum titleEffectType)
        {
            for (var i = 0; i < TitleEffect.Count; i++)
            {
                TitleEffect[i].gameObject.SetActive(i == (int)titleEffectType);
            }
        }
    }

}

