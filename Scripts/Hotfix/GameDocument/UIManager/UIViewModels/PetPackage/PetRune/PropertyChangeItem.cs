using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public class PropertyChangeItem : UIControllerBase
    {
        [UIFieldInit("name")]
        Text nameText;
        [UIFieldInit("number")]
        Text numberText;
        float changeNumber;
        public void SetNumber(PetProperty petProperty, int number)
        {
            nameText.text = PetTools.GetPropertyNameByType((int)petProperty);
            switch (petProperty)
            {
                case PetProperty.Attack:
                case PetProperty.Defensive:
                case PetProperty.Health:
                    changeNumber = GetNumber(number);
                    break;
                case PetProperty.CriticalRate:
                case PetProperty.CriticalDamage:
                case PetProperty.Accuracy:
                case PetProperty.Miss:
                    changeNumber = (float)GetPercent(number);
                    break;
            }
            ShowIntText();
        }
        public int GetNumber(double number)
        {
            return ((int)number).ToRealAttributeNumber();
        }
        public double GetPercent(double number)
        {
            return number.GetPrecentValue();
        }
        private void ShowIntText()
        {
            changeNumber = (int)changeNumber;
            if (changeNumber > 0)
            {
                numberText.text = ("+" + (GetNumberString()).SetColorByForamt(ColorStringUtil.greenFromat));
            }
            else if (changeNumber < 0)
            {
                numberText.text = GetNumberString().SetColorByForamt(ColorStringUtil.redFromat);
            }
            else if (changeNumber == 0)
            {
                numberText.text = "+" + GetNumberString();
            }
        }
        public string GetNumberString()
        {
            return ((int)changeNumber).ToKMString();
        }
        private void ShowFlotText()
        {
            if (changeNumber > 0)
            {
                numberText.text = ("+" + changeNumber.ToFloat2Str()).SetColorByForamt(ColorStringUtil.greenFromat);
            }
            else if (changeNumber < 0)
            {
                numberText.text = changeNumber.ToFloat2Str().SetColorByForamt(ColorStringUtil.redFromat);
            }
            else if (changeNumber == 0)
            {
                numberText.text = "+" + changeNumber.ToFloat2Str();
            }
        }

    }
}
