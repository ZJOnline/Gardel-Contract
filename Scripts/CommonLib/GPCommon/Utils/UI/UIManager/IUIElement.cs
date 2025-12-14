using UnityEngine;

namespace GPCommon
{
    public enum UIState
    {
        Hidden,
        Show,
    }

    public interface IUIElement
    {
        UIState State { get; set; }

        Canvas Canvas { get; }

        int Order { get; set; }

        void OnLoadComplete();

        void OnShowSetup(params object[] args);

        void OnWillShow();

        void OnShown();

        void OnWillHidden();

        void OnHidden();
    }
}