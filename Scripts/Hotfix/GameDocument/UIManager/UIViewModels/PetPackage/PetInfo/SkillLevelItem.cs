
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    public class SkillLevelItem : UIControllerBase
    {
        [UIFieldInit("desc")]
        Text desc;
        [UIFieldInit("lockText")]
        Text lockText;
        string format = "#59CFDC";
        public void SetInfo(PetSkillLevelConfig config, int petLvl, int evolveLv)
        {
            gameObject.SetActive(true);
            string descStr = SkillUtil.GetSkillDesc(config.skillid, config.level);
            if (config.unlockevolution > 0)
            {
                if (config.unlockevolution > evolveLv)//进化等级不够
                {
                    desc.text = descStr.ToGray();
                    lockText.gameObject.SetActive(true);
                    lockText.text = string.Format(GameDocument.Instance.StrLib[8897], config.unlockevolution);
                }
                else {
                    desc.text = descStr.SetColorByForamt(format);
                    lockText.gameObject.SetActive(false);
                }
            }
            else if (config.unlocklvl > petLvl)//锁住了
            {
                desc.text = descStr.ToGray();
                lockText.gameObject.SetActive(true);
                lockText.text = string.Format(GameDocument.Instance.StrLib[981], config.unlocklvl);
            }
            else
            {
                desc.text = descStr.SetColorByForamt(format);
                lockText.gameObject.SetActive(false);
            }
        }
    }
}