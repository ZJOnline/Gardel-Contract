using ETHotfix;
using ETHotfix.GameManager;
using Excel;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class PetGemInscriptionProperty : UIControllerBase, IUIPool<InscriptionSlot>,IUIPool<string>
    {
        [UIFieldInit("propertyTips")]
        public GameClass.UI.LocalizationText propertyTips;
        [UIFieldInit("Image_Icon")]
        public CImage Image_Icon;
        [UIFieldInit("LocalTextEx")]
        public GameClass.UI.LocalizationTextEx LocalTextEx;
        [UIFieldInit("InscriptionProperty")]
        public UnityEngine.UI.LayoutElement InscriptionProperty_LayoutElement;

        public void PoolSetData(InscriptionSlot data)
        {
            if (string.IsNullOrEmpty(data.Tips))
            {
                //已铸刻
                propertyTips.gameObject.SetActive(false);
                Image_Icon.gameObject.SetActive(true);
                InscriptionInfo _info = GameDocument.Instance.PetGemInscriptionManager.EquippedInfo[data.InsId];
                Image_Icon.SetSprite(_info.Cfg.icon);
                LocalTextEx.text = GameDocument.Instance.StrLib[_info.Cfg.desc].SetNameByQuality(_info.Cfg.rarity);
                InscriptionProperty_LayoutElement.minHeight = 55f;
            }
            else
            {
                propertyTips.gameObject.SetActive(true);
                Image_Icon.gameObject.SetActive(false);
                propertyTips.text = data.Tips;
                InscriptionProperty_LayoutElement.minHeight = 35.45f;
            }
        }

        public void PoolSetData(string data)
        {
            var index = 0;
            var config = 0;
            var infos = data.Split(',');
            if (infos.Length==2)
            {
                int.TryParse(infos[0], out index);
                int.TryParse(infos[1], out config);
                if (config != 0)
                {
                    //已铸刻
                    propertyTips.gameObject.SetActive(false);
                    Image_Icon.gameObject.SetActive(true);
                    InscriptionCfg _info = GameDocument.Instance.PetGemInscriptionManager.FindPetGemInscriptionCfgById(config);
                    Image_Icon.SetSprite(_info.icon);
                    LocalTextEx.text = GameDocument.Instance.StrLib[_info.desc].SetNameByQuality(_info.rarity);
                    InscriptionProperty_LayoutElement.minHeight = 55f;
                }
                else
                {
                    propertyTips.gameObject.SetActive(true);
                    Image_Icon.gameObject.SetActive(false);
                    propertyTips.text = GameDocument.Instance.StrLib[2655];
                    InscriptionProperty_LayoutElement.minHeight = 35.45f;
                }
            }
            else
            {
                InscriptionProperty_LayoutElement.minHeight = 0f;
            }

        }
    }
}
