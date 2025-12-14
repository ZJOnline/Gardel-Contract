using GameClass;
using UnityEngine;
using UnityEngine.UI;

public class MistUnitHudItem_EmojiBord : MistUnitHudItem
{
    public ImageFitterText fitter;
    public Text emojiTxt;

    private float emojiHideTime;

    // Update is called once per frame
    void Update()
    {
        if (_isDispose)
            return;
        if (emojiHideTime > 0)
        {
            emojiHideTime -= Time.deltaTime;
            if(emojiHideTime <=0)
            {
                gameObject.SetActive(false);
            }
        }
    }

    public async void ShowEmoji(int emojiId,float hideTime)
    {
        gameObject.SetActive(true);
        emojiHideTime = hideTime;
        emojiTxt.text = MistBattleEnvironment.LocalStringGetter(emojiId);
        fitter.Refresh();
        transform.localScale = new Vector3(0, 1, 1);
        await Awaiters.NextFrame;
        await Awaiters.NextFrame;
        if (_isDispose)
            return;
        gameObject.SetActive(false);
        gameObject.SetActive(true);
        transform.localScale = Vector3.one;
    }
}
