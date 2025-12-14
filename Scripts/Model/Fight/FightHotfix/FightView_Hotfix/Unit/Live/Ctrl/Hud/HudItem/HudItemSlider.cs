using UnityEngine;
using UnityEngine.UI;

public class HudItemSlider : BaseHudItem
{
    private Slider _slider;
    private Image _fillImg;

    protected override void OnInit()
    {
        _slider = _rectTransform.Find("Slider").GetComponent<Slider>();
        _fillImg = _rectTransform.Find("Slider/FillArea/Fill").GetComponent<Image>();
    }

    protected override void OnDispose()
    {
        _slider = null;
    }

    public void SetColor(Color color)
    {
        _fillImg.color = color;
    }

    public void SetData(float value)
    {
        _slider.value = value;
    }

    public override float GetHeight()
    {
        return 30f;
    }
}
