using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class CommSkillItem : UIControllerBase
    {
        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("icon")]
        public Image SkillRes;
        public void SetData(string iSkillName, string iSkillRes)
        {
            if (!string.IsNullOrEmpty(iSkillRes))
            {
                if (Name != null) Name.text = iSkillName;
                SkillRes.SetSprite(iSkillRes, true);
            }
            else
            {
                SkillRes.SetSprite(UISpriteLoader.UIBase2._common_icon_jia1,true);
            }
        }
    }

}

