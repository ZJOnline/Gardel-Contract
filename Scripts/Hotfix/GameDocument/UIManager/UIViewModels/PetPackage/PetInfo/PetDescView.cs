using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GameClass;
using ETHotfix.GameManager;

namespace ETHotfix
{
    /// <summary>
    /// 宠物描述
    /// </summary>
    [UIViewModel("PetDescView", EnumUIType.Window)]
    public partial class PetDescView : UIViewModelBase
    {
        private PetViewManager manager;
        const string s = "\u00A0\u00A0\u00A0";
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetViewManager;
            Btn_Close.onClick.Add(Hide);
        }
        public void PetDesc(int petId)
        {
            var cfg = manager.FindPetCfgByBookId(petId);
            desc.gameObject.SetActive(cfg.story > 0);
            baseDesc.gameObject.SetActive(cfg.basedesc > 0);
            if (cfg.story > 0)
            {
                desc.text = s + GameDocument.Instance.StrLib[cfg.story];
            }
            if (cfg.basedesc > 0)
            {
                baseDesc.text = s + GameDocument.Instance.StrLib[cfg.basedesc];
            }
        }
    }
}