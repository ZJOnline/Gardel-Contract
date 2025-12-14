using UnityEngine;
using UnityEngine.UI;

public class GameDocInitView : MonoBehaviour
{
    public static GameDocInitView Instance;

    public Text InitInfoText;

    public void SetText(string content)
    {
        InitInfoText.text = content;
    }

    private void OnDestroy()
    {
        Instance = null;
        InitInfoText = null;
    }
}
