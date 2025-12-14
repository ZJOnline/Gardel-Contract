using UnityEngine.UI;

public class MistUnitHudItem_Name : MistUnitHudItem
{
    public Text NameTxt;
    public void SetName(string name)
    {
        NameTxt.text = name;
    }
}
