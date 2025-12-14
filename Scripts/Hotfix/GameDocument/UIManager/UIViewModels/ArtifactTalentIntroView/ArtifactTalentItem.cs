using ETHotfix.GameManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class ArtifactTalentItem : UIControllerBase
    {
        [UIFieldInit("propertyName")]
        public Text PropertyNameTxt;
        [UIFieldInit("TalentLevel")]
        public Text TalentLevelTxt;
        [UIFieldInit("propertyValue")]
        public Text PropertyValueTxt;
        [UIFieldInit("zs")]
        public Image headIcon;

        public void SetData(ArtifactObject.Talent talent)
        {
            var firstProperty = talent.Properties[0];
            TalentLevelTxt.text = string.Format(GameDocument.Instance.StrLib[3547], talent.TargetLevel);

            PropertyNameTxt.text = GameDocument.Instance.StrLib[firstProperty.PropertyName];
            PropertyValueTxt.text = firstProperty.PropertyValue.ToKMString();

            PropertyNameTxt.color = talent.IsActived ? Color.green : Color.white;
            TalentLevelTxt.color = talent.IsActived ? Color.green : Color.white;
            if (talent.IsActived) headIcon.Recovery();
            else headIcon.SetUIGray();
        }
    }
}
