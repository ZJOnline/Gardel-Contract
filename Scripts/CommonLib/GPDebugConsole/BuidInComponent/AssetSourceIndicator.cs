namespace GPCommon
{
    public class AssetSourceIndicator : ConsoleComponent
    {
        public override void OnGUIDrawing()
        {
            var s = "";

#if LOAD_ASSET_IN_EDITOR && UNITY_EDITOR
            s = "编辑器资源";
#else
            s = "资源包";
#endif

            GUIHelper.PrintShadowedText(s,
                GUIHelper.RatioRect(0.9f, 0.9574625f, 0.3f, 0.06330022f));
        }
    }
}