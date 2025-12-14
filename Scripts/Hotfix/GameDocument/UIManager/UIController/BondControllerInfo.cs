using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    public class BondControllerInfo : UIControllerBase
    {
        [UIFieldInit("BondController")]
        public BondController BondController;
        [UIFieldInit("Info")]
        public Text Info;
        [UIFieldInit("Title")]
        public Text Title;
        public void SetData(PetBondConfig petBondConfig)
        {
            var id = petBondConfig.id.Split(',');
            if (id.Length == 2)
            {
                var petType = 0;
                int.TryParse(id[0], out petType);
                var number = 0;
                int.TryParse(id[1], out number);
                BondController.SetData((PetType)petType, number, true);
                Info.text = GameDocument.Instance.StrLib[petBondConfig.desc];
            }
        }

        public void SetData(PetType petType, int level, int num)
        {
            var config = PetBondUtil.GetPetBondConfig((int)petType, level);
            if (config!=null)
            {
                Info.text = GameDocument.Instance.StrLib[config.desc].SetColor("#8A8A8A".ToColor());
                var targetNum = GameDocument.Instance.GameConfig.bondlevel[level - 1];
                var numstr=num.ColoredByUse(ByUseColor.Insufficient);
                if (num >= targetNum)
                {
                    Info.text = GameDocument.Instance.StrLib[config.desc].ColoredByUse(ByUseColor.Sufficient);
                    numstr = num.ColoredByUse(ByUseColor.Sufficient);
                }
                Title.text = string.Format(GameDocument.Instance.StrLib[config.desc2], targetNum, numstr, targetNum);
                BondController.SetData((PetType)petType, targetNum, false);
            }
        }


    }
}
