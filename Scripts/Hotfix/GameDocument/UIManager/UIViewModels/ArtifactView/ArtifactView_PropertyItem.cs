using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    public class ArtifactView_PropertyItem : UIControllerBase
    {
        [UIFieldInit("rightValue")]
        public Text RightValueTxt;
        [UIFieldInit("leftValue")]
        public Text LeftValue;
        [UIFieldInit("propertyName")]
        public Text propertyNameTxt;
        [UIFieldInit("arrow")]
        public GameObject arrow;

        public void SetData(ArtifactProperty artifactProperty)
        {
            if (arrow != null) arrow.gameObject.SetActiveEx(false);
            if (LeftValue != null) LeftValue.gameObject.SetActiveEx(false);
            if (propertyNameTxt != null) propertyNameTxt.text = GameDocument.Instance.StrLib[artifactProperty.PropertyName];
            if (RightValueTxt != null) RightValueTxt.text = artifactProperty.PropertyValue.ToKMString();
        }

        public void SetData(ArtifactProperty left, ArtifactProperty right)
        {
            if (arrow != null) arrow.gameObject.SetActiveEx(true);
            if (LeftValue != null) LeftValue.gameObject.SetActiveEx(true);
            if (propertyNameTxt != null) propertyNameTxt.text = GameDocument.Instance.StrLib[left.PropertyName];
            if (RightValueTxt != null) RightValueTxt.text = right.PropertyValue.ToKMString();
            if (LeftValue != null) LeftValue.text = left.PropertyValue.ToKMString();
        }
    }
}
