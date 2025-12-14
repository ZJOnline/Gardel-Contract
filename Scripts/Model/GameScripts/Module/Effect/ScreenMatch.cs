using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScreenMatch : MonoBehaviour
{
    private const int StandardWidth = 1280;
    private const int StandardHeight = 720;
    private const float StandardRatio = (float)StandardWidth / StandardHeight;
    // Start is called before the first frame update
    void Start()
    {
        int screenWidth = Screen.width;
        int screenHeight = Screen.height;
        float screenRatio = (float)screenWidth / screenHeight;

        if(screenRatio > StandardRatio)
        {
            transform.localScale = new Vector3(screenRatio / StandardRatio, 1, 1);
        }
        else if(screenRatio < StandardRatio)
        {
            transform.localScale = new Vector3(1, StandardRatio / screenRatio, 1);
        }
    }
}
