using GPPlatform;
using UnityEngine;
using UnityEngine.UI;

namespace GPCommon
{
    [RequireComponent(typeof(Image))]
    public class AntiAddictLogo : MonoBehaviour
    {
        private Image _image;

        // Use this for initialization
        void Awake()
        {
            _image = gameObject.GetComponent<Image>();
            _image.enabled = AntiAddictController.Enabled;
        }
    }
}