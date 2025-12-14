namespace GPCommon
{
    public class EditorAssetCodeBuilder : CodeBuilder
    {
        public EditorAssetCodeBuilder(AssetItemMaker.IAssetCodeTask task)
        {
            // Generic opening code
            AppendFormat("// Auto-generated code, do not edit. (by {0}.cs)", GetType().Name);
            AppendFormat("// From: {0}", task.SrcAbsolutePath.ToUnityAssetsPath());
            AppendLine("using GPCommon;");
            AppendLine("using UnityEditor;");
            LineFeed();
            WrapBracket($"public static class {task.EditorCodeClassName}",
                () =>
                {
                    AppendFormat("[MenuItem(\"AssetContainer/AssetItemMaker(资源配置刷新)/{0} (仅{0})\")]", task.ConfigName);
                    WrapBracket($"public static void Update{task.ConfigName}()",
                        () => { AppendFormat("AssetItemMaker.UpdateAssetItem(\"{0}\");", task.ConfigName); });
                });
        }
    }
}