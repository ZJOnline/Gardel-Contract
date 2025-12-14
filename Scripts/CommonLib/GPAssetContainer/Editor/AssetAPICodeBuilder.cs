using System;
using System.Collections.Generic;

namespace GPCommon
{
    public class AssetAPICodeBuilder : CodeBuilder
    {
        public AssetAPICodeBuilder(AssetItemMaker.IAssetCodeTask task, List<AssetItem> itemList, string nameSpace)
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

            var a = (Action) (() =>
            {
                WrapBracket($"public static partial class {task.CodeClassName}",
                    () =>
                    {
                        // Item enum
                        WrapBracket("public enum Items",
                            () =>
                            {
                                for (var i = 0; i < itemList.Count; i++)
                                {
                                    var x = itemList[i];

                                    AppendLine("/// <summary>");
                                    AppendFormat("/// From:{0} Bundle:{1} Atlas:{2}", x.AssetPath,
                                        x.AssetBundleName, x.SpriteAtlasName);
                                    AppendLine("/// </summary>");
                                    AppendFormat("{0} = {1},", x.ItemName, i);
                                    LineFeed();
                                }
                            });

                        // Item enum names
                        WrapBracket("private static readonly string[] EnumNames = new string[]", () =>
                        {
                            for (var i = 0; i < itemList.Count; i++)
                            {
                                var x = itemList[i];
                                AppendFormat("\"{0}\", // {1}", x.ItemName, i);
                            }
                        }, true);

                        LineFeed();


                        WrapBracket("public static string ToStringQuick(this Items item)",
                            () => { AppendLine("return EnumNames[(int) item];"); });


                        var funcName = $"ParseTo{task.ConfigName}ItemQuick";
                        WrapBracket($"public static Items {funcName}(this string str)",
                            () =>
                            {
                                WrapBracket($"for (var i = 0; i < EnumNames.Length; i++)",
                                    () =>
                                    {
                                        AppendLine("if (EnumNames[i] == str)");
                                        AppendLine("    return (Items) i;");
                                    });

                                AppendFormat("throw new Exception(string.Format(\"{0}::{1} not found\", str));",
                                    funcName, "{0}");
                            });


                        WrapBracket(
                            "public static async Task<T> GetAssetAsync<T>(this Items item, Transform trans = null, bool dontInstantiate = false) where T : Object",
                            () =>
                            {
                                AppendFormat(
                                    "return await item.ToStringQuick().GetAssetAsyncFrom{0}<T>(trans, dontInstantiate);",
                                    task.ConfigName);
                            });

                        WrapBracket(
                            "public static T GetAsset<T>(this Items item, Transform trans = null, bool dontInstantiate = false) where T : Object",
                            () =>
                            {
                                AppendFormat(
                                    "return item.ToStringQuick().GetAssetFrom{0}<T>(trans, dontInstantiate);", task.ConfigName);
                            });
                    });
            });

            if (nameSpace.IsNullOrEmpty())
            {
                a.Invoke();
            }
            else
            {
                WrapBracket($"namespace {nameSpace}", a);
            }
        }
    }
}