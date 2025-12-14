using UnityEngine.UI;

public class MistUnitHudItem_Stamina : MistUnitHudItem
{
    public Text TxtStamia;

    public void SetStamina(int stamia)
    {
        TxtStamia.text = stamia.ToString();
    }
}
