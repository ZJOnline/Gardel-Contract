using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Text;

namespace ETHotfix
{
    public class FootHoldInspector_ProduItem : UIControllerBase, IUIPool<ProduDataStruct>
    {
        [UIFieldInit("produValue")]
        public Text ProduValueText;
        [UIFieldInit("icon")]
        public Image Icon;

        public void PoolSetData(ProduDataStruct data)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(GameDocument.Instance.StrLib[3432], data.plusFactor > 0 ? $"<color=#00ff00>{data.produPerhour}</color>" : data.produPerhour.ToString());
            if (data.plusFactor > 0)
            {
                sb.Append($"<color=#00ff00>+{(int)(data.plusFactor * 100 + 0.5f)}%</color>");
            }
            ProduValueText.text = sb.ToString();
            Icon.SetSprite(data.type.GetIcon());
        }
    }

    public class ProduDataStruct
    {
        public SupportIncomingTypeEnum type;
        public long produPerhour;
        public float plusFactor;
    }
}
