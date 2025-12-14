using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;
using UnityEngine.UI;

namespace ETHotfix
{
    public class WorldMapViewChooseBtn : UIControllerBase
    {
        [UISerializable]
        public int MapType;

        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle_Toggle;
        [UIFieldInit("Background")]
        public UnityEngine.UI.Image Background;
        [UIFieldInit("Checkmark")]
        public UnityEngine.UI.Image Checkmark;
        [UIFieldInit("Text")]
        public GameClass.UI.LocalizationText Text;
        [UIFieldInit("CheckText")]
        public GameClass.UI.LocalizationText CheckText;

        public Action<int> action;
        protected override void OnAwake()
        {
            Toggle_Toggle.onValueChanged.Add((isOn)=> 
            {
                if (isOn)
                {
                    action?.Invoke(MapType);
                }
            });
        }
        protected override void OnShow()
        {
            Text.text= CommonTools.GetMainlineMissionMapTypeName(MapType);
            CheckText.text= CommonTools.GetMainlineMissionMapTypeName(MapType);

            Background.SetSprite(CommonTools.GetMainlineMissionMapTypeIcon(MapType));
            Checkmark.SetSprite(CommonTools.GetMainlineMissionMapTypeIcon(MapType,true));
        }
    }

}
