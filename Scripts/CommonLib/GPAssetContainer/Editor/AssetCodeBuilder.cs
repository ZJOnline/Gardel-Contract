using System.Collections.Generic;

namespace GPCommon
{
    public class AssetCodeBuilder : CodeBuilder
    {
        public AssetCodeBuilder(AssetItemMaker.IAssetCodeTask task, List<AssetItem> itemList)
        {
            // Generic opening code
            AppendFormat("// Auto-generated code, do not edit. (by {0}.cs)", GetType().Name);
            AppendFormat("// From: {0}", task.SrcAbsolutePath.ToUnityAssetsPath());

            AppendLine("using System;");
            AppendLine("using GPCommon;");
            AppendLine("using System.Threading.Tasks;");
            AppendLine("using UnityEngine;");
            AppendLine("using Object = UnityEngine.Object;");

            LineFeed();

            WrapBracket($"public static partial class {task.CodeClassName}",
                () =>
                {

                    var containerType = task.Type == AssetItemMaker.ContainerType.Resources
                        ? typeof(ResourcesContainer).Name
                        : typeof(BundleAssetContainer).Name;


                    AppendFormat("private static {0} _container;", containerType);
                    AppendFormat(
                        "public static BundleAssetContainer Container => _container ?? (_container = new {0}(\"{1}\"));",
                        containerType, task.ConfigName);

                    LineFeed();


                    WrapBracket($"public static bool IsIn_AC_{task.ConfigName}(this string assetName)",
                        () => { AppendLine("return Container.IsInContainer(assetName);"); });


                    WrapBracket(
                        $"public static async Task<T> GetAssetAsyncFrom{task.ConfigName}<T>(this string assetName, Transform trans = null, bool dontInstantiate = false) where T : Object",
                        () =>
                        {
                            AppendLine(
                                "return await Container.GetAssetAsync<T>(assetName, trans, dontInstantiate);");
                        });

                    WrapBracket(
                        $"public static T GetAssetFrom{task.ConfigName}<T>(this string assetName, Transform trans = null,  bool dontInstantiate = false) where T : Object",
                        () =>
                        {
                            AppendLine(
                                "return Container.GetAsset<T>(assetName, trans, dontInstantiate);");
                        });
                });
        }
    }
}